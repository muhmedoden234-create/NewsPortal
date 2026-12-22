using NewsPortal.Data;
using NewsPortal.Models;
using Microsoft.EntityFrameworkCore;

namespace NewsPortal.Services;

public class RubricService : IRubricService
{
    private readonly AppDbContext _db;
    private readonly ILogger<RubricService> _logger;

    public RubricService(AppDbContext db, ILogger<RubricService> logger)
    {
        _db = db;
        _logger = logger;
    }

    public Task<List<Rubric>> GetAllAsync() =>
        _db.Rubrics.AsNoTracking().OrderBy(r => r.Name).ToListAsync();

    // Проєкція: SQL обчислює кількість статей, суму переглядів і дату останньої публікації
    public Task<List<RubricRow>> GetRowsAsync() =>
        _db.Rubrics.AsNoTracking()
            .OrderBy(r => r.Name)
            .Select(r => new RubricRow(
                r.Id, r.Name, r.Description,
                r.Articles.Count,
                r.Articles.Sum(a => (int?)a.Views) ?? 0,
                r.Articles.Max(a => (DateTime?)a.PublishDate)))
            .ToListAsync();

    public Task<Rubric?> GetByIdAsync(int id) =>
        _db.Rubrics.AsNoTracking().FirstOrDefaultAsync(r => r.Id == id);

    // Маршрут /Rubrics/Info/{rubric}: рубрика за назвою разом зі статтями
    public Task<Rubric?> GetByNameAsync(string name)
    {
        var n = name.Trim().ToLower();
        return _db.Rubrics.AsNoTracking()
            .Include(r => r.Articles.OrderByDescending(a => a.PublishDate).ThenByDescending(a => a.Id))
            .FirstOrDefaultAsync(r => r.Name.ToLower() == n);
    }

    public Task<bool> NameExistsAsync(string name, int exceptId = 0)
    {
        var n = Clean(name).ToLower();
        return _db.Rubrics.AnyAsync(r => r.Id != exceptId && r.Name.ToLower() == n);
    }

    public async Task<SaveResult> CreateAsync(Rubric rubric)
    {
        rubric.Id = 0;                              // захист від overposting
        rubric.Articles = new();
        rubric.Name = Clean(rubric.Name);
        rubric.Description = string.IsNullOrWhiteSpace(rubric.Description) ? null : rubric.Description.Trim();
        if (await NameExistsAsync(rubric.Name)) return SaveResult.Duplicate;
        _db.Rubrics.Add(rubric);
        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException ex)                // унікальний індекс Name (одночасне додавання)
        {
            _logger.LogWarning(ex, "Рубрика «{Name}» уже існує", rubric.Name);
            _db.Entry(rubric).State = EntityState.Detached;
            return SaveResult.Duplicate;
        }
        _logger.LogInformation("Додано рубрику {Id} «{Name}»", rubric.Id, rubric.Name);
        return SaveResult.Ok;
    }

    public async Task<SaveResult> UpdateAsync(Rubric rubric)
    {
        var entity = await _db.Rubrics.FindAsync(rubric.Id);
        if (entity == null) return SaveResult.NotFound;
        var name = Clean(rubric.Name);
        if (await NameExistsAsync(name, rubric.Id)) return SaveResult.Duplicate;
        entity.Name = name;
        entity.Description = string.IsNullOrWhiteSpace(rubric.Description) ? null : rubric.Description.Trim();
        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            _logger.LogWarning(ex, "Не вдалося перейменувати рубрику {Id}", rubric.Id);
            return SaveResult.Duplicate;
        }
        _logger.LogInformation("Оновлено рубрику {Id} «{Name}»", entity.Id, entity.Name);
        return SaveResult.Ok;
    }

    // Рубрику зі статтями видалити не можна (DeleteBehavior.Restrict)
    public async Task<RubricDeleteResult> DeleteAsync(int id)
    {
        var entity = await _db.Rubrics.FindAsync(id);
        if (entity == null) return RubricDeleteResult.NotFound;
        if (await _db.Articles.AnyAsync(a => a.RubricId == id))
        {
            _logger.LogWarning("Спроба видалити рубрику {Id} «{Name}», у якій є статті", id, entity.Name);
            return RubricDeleteResult.HasArticles;
        }
        _db.Rubrics.Remove(entity);
        await _db.SaveChangesAsync();
        _logger.LogInformation("Видалено рубрику {Id} «{Name}»", id, entity.Name);
        return RubricDeleteResult.Ok;
    }

    private static string Clean(string? s) =>
        string.Join(' ', (s ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries));
}
