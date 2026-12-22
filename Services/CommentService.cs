using NewsPortal.Data;
using NewsPortal.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace NewsPortal.Services;

// Коментування статей: додавання, перевірка порожнього тексту, видалення лише власного коментаря
public class CommentService : ICommentService
{
    public const int MaxLength = 1000;

    private readonly AppDbContext _db;
    private readonly NewsOptions _options;
    private readonly ILogger<CommentService> _logger;

    public CommentService(AppDbContext db, IOptions<NewsOptions> options, ILogger<CommentService> logger)
    {
        _db = db;
        _options = options.Value;
        _logger = logger;
    }

    public Task<List<Comment>> GetForArticleAsync(int articleId) =>
        _db.Comments.AsNoTracking()
            .Where(c => c.ArticleId == articleId)
            .OrderBy(c => c.CreatedAt).ThenBy(c => c.Id)
            .ToListAsync();

    public Task<List<Comment>> GetByUserAsync(string userId) =>
        _db.Comments.AsNoTracking().Include(c => c.Article)
            .Where(c => c.UserId == userId)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();

    public async Task<CommentResult> AddAsync(int articleId, string userId, string userEmail, string? text)
    {
        // Порожній коментар (або лише пробіли) відхиляється – перевірка на сервері, а не лише у браузері
        var clean = (text ?? "").Trim();
        if (clean.Length == 0) return CommentResult.Empty;
        if (clean.Length > MaxLength) return CommentResult.TooLong;
        if (!await _db.Articles.AnyAsync(a => a.Id == articleId)) return CommentResult.ArticleNotFound;

        // Захист від спаму: не більше N коментарів за годину від одного користувача
        var hourAgo = DateTime.Now.AddHours(-1);
        int recent = await _db.Comments.CountAsync(c => c.UserId == userId && c.CreatedAt >= hourAgo);
        if (recent >= _options.MaxCommentsPerHour) return CommentResult.TooMany;

        _db.Comments.Add(new Comment
        {
            ArticleId = articleId,
            UserId = userId,
            UserEmail = userEmail,
            Text = clean,
            CreatedAt = DateTime.Now
        });
        await _db.SaveChangesAsync();
        _logger.LogInformation("Користувач {User} прокоментував статтю {Article}", userEmail, articleId);
        return CommentResult.Ok;
    }

    public async Task<CommentDeleteResult> DeleteAsync(int commentId, string userId)
    {
        var comment = await _db.Comments.FindAsync(commentId);
        if (comment == null) return CommentDeleteResult.NotFound;
        // Видалити можна лише власний коментар: власник перевіряється на сервері за Id з cookie
        if (comment.UserId != userId)
        {
            _logger.LogWarning("Користувач {User} намагався видалити чужий коментар {Id}", userId, commentId);
            return CommentDeleteResult.NotOwner;
        }
        _db.Comments.Remove(comment);
        await _db.SaveChangesAsync();
        _logger.LogInformation("Коментар {Id} видалено автором", commentId);
        return CommentDeleteResult.Ok;
    }
}
