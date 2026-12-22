namespace NewsPortal.Models;

// Параметри пошуку, фільтрації, сортування і пагінації стрічки статей
public class ArticleQuery
{
    public string? Search { get; set; }
    public int? RubricId { get; set; }
    public string? Author { get; set; }
    public DateTime? DateFrom { get; set; }
    public bool NewOnly { get; set; }
    public string? Sort { get; set; }
    public int PageIndex { get; set; } = 1;

    // Параметри для тег-хелпера asp-all-route-data: зберігають стан під час переходів
    public Dictionary<string, string> ToRouteData(string? sort = null, int? page = null)
    {
        var d = new Dictionary<string, string>();
        if (!string.IsNullOrWhiteSpace(Search)) d["search"] = Search;
        if (RubricId is > 0) d["rubricId"] = RubricId.Value.ToString();
        if (!string.IsNullOrWhiteSpace(Author)) d["author"] = Author;
        if (DateFrom.HasValue) d["dateFrom"] = DateFrom.Value.ToString("yyyy-MM-dd");
        if (NewOnly) d["newOnly"] = "true";
        var s = sort ?? Sort;
        if (!string.IsNullOrWhiteSpace(s)) d["sort"] = s;
        if (page is > 1) d["pageIndex"] = page.Value.ToString();
        return d;
    }
}
