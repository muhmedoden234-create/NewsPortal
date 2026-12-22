using System.ComponentModel.DataAnnotations;
using NewsPortal.Models;
using NewsPortal.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Options;

namespace NewsPortal.Pages.Articles;

// Маршрут варіанта: /Articles/Details/{id}
// OnPost – зміна заголовка редактором з перевіркою «Title не порожній»;
// OnPostView – збільшити Views на 1; OnPostComment / OnPostDeleteComment – коментарі читачів
public class DetailsModel : PageModel
{
    private readonly IArticleService _articles;
    private readonly ICommentService _comments;
    private readonly UserManager<IdentityUser> _users;
    private readonly NewsOptions _options;

    public DetailsModel(IArticleService articles, ICommentService comments, UserManager<IdentityUser> users,
        IOptions<NewsOptions> options)
    {
        _articles = articles;
        _comments = comments;
        _users = users;
        _options = options.Value;
    }

    public Article Article { get; private set; } = default!;
    public List<Comment> Comments { get; private set; } = new();
    public List<Article> Related { get; private set; } = new();
    public string? CurrentUserId { get; private set; }

    // Форма редактора «Заголовок» (лише це поле приходить із запиту)
    [BindProperty]
    [Display(Name = "Заголовок")]
    [Required(ErrorMessage = "Заголовок не може бути порожнім.")]
    [StringLength(200, ErrorMessage = "Заголовок – не більше {1} символів.")]
    public string? NewTitle { get; set; }

    // Форма коментаря
    [BindProperty]
    [Display(Name = "Коментар")]
    [StringLength(CommentService.MaxLength, ErrorMessage = "Коментар – не більше {1} символів.")]
    public string? CommentText { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        if (!await LoadAsync(id)) return NotFound();
        NewTitle = Article.Title;
        return Page();
    }

    // OnPost: новий заголовок. Перевірка варіанта: Title не порожній
    public async Task<IActionResult> OnPostAsync(int id)
    {
        if (!User.IsInRole("Admin")) return Forbid();               // захист і від підробленого POST-запиту
        ModelState.Clear();                                         // перевіряємо лише заголовок – вручну нижче
        var title = string.Join(' ', (NewTitle ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries));
        if (title.Length == 0)
            ModelState.AddModelError(nameof(NewTitle), "Заголовок не може бути порожнім.");
        else if (title.Length < 5)
            ModelState.AddModelError(nameof(NewTitle), "Заголовок – щонайменше 5 символів.");
        else if (await _articles.TitleExistsAsync(title, exceptId: id))
            ModelState.AddModelError(nameof(NewTitle), CreateModel.DuplicateTitle);
        if (!ModelState.IsValid)
        {
            if (!await LoadAsync(id)) return NotFound();
            return Page();
        }
        var article = await _articles.GetByIdAsync(id);
        if (article == null) return NotFound();
        article.Title = title;
        var result = await _articles.UpdateAsync(article, article.RowVersion);
        if (result == SaveResult.NotFound) return NotFound();
        if (result != SaveResult.Ok)
        {
            TempData["Error"] = "Не вдалося зберегти заголовок: статтю щойно змінив інший редактор. Спробуйте ще раз.";
            return RedirectToPage(new { id });
        }
        TempData["Message"] = $"Заголовок змінено: «{title}».";
        return RedirectToPage(new { id });                          // PRG
    }

    // OnPostView: збільшити кількість переглядів на 1
    public async Task<IActionResult> OnPostViewAsync(int id)
    {
        var views = await _articles.AddViewAsync(id);
        if (views == null) return NotFound();
        TempData["Message"] = $"Дякуємо! Перегляд зараховано – тепер у статті {views.Value.ViewsText()}.";
        return RedirectToPage(new { id });
    }

    // Додавання коментаря: лише для автентифікованих; порожній коментар відхиляється
    public async Task<IActionResult> OnPostCommentAsync(int id)
    {
        if (User.Identity?.IsAuthenticated != true)
            return Challenge();                                     // перенаправлення на сторінку входу
        ModelState.Remove(nameof(NewTitle));
        var user = await _users.GetUserAsync(User);
        if (user == null) return Challenge();

        if (ModelState.IsValid)
        {
            switch (await _comments.AddAsync(id, user.Id, user.Email ?? user.UserName ?? "", CommentText))
            {
                case CommentResult.ArticleNotFound:
                    return NotFound();
                case CommentResult.Empty:
                    ModelState.AddModelError(nameof(CommentText), "Коментар не може бути порожнім.");
                    break;
                case CommentResult.TooLong:
                    ModelState.AddModelError(nameof(CommentText), $"Коментар – не більше {CommentService.MaxLength} символів.");
                    break;
                case CommentResult.TooMany:
                    ModelState.AddModelError(nameof(CommentText),
                        $"Забагато коментарів: не більше {_options.MaxCommentsPerHour} за годину. Спробуйте пізніше.");
                    break;
                case CommentResult.Ok:
                    TempData["Message"] = "Ваш коментар опубліковано.";
                    return Redirect(Url.Page("Details", new { id }) + "#comments");
            }
        }
        if (!await LoadAsync(id)) return NotFound();
        NewTitle = Article.Title;
        return Page();
    }

    // Видалення коментаря: лише власного (власник перевіряється на сервері)
    public async Task<IActionResult> OnPostDeleteCommentAsync(int id, int commentId)
    {
        var userId = User.GetUserId();
        if (userId == null) return Challenge();
        switch (await _comments.DeleteAsync(commentId, userId))
        {
            case CommentDeleteResult.NotFound:
                TempData["Error"] = "Коментар не знайдено – можливо, його вже видалено.";
                break;
            case CommentDeleteResult.NotOwner:
                return Forbid();                                    // 403: чужий коментар
            default:
                TempData["Message"] = "Ваш коментар видалено.";
                break;
        }
        return Redirect(Url.Page("Details", new { id }) + "#comments");
    }

    private async Task<bool> LoadAsync(int id)
    {
        var a = await _articles.GetByIdAsync(id);
        if (a == null) return false;
        Article = a;
        Comments = await _comments.GetForArticleAsync(id);
        Related = (await _articles.GetPageAsync(new ArticleQuery { RubricId = a.RubricId }))
            .Where(x => x.Id != id).Take(3).ToList();
        CurrentUserId = User.GetUserId();
        return true;
    }
}
