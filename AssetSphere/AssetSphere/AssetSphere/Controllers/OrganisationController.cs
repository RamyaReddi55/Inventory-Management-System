using AssetSphere.Authorization;
using AssetSphere.Models;
using AssetSphere.Services.Interfaces;
using AssetSphere.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace AssetSphere.Controllers;

[HasPermission(Permissions.ManageOrganization)]
public class OrganisationController : BaseController
{
    private readonly IOrganisationService _organisationService;
    private readonly IWebHostEnvironment _env;

    public OrganisationController(IOrganisationService organisationService, IWebHostEnvironment env)
    {
        _organisationService = organisationService;
        _env = env;
    }

    public async Task<IActionResult> Index()
    {
        var org = await _organisationService.GetAsync();
        return View(org is null ? new OrganisationFormViewModel() : new OrganisationFormViewModel
        {
            Id = org.Id,
            OrganisationName = org.OrganisationName,
            OrganisationCode = org.OrganisationCode,
            Address = org.Address,
            City = org.City,
            State = org.State,
            Country = org.Country,
            PostalCode = org.PostalCode,
            Phone = org.Phone,
            Email = org.Email,
            Website = org.Website,
            LogoPath = org.LogoPath
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(OrganisationFormViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        string? logoPath = model.LogoPath;
        if (model.LogoFile is { Length: > 0 })
        {
            var allowedExtensions = new[] { ".png", ".jpg", ".jpeg", ".svg" };
            var ext = Path.GetExtension(model.LogoFile.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(ext))
            {
                ModelState.AddModelError(nameof(model.LogoFile), "Logo must be a PNG, JPG or SVG image.");
                return View(model);
            }

            var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads", "logos");
            Directory.CreateDirectory(uploadsFolder);
            var fileName = $"logo-{Guid.NewGuid()}{ext}";
            var fullPath = Path.Combine(uploadsFolder, fileName);

            await using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await model.LogoFile.CopyToAsync(stream);
            }
            logoPath = $"/uploads/logos/{fileName}";
        }

        var (success, error) = await _organisationService.SaveAsync(new Organisation
        {
            Id = model.Id,
            OrganisationName = model.OrganisationName.Trim(),
            OrganisationCode = model.OrganisationCode,
            Address = model.Address,
            City = model.City,
            State = model.State,
            Country = model.Country,
            PostalCode = model.PostalCode,
            Phone = model.Phone,
            Email = model.Email,
            Website = model.Website,
            LogoPath = logoPath
        }, CurrentUserFullName);

        TempData[success ? "ToastSuccess" : "ToastError"] = success ? "Organisation profile saved successfully." : error;
        return RedirectToAction(nameof(Index));
    }
}
