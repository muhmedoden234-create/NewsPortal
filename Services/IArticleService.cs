using NewsPortal.Models;

namespace NewsPortal.Services;

public interface IArticleService
{
    Task<PaginatedList<Article>> GetPageAsync(ArticleQuery query);
    Task<List<Article>> GetFilteredAsync(ArticleQuery query);
    Task<Article?> GetByIdAsync(int id);
    Task<List<Article>> GetLatestAsync(int count);
    Task<List<Article>> GetPopularAsync(int count);
    Task<List<string>> GetAuthorsAsync();
    Task<NewsStats> GetStatsAsync();
    Task<bool> TitleExistsAsync(string title, int exceptId = 0);
    Task<SaveResult> CreateAsync(Article article);
    Task<SaveResult> UpdateAsync(Article article, byte[]? originalRowVersion);
    Task<SaveResult> DeleteAsync(int id, byte[]? originalRowVersion);
    Task<int?> AddViewAsync(int id);
}
