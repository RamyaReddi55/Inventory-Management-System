using AssetSphere.Authorization;
using AssetSphere.Models;
using AssetSphere.Services.Interfaces;
using AssetSphere.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace AssetSphere.Controllers;

[HasPermission(Permissions.ManageOrganization)] // Category management restricted to Asset Manager (SRS section 5/7.4)
public class CategoriesController : BaseController
{
    private readonly ICategoryService _categoryService;
    public CategoriesController(ICategoryService categoryService) => _categoryService = categoryService;

    public async Task<IActionResult> Index() => View(await _categoryService.GetAllAsync());

    public IActionResult Create() => View(new CategoryFormViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CategoryFormViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var (success, error) = await _categoryService.CreateAsync(new Category
        {
            Name = model.Name.Trim(),
            Description = model.Description,
            IsActive = model.IsActive
        });

        if (!success)
        {
            ModelState.AddModelError(string.Empty, error!);
            return View(model);
        }

        TempData["ToastSuccess"] = "Category created successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var category = await _categoryService.GetByIdAsync(id);
        if (category is null) return NotFound();

        return View(new CategoryFormViewModel
        {
            Id = category.Id,
            Name = category.Name,
            Description = category.Description,
            IsActive = category.IsActive
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, CategoryFormViewModel model)
    {
        if (id != model.Id) return BadRequest();
        if (!ModelState.IsValid) return View(model);

        var (success, error) = await _categoryService.UpdateAsync(new Category
        {
            Id = model.Id,
            Name = model.Name.Trim(),
            Description = model.Description,
            IsActive = model.IsActive
        });

        if (!success)
        {
            ModelState.AddModelError(string.Empty, error!);
            return View(model);
        }

        TempData["ToastSuccess"] = "Category updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var (success, error) = await _categoryService.DeleteAsync(id);
        TempData[success ? "ToastSuccess" : "ToastError"] = success ? "Category removed successfully." : error;
        return RedirectToAction(nameof(Index));
    }
}
