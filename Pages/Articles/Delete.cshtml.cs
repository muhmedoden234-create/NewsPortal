using NewsPortal.Models;
using NewsPortal.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace NewsPortal.Pages.Articles;

public class DeleteModel : PageModel
{
    private readonly IArticleService _articles;
    private readonly ICommentService _comments;

    public DeleteModel(IArticleService articles, ICommentService comments)
    {
        _articles = articles;
        _comments = comments;
    }

    public Article Article { get; private set; } = default!;
    public int CommentCount { get; private set; }

    [BindProperty]
    public byte[]? RowVersion { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var a = await _articles.GetByIdAsync(id);
        if (a == null) return NotFound();
        Article = a;
        RowVersion = a.RowVersion;
        CommentCount = (await _comments.GetForArticleAsync(id)).Count;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var a = await _articles.GetByIdAsync(id);
        if (a == null)
        {
            TempData["Error"] = "Статтю вже видалено.";
            return RedirectToPage("Index");
        }
        switch (await _articles.DeleteAsync(id, RowVersion))
        {
            case SaveResult.Concurrency:
                TempData["Error"] = "Статтю щойно змінив інший редактор. Перевірте дані й підтвердьте видалення ще раз.";
                return RedirectToPage(new { id });
            case SaveResult.NotFound:
                TempData["Error"] = "Статтю вже видалено.";
                return RedirectToPage("Index");
        }
        TempData["Message"] = $"Статтю «{a.Title}» видалено.";
        return RedirectToPage("Index");
    }
}
