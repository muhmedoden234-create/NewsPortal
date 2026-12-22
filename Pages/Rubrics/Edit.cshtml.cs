using NewsPortal.Models;
using NewsPortal.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace NewsPortal.Pages.Rubrics;

public class EditModel : PageModel
{
    private readonly IRubricService _rubrics;
    public EditModel(IRubricService rubrics) => _rubrics = rubrics;

    [BindProperty]
    public Rubric Rubric { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var r = await _rubrics.GetByIdAsync(id);
        if (r == null) return NotFound();
        Rubric = r;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        Rubric.Id = id;
        ModelState.Remove("Rubric.Articles");
        if (!ModelState.IsValid) return Page();
        switch (await _rubrics.UpdateAsync(Rubric))
        {
            case SaveResult.NotFound: return NotFound();
            case SaveResult.Duplicate:
                ModelState.AddModelError("Rubric.Name", CreateModel.DuplicateName);
                return Page();
        }
        TempData["Message"] = $"Рубрику «{Rubric.Name}» оновлено.";
        return RedirectToPage("Index");
    }
}
