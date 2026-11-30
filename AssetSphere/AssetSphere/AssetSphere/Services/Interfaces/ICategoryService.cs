using AssetSphere.Models;

namespace AssetSphere.Services.Interfaces;

public interface ICategoryService
{
    Task<List<Category>> GetAllAsync(bool includeInactive = true);
    Task<Category?> GetByIdAsync(int id);
    Task<(bool Success, string? Error)> CreateAsync(Category category);
    Task<(bool Success, string? Error)> UpdateAsync(Category category);
    Task<(bool Success, string? Error)> DeleteAsync(int id);
}
