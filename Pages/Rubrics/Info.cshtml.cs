using NewsPortal.Models;
using NewsPortal.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace NewsPortal.Pages.Rubrics;

// Маршрут варіанта: /Rubrics/Info/{rubric} – рубрика за назвою та її статті
public class InfoModel : PageModel
{
    private readonly IRubricService _rubrics;
    public InfoModel(IRubricService rubrics) => _rubrics = rubrics;

    public Rubric? Rubric { get; private set; }
    public string? Requested { get; private set; }
    public List<Rubric> All { get; private set; } = new();

    public async Task<IActionResult> OnGetAsync(string? rubric)
    {
        // Без параметра – перелік рубрик
        if (string.IsNullOrWhiteSpace(rubric)) return RedirectToPage("Index");
        Requested = rubric;
        Rubric = await _rubrics.GetByNameAsync(rubric);
        if (Rubric == null)
        {
            Response.StatusCode = StatusCodes.Status404NotFound;    // сторінка з підказкою, але код 404
            All = await _rubrics.GetAllAsync();
        }
        return Page();
    }
}
