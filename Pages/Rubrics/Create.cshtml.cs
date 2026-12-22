using NewsPortal.Models;
using NewsPortal.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace NewsPortal.Pages.Rubrics;

public class CreateModel : PageModel
{
    public const string DuplicateName = "Рубрика з такою назвою вже існує.";
    private readonly IRubricService _rubrics;
    public CreateModel(IRubricService rubrics) => _rubrics = rubrics;

    [BindProperty]
    public Rubric Rubric { get; set; } = new();

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        ModelState.Remove("Rubric.Articles");
        if (!ModelState.IsValid) return Page();
        if (await _rubrics.CreateAsync(Rubric) == SaveResult.Duplicate)
        {
            ModelState.AddModelError("Rubric.Name", DuplicateName);
            return Page();
        }
        TempData["Message"] = $"Рубрику «{Rubric.Name}» додано.";
        return RedirectToPage("Index");
    }
}
