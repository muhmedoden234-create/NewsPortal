using NewsPortal.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace NewsPortal.Pages.Rubrics;

public class IndexModel : PageModel
{
    private readonly IRubricService _rubrics;
    public IndexModel(IRubricService rubrics) => _rubrics = rubrics;

    public List<RubricRow> Rows { get; private set; } = new();

    public async Task OnGetAsync() => Rows = await _rubrics.GetRowsAsync();
}
