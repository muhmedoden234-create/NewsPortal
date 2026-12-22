using NewsPortal.Models;
using NewsPortal.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace NewsPortal.Pages.Articles;

public class EditModel : PageModel
{
    private readonly IArticleService _articles;
    private readonly IRubricService _rubrics;

    public EditModel(IArticleService articles, IRubricService rubrics)
    {
        _articles = articles;
        _rubrics = rubrics;
    }

    [BindProperty]
    public Article Article { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var a = await _articles.GetByIdAsync(id);
        if (a == null) return NotFound();
        Article = a;
        await LoadRubricsAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        Article.Id = id;                                                // Id береться з маршруту, а не з форми
        if (ModelState.IsValid && await _rubrics.GetByIdAsync(Article.RubricId) == null)
            ModelState.AddModelError("Article.RubricId", "Обраної рубрики не існує.");
        if (ModelState.IsValid && await _articles.TitleExistsAsync(Article.Title, exceptId: id))
            ModelState.AddModelError("Article.Title", CreateModel.DuplicateTitle);
        if (!ModelState.IsValid)
        {
            await LoadRubricsAsync();
            return Page();
        }

        switch (await _articles.UpdateAsync(Article, Article.RowVersion))
        {
            case SaveResult.NotFound:
                return NotFound();
            case SaveResult.Concurrency:
                var current = await _articles.GetByIdAsync(id);
                ModelState.Clear();
                if (current != null) Article = current;
                ModelState.AddModelError(string.Empty,
                    "Статтю змінив інший редактор. Нижче показано актуальні дані – внесіть зміни повторно та збережіть.");
                await LoadRubricsAsync();
                return Page();
        }
        TempData["Message"] = $"Статтю «{Article.Title}» оновлено.";
        return RedirectToPage("Details", new { id });
    }

    private async Task LoadRubricsAsync() =>
        ViewData["Rubrics"] = new SelectList(await _rubrics.GetAllAsync(), "Id", "Name");
}
