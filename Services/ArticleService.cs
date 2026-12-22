using NewsPortal.Data;
using NewsPortal.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace NewsPortal.Services;

public class ArticleService : IArticleService
{
    private readonly AppDbContext _db;
    private readonly NewsOptions _options;
    private readonly ILogger<ArticleService> _logger;

    public ArticleService(AppDbContext db, IOptions<NewsOptions> options, ILogger<ArticleService> logger)
    {
        _db = db;
        _options = options.Value;
        _logger = logger;
    }

    // Пошук + фільтри + сортування формують один IQueryable; SQL виконується лише під час матеріалізації
    private IQueryable<Article> BuildQuery(ArticleQuery q)
    {
        IQueryable<Article> articles = _db.Articles
            .AsNoTracking()                         // лише читання – без відстеження змін
            .Include(a => a.Rubric);                // жадібне завантаження рубрики (JOIN)

        if (!string.IsNullOrWhiteSpace(q.Search))
        {
            var s = q.Search.Trim().ToLower();      // пошук без урахування регістру
            articles = articles.Where(a => a.Title.ToLower().Contains(s)
                                        || a.Author.ToLower().Contains(s)
                                        || (a.Lead != null && a.Lead.ToLower().Contains(s)));
        }
        if (q.RubricId is > 0)
            articles = articles.Where(a => a.RubricId == q.RubricId);
        if (!string.IsNullOrWhiteSpace(q.Author))
            articles = articles.Where(a => a.Author == q.Author);
        if (q.DateFrom.HasValue)
            articles = articles.Where(a => a.PublishDate >= q.DateFrom.Value.Date);
        if (q.NewOnly)
        {
            var today = DateTime.Today;
            articles = articles.Where(a => a.PublishDate == today);
        }

        return q.Sort switch
        {
            "date" => articles.OrderBy(a => a.PublishDate).ThenBy(a => a.Title),
            "title" => articles.OrderBy(a => a.Title),
            "title_desc" => articles.OrderByDescending(a => a.Title),
            "views" => articles.OrderBy(a => a.Views).ThenBy(a => a.Title),
            "views_desc" => articles.OrderByDescending(a => a.Views).ThenBy(a => a.Title),
            "rubric" => articles.OrderBy(a => a.Rubric!.Name).ThenByDescending(a => a.PublishDate),
            "author" => articles.OrderBy(a => a.Author).ThenByDescending(a => a.PublishDate),
            _ => articles.OrderByDescending(a => a.PublishDate).ThenByDescending(a => a.Id)   // спочатку свіжі
        };
    }

    public Task<PaginatedList<Article>> GetPageAsync(ArticleQuery query) =>
        PaginatedList<Article>.CreateAsync(BuildQuery(query), query.PageIndex, _options.PageSize);

    public Task<List<Article>> GetFilteredAsync(ArticleQuery query) => BuildQuery(query).ToListAsync();

    public Task<Article?> GetByIdAsync(int id) =>
        _db.Articles.AsNoTracking().Include(a => a.Rubric).FirstOrDefaultAsync(a => a.Id == id);

    public Task<List<Article>> GetLatestAsync(int count) =>
        _db.Articles.AsNoTracking().Include(a => a.Rubric)
            .OrderByDescending(a => a.PublishDate).ThenByDescending(a => a.Id).Take(count).ToListAsync();

    public Task<List<Article>> GetPopularAsync(int count) =>
        _db.Articles.AsNoTracking().Include(a => a.Rubric)
            .OrderByDescending(a => a.Views).ThenBy(a => a.Title).Take(count).ToListAsync();

    public Task<List<string>> GetAuthorsAsync() =>
        _db.Articles.Select(a => a.Author).Distinct().OrderBy(a => a).ToListAsync();

    public async Task<NewsStats> GetStatsAsync()
    {
        var today = DateTime.Today;
        int articles = await _db.Articles.CountAsync();
        int rubrics = await _db.Rubrics.CountAsync();
        int views = await _db.Articles.SumAsync(a => (int?)a.Views) ?? 0;
        int newToday = await _db.Articles.CountAsync(a => a.PublishDate == today);
        int comments = await _db.Comments.CountAsync();
        return new NewsStats(articles, rubrics, views, newToday, comments);
    }

