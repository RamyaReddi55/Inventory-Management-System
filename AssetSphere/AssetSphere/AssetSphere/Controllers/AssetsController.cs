using AssetSphere.Authorization;
using AssetSphere.Data;
using AssetSphere.Models;
using AssetSphere.Services.Interfaces;
using AssetSphere.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AssetSphere.Controllers;

public class AssetsController : BaseController
{
    private readonly IAssetService _assetService;
    private readonly ICategoryService _categoryService;
    private readonly ApplicationDbContext _db;

    public AssetsController(IAssetService assetService, ICategoryService categoryService, ApplicationDbContext db)
    {
        _assetService = assetService;
        _categoryService = categoryService;
        _db = db;
    }

    [HasPermission(Permissions.ViewAsset)]
    public async Task<IActionResult> Index(string? keyword, int? categoryId, AssetStatus? status,
        string? location, string? department, int page = 1)
    {
        var filter = new AssetSearchFilter
        {
            Keyword = keyword,
            CategoryId = categoryId,
            Status = status,
            Location = location,
            Department = department,
            Page = page < 1 ? 1 : page,
            PageSize = 10
        };

        var result = await _assetService.SearchAsync(filter);

        var vm = new AssetListViewModel
        {
            Keyword = keyword,
            CategoryId = categoryId,
            Status = status,
            Location = location,
            Department = department,
            Assets = result.Items,
            Categories = await _categoryService.GetAllAsync(includeInactive: false),
            Locations = await _db.Assets.Select(a => a.Location).Where(l => l != null).Distinct().ToListAsync()!,
            Departments = await _db.Assets.Select(a => a.Department).Where(d => d != null).Distinct().ToListAsync()!,
            Page = result.Page,
            PageSize = result.PageSize,
            TotalCount = result.TotalCount
        };

        return View(vm);
    }

    [HasPermission(Permissions.ViewAsset)]
    public async Task<IActionResult> Details(int id)
    {
        var asset = await _assetService.GetByIdAsync(id);
        if (asset is null) return NotFound();
        return View(asset);
    }

    [HasPermission(Permissions.CreateAsset)]
    public async Task<IActionResult> Create()
    {
        var vm = new AssetFormViewModel
        {
            Categories = await _categoryService.GetAllAsync(includeInactive: false),
            AssignableUsers = await _db.Users.Where(u => u.IsActive).Include(u => u.Role).ToListAsync()
        };
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [HasPermission(Permissions.CreateAsset)]
    public async Task<IActionResult> Create(AssetFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await RehydrateLookups(model);
            return View(model);
        }

        var asset = new Asset
        {
            AssetCode = model.AssetCode.Trim(),
            AssetName = model.AssetName.Trim(),
            CategoryId = model.CategoryId,
            Description = model.Description,
            SerialNumber = model.SerialNumber,
            PurchaseDate = model.PurchaseDate,
            PurchaseCost = model.PurchaseCost,
            Location = model.Location,
            Department = model.Department,
            AssignedToUserId = model.AssignedToUserId,
            Status = model.Status
        };

        var (success, error, created) = await _assetService.CreateAsync(asset, CurrentUserFullName);
        if (!success)
        {
            ModelState.AddModelError(string.Empty, error ?? "Unable to save the asset. Please verify the entered information and try again.");
            await RehydrateLookups(model);
            return View(model);
        }

        TempData["ToastSuccess"] = $"Asset '{created!.AssetName}' ({created.AssetCode}) was created successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HasPermission(Permissions.EditAsset)]
    public async Task<IActionResult> Edit(int id)
    {
        var asset = await _assetService.GetByIdAsync(id);
        if (asset is null) return NotFound();

        var vm = new AssetFormViewModel
        {
            Id = asset.Id,
            AssetCode = asset.AssetCode,
            AssetName = asset.AssetName,
            CategoryId = asset.CategoryId,
            Description = asset.Description,
            SerialNumber = asset.SerialNumber,
            PurchaseDate = asset.PurchaseDate,
            PurchaseCost = asset.PurchaseCost,
            Location = asset.Location,
            Department = asset.Department,
            AssignedToUserId = asset.AssignedToUserId,
            Status = asset.Status,
            Categories = await _categoryService.GetAllAsync(includeInactive: false),
            AssignableUsers = await _db.Users.Where(u => u.IsActive).Include(u => u.Role).ToListAsync()
        };
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [HasPermission(Permissions.EditAsset)]
    public async Task<IActionResult> Edit(int id, AssetFormViewModel model)
    {
        if (id != model.Id) return BadRequest();

        if (!ModelState.IsValid)
        {
            await RehydrateLookups(model);
            return View(model);
        }

        var asset = new Asset
        {
            Id = model.Id,
            AssetCode = model.AssetCode.Trim(),
            AssetName = model.AssetName.Trim(),
            CategoryId = model.CategoryId,
            Description = model.Description,
            SerialNumber = model.SerialNumber,
            PurchaseDate = model.PurchaseDate,
            PurchaseCost = model.PurchaseCost,
            Location = model.Location,
            Department = model.Department,
            AssignedToUserId = model.AssignedToUserId,
            Status = model.Status
        };

        var (success, error) = await _assetService.UpdateAsync(asset, CurrentUserFullName);
        if (!success)
        {
            ModelState.AddModelError(string.Empty, error ?? "Unable to save the asset. Please verify the entered information and try again.");
            await RehydrateLookups(model);
            return View(model);
        }

        TempData["ToastSuccess"] = $"Asset '{model.AssetName}' was updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HasPermission(Permissions.DeleteAsset)]
    public async Task<IActionResult> Delete(int id)
    {
        var asset = await _assetService.GetByIdAsync(id);
        if (asset is null) return NotFound();
        return View(asset); // Confirmation view (BR-010)
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [HasPermission(Permissions.DeleteAsset)]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var (success, error) = await _assetService.DeleteAsync(id, CurrentUserFullName);
        TempData[success ? "ToastSuccess" : "ToastError"] = success ? "Asset deleted successfully." : error;
        return RedirectToAction(nameof(Index));
    }

    private async Task RehydrateLookups(AssetFormViewModel model)
    {
        model.Categories = await _categoryService.GetAllAsync(includeInactive: false);
        model.AssignableUsers = await _db.Users.Where(u => u.IsActive).Include(u => u.Role).ToListAsync();
    }
}
