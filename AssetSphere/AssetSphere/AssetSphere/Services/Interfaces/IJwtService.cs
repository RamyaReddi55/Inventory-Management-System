using AssetSphere.Models;

namespace AssetSphere.Services.Interfaces;

public interface IJwtService
{
    /// <summary>Builds a signed JWT for the given user, embedding role and permission claims.</summary>
    string GenerateToken(User user, IEnumerable<string> permissions);
    DateTime GetExpiry();
}
