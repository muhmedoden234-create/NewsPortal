using NewsPortal.Models;
using NewsPortal.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace NewsPortal.Pages.Articles;

public class CreateModel : PageModel
{
    public const string DuplicateTitle = "Стаття з таким заголовком уже є. Уточніть заголовок.";

    private readonly IArticleService _articles;
    private readonly IRubricService _rubrics;

    public CreateModel(IArticleService articles, IRubricService rubrics)
    {
        _articles = articles;
        _rubrics = rubrics;
    }

    [BindProperty]
    public Article Article { get; set; } = new();

    public async Task OnGetAsync(int? rubricId)
    {
        Article.PublishDate = DateTime.Today;            // нова стаття – сьогоднішня (значок «Нове»)
        if (rubricId is > 0) Article.RubricId = rubricId.Value;
        await LoadRubricsAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (ModelState.IsValid && await _rubrics.GetByIdAsync(Article.RubricId) == null)
            ModelState.AddModelError("Article.RubricId", "Обраної рубрики не існує.");
        if (ModelState.IsValid && await _articles.TitleExistsAsync(Article.Title))
            ModelState.AddModelError("Article.Title", DuplicateTitle);
        if (!ModelState.IsValid)
        {
            await LoadRubricsAsync();
            return Page();
        }
        await _articles.CreateAsync(Article);
        TempData["Message"] = $"Статтю «{Article.Title}» опубліковано.";
        return RedirectToPage("Details", new { id = Article.Id });     // PRG
    }

    private async Task LoadRubricsAsync() =>
        ViewData["Rubrics"] = new SelectList(await _rubrics.GetAllAsync(), "Id", "Name");
}
