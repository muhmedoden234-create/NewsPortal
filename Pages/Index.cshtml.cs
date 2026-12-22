using NewsPortal.Models;
using NewsPortal.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Options;

namespace NewsPortal.Pages;

// Головна сторінка: головна новина, свіжі статті, найпопулярніше та рубрики
public class IndexModel : PageModel
{
    private readonly IArticleService _articles;
    private readonly IRubricService _rubrics;
    private readonly NewsOptions _options;

    public IndexModel(IArticleService articles, IRubricService rubrics, IOptions<NewsOptions> options)
    {
        _articles = articles;
        _rubrics = rubrics;
        _options = options.Value;
    }

    public NewsStats Stats { get; private set; } = new(0, 0, 0, 0, 0);
    public List<Article> Latest { get; private set; } = new();
    public List<Article> Popular { get; private set; } = new();
    public List<RubricRow> Rubrics { get; private set; } = new();

    public async Task OnGetAsync()
    {
        Stats = await _articles.GetStatsAsync();
        Latest = await _articles.GetLatestAsync(7);
        Popular = await _articles.GetPopularAsync(_options.TopCount);
        Rubrics = await _rubrics.GetRowsAsync();
    }
}
