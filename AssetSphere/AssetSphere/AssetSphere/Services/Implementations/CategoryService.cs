using AssetSphere.Data;
using AssetSphere.Models;
using AssetSphere.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AssetSphere.Services.Implementations;

public class CategoryService : ICategoryService
{
    private readonly ApplicationDbContext _db;
    public CategoryService(ApplicationDbContext db) => _db = db;

    public async Task<List<Category>> GetAllAsync(bool includeInactive = true)
    {
        var query = _db.Categories.AsQueryable();
        if (!includeInactive) query = query.Where(c => c.IsActive);
        return await query.OrderBy(c => c.Name).ToListAsync();
    }

    public async Task<Category?> GetByIdAsync(int id) => await _db.Categories.FindAsync(id);

    public async Task<(bool Success, string? Error)> CreateAsync(Category category)
    {
        if (await _db.Categories.AnyAsync(c => c.Name == category.Name))
            return (false, "A category with this name already exists.");

        _db.Categories.Add(category);
        await _db.SaveChangesAsync();
        return (true, null);
    }

    public async Task<(bool Success, string? Error)> UpdateAsync(Category category)
    {
        var existing = await _db.Categories.FindAsync(category.Id);
        if (existing is null) return (false, "Category not found.");

        if (await _db.Categories.AnyAsync(c => c.Name == category.Name && c.Id != category.Id))
            return (false, "A category with this name already exists.");

        existing.Name = category.Name;
        existing.Description = category.Description;
        existing.IsActive = category.IsActive;
        await _db.SaveChangesAsync();
        return (true, null);
    }

    public async Task<(bool Success, string? Error)> DeleteAsync(int id)
    {
        var existing = await _db.Categories.FindAsync(id);
        if (existing is null) return (false, "Category not found.");

        var inUse = await _db.Assets.AnyAsync(a => a.CategoryId == id);
        if (inUse)
        {
            // Soft-disable instead of hard delete so existing assets keep a valid category.
            existing.IsActive = false;
            await _db.SaveChangesAsync();
            return (true, null);
        }

        _db.Categories.Remove(existing);
        await _db.SaveChangesAsync();
        return (true, null);
    }
}
