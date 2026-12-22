using NewsPortal.Models;

namespace NewsPortal.Services;

public interface IRubricService
{
    Task<List<Rubric>> GetAllAsync();
    Task<List<RubricRow>> GetRowsAsync();
    Task<Rubric?> GetByIdAsync(int id);
    Task<Rubric?> GetByNameAsync(string name);
    Task<bool> NameExistsAsync(string name, int exceptId = 0);
    Task<SaveResult> CreateAsync(Rubric rubric);
    Task<SaveResult> UpdateAsync(Rubric rubric);
    Task<RubricDeleteResult> DeleteAsync(int id);
}