    public async Task<bool> TitleExistsAsync(string title, int exceptId = 0)
    {
        var t = NormalizeTitle(title).ToLower();
        return await _db.Articles.AnyAsync(a => a.Id != exceptId && a.Title.ToLower() == t);
    }

    public async Task<SaveResult> CreateAsync(Article article)
    {
        article.Id = 0;                                 // Id генерує база (захист від overposting)
        article.RowVersion = null;
        article.Rubric = null;
        article.Views = Math.Max(0, article.Views);
        Normalize(article);
        _db.Articles.Add(article);
        await _db.SaveChangesAsync();                   // INSERT
        _logger.LogInformation("Додано статтю {Id} «{Title}» ({Author})", article.Id, article.Title, article.Author);
        return SaveResult.Ok;
    }

    public async Task<SaveResult> UpdateAsync(Article article, byte[]? originalRowVersion)
    {
        var entity = await _db.Articles.FindAsync(article.Id);
        if (entity == null) return SaveResult.NotFound;

        // Оригінальне значення RowVersion з форми: EF Core додасть його в умову WHERE
        _db.Entry(entity).Property(e => e.RowVersion).OriginalValue = originalRowVersion;

        // Копіюємо лише дозволені поля (захист від overposting)
        Normalize(article);
        entity.Title = article.Title;
        entity.RubricId = article.RubricId;
        entity.Author = article.Author;
        entity.PublishDate = article.PublishDate;
        entity.Views = article.Views;
        entity.Lead = article.Lead;
        entity.Body = article.Body;
        try
        {
            await _db.SaveChangesAsync();               // UPDATE ... WHERE Id AND RowVersion
            _logger.LogInformation("Оновлено статтю {Id} «{Title}»", entity.Id, entity.Title);
            return SaveResult.Ok;
        }
        catch (DbUpdateConcurrencyException)
        {
            _logger.LogWarning("Конфлікт паралельних змін під час редагування статті {Id}", article.Id);
            return await _db.Articles.AnyAsync(a => a.Id == article.Id) ? SaveResult.Concurrency : SaveResult.NotFound;
        }
    }

    public async Task<SaveResult> DeleteAsync(int id, byte[]? originalRowVersion)
    {
        var entity = await _db.Articles.FindAsync(id);
        if (entity == null) return SaveResult.NotFound;
        if (originalRowVersion != null)
            _db.Entry(entity).Property(e => e.RowVersion).OriginalValue = originalRowVersion;
        _db.Articles.Remove(entity);                    // коментарі видаляються каскадно
        try
        {
            await _db.SaveChangesAsync();               // DELETE
            _logger.LogInformation("Видалено статтю {Id} «{Title}»", id, entity.Title);
            return SaveResult.Ok;
        }
        catch (DbUpdateConcurrencyException)
        {
            _logger.LogWarning("Конфлікт паралельних змін під час видалення статті {Id}", id);
            return SaveResult.Concurrency;
        }
    }

    // Обробник варіанта OnPostView: збільшити Views на 1.
    // Один атомарний UPDATE ... SET Views = Views + 1 – два одночасні запити не «з'їдять» перегляд.
    public async Task<int?> AddViewAsync(int id)
    {
        int rows = await _db.Articles.Where(a => a.Id == id)
            .ExecuteUpdateAsync(s => s.SetProperty(a => a.Views, a => a.Views + 1));
        if (rows == 0) return null;
        int views = await _db.Articles.Where(a => a.Id == id).Select(a => a.Views).FirstAsync();
        _logger.LogInformation("Стаття {Id}: +1 перегляд, разом {Views}", id, views);
        return views;
    }

    private static void Normalize(Article a)
    {
        a.Title = NormalizeTitle(a.Title);
        a.Author = string.Join(' ', (a.Author ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries));
        a.Lead = string.IsNullOrWhiteSpace(a.Lead) ? null : a.Lead.Trim();
        a.Body = (a.Body ?? "").Trim();
        a.PublishDate = a.PublishDate.Date;
    }

    // Зайві пробіли в заголовку прибираються
    private static string NormalizeTitle(string? title) =>
        string.Join(' ', (title ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries));
}
