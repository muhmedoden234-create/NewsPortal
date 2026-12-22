using NewsPortal.Models;

namespace NewsPortal.Services;

public interface ICommentService
{
    Task<List<Comment>> GetForArticleAsync(int articleId);
    Task<List<Comment>> GetByUserAsync(string userId);
    Task<CommentResult> AddAsync(int articleId, string userId, string userEmail, string? text);
    Task<CommentDeleteResult> DeleteAsync(int commentId, string userId);
}
