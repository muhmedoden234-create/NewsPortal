using NewsPortal.Models;
using NewsPortal.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace NewsPortal.Pages.Rubrics;

public class DeleteModel : PageModel
{
    private readonly IRubricService _rubrics;
    public DeleteModel(IRubricService rubrics) => _rubrics = rubrics;

    public RubricRow Row { get; private set; } = default!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var row = (await _rubrics.GetRowsAsync()).FirstOrDefault(r => r.Id == id);
        if (row == null) return NotFound();
        Row = row;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var r = await _rubrics.GetByIdAsync(id);
        switch (await _rubrics.DeleteAsync(id))
        {
            case RubricDeleteResult.NotFound:
                TempData["Error"] = "Рубрику вже видалено.";
                break;
            case RubricDeleteResult.HasArticles:
                TempData["Error"] = $"Рубрику «{r?.Name}» не можна видалити: у ній є статті. Спочатку перенесіть або видаліть їх.";
                break;
            default:
                TempData["Message"] = $"Рубрику «{r?.Name}» видалено.";
                break;
        }
        return RedirectToPage("Index");
    }
}
