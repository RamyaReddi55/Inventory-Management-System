using AssetSphere.Models;

namespace AssetSphere.Services.Interfaces;

public interface IOrganisationService
{
    Task<Organisation?> GetAsync();
    Task<(bool Success, string? Error)> SaveAsync(Organisation organisation, string performedBy);
}
