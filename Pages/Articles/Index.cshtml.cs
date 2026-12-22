using System.Globalization;
using System.Text;
using NewsPortal.Models;
using NewsPortal.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace NewsPortal.Pages.Articles;

// Стрічка статей: пошук, фільтри, сортування, пагінація, дві форми подання та експорт у CSV
public class IndexModel : PageModel
{
    private readonly IArticleService _articles;
    private readonly IRubricService _rubrics;

    public IndexModel(IArticleService articles, IRubricService rubrics)
    {
        _articles = articles;
        _rubrics = rubrics;
    }

    // Рядок запиту: ?search=&rubricId=&author=&dateFrom=&newOnly=true&sort=&pageIndex=&view=table
    [BindProperty(SupportsGet = true)] public string? Search { get; set; }
    [BindProperty(SupportsGet = true)] public int? RubricId { get; set; }
    [BindProperty(SupportsGet = true)] public string? Author { get; set; }
    [BindProperty(SupportsGet = true)] public DateTime? DateFrom { get; set; }
    [BindProperty(SupportsGet = true)] public bool NewOnly { get; set; }
    [BindProperty(SupportsGet = true)] public string? Sort { get; set; }
    [BindProperty(SupportsGet = true)] public int PageIndex { get; set; } = 1;
    [BindProperty(SupportsGet = true)] public string? View { get; set; }

    public PaginatedList<Article> Articles { get; private set; } = new(new(), 0, 1, 1);
    public SelectList RubricOptions { get; private set; } = default!;
    public SelectList AuthorOptions { get; private set; } = default!;
    public bool TableView => View == "table";
    public bool HasFilters => !string.IsNullOrWhiteSpace(Search) || RubricId is > 0 || !string.IsNullOrWhiteSpace(Author)
                              || DateFrom.HasValue || NewOnly;

    public ArticleQuery Query => new()
    {
        Search = Search, RubricId = RubricId, Author = Author, DateFrom = DateFrom,
        NewOnly = NewOnly, Sort = Sort, PageIndex = PageIndex
    };

    // Наступний напрям сортування для заголовка стовпця (дата: за замовчуванням спадання)
    public string SortFor(string column) => column switch
    {
        "date" => string.IsNullOrEmpty(Sort) ? "date" : "",
        "views" => Sort == "views_desc" ? "views" : "views_desc",
        _ => Sort == column ? column + "_desc" : column
    };
    public string SortIcon(string column) => column switch
    {
        "date" => string.IsNullOrEmpty(Sort) ? " ▼" : Sort == "date" ? " ▲" : "",
        _ => Sort == column ? " ▲" : Sort == column + "_desc" ? " ▼" : ""
    };

    public Dictionary<string, string> Route(string? sort = null, int? page = null, string? view = null)
    {
        var d = Query.ToRouteData(sort, page);
        if (sort == "") d.Remove("sort");
        if ((view ?? View) == "table") d["view"] = "table";
        return d;
    }

    public async Task OnGetAsync()
    {
        Articles = await _articles.GetPageAsync(Query);
        RubricOptions = new SelectList(await _rubrics.GetAllAsync(), "Id", "Name", RubricId);
        AuthorOptions = new SelectList(await _articles.GetAuthorsAsync(), Author);
    }

    // Експорт поточної вибірки у CSV: /Articles?handler=Export
    public async Task<IActionResult> OnGetExportAsync()
    {
        var list = await _articles.GetFilteredAsync(Query);
        var sb = new StringBuilder();
        sb.AppendLine("Id;Заголовок;Рубрика;Автор;Дата публікації;Переглядів");
        foreach (var a in list)
            sb.AppendLine(string.Join(";", a.Id, Csv(a.Title), Csv(a.RubricName), Csv(a.Author),
                a.PublishDate.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture), a.Views));
        var bytes = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray();
        return File(bytes, "text/csv", "articles.csv");               // UTF-8 з BOM, розділювач «;»
    }

    // Екранування поля CSV; значення, що починаються з = + - @, не стануть формулою в Excel
    private static string Csv(string? value)
    {
        value ??= "";
        if (value.Length > 0 && "=+-@".Contains(value[0])) value = "'" + value;
        return value.IndexOfAny(new[] { ';', '"', '\n', '\r' }) >= 0
            ? "\"" + value.Replace("\"", "\"\"") + "\""
            : value;
    }
}
