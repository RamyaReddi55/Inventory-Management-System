using AssetSphere.Data;
using AssetSphere.Models;
using AssetSphere.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AssetSphere.Services.Implementations;

public class OrganisationService : IOrganisationService
{
    private readonly ApplicationDbContext _db;
    private readonly IAuditService _auditService;

    public OrganisationService(ApplicationDbContext db, IAuditService auditService)
    {
        _db = db;
        _auditService = auditService;
    }

    public async Task<Organisation?> GetAsync() => await _db.Organisations.FirstOrDefaultAsync();

    public async Task<(bool Success, string? Error)> SaveAsync(Organisation organisation, string performedBy)
    {
        var existing = await _db.Organisations.FirstOrDefaultAsync();

        if (existing is null)
        {
            organisation.UpdatedBy = performedBy;
            organisation.UpdatedDate = DateTime.UtcNow;
            _db.Organisations.Add(organisation);
            await _auditService.LogAsync("Organisation Created", "Organisation", 0, performedBy);
        }
        else
        {
            existing.OrganisationName = organisation.OrganisationName;
            existing.OrganisationCode = organisation.OrganisationCode;
            existing.Address = organisation.Address;
            existing.City = organisation.City;
            existing.State = organisation.State;
            existing.Country = organisation.Country;
            existing.PostalCode = organisation.PostalCode;
            existing.Phone = organisation.Phone;
            existing.Email = organisation.Email;
            existing.Website = organisation.Website;
            if (!string.IsNullOrWhiteSpace(organisation.LogoPath))
                existing.LogoPath = organisation.LogoPath;
            existing.UpdatedBy = performedBy;
            existing.UpdatedDate = DateTime.UtcNow;
            await _auditService.LogAsync("Organisation Updated", "Organisation", existing.Id, performedBy);
        }

        await _db.SaveChangesAsync();
        return (true, null);
    }
}
