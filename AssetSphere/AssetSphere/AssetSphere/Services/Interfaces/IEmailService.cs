namespace AssetSphere.Services.Interfaces;

public interface IEmailService
{
    /// <summary>
    /// Sends an email via SMTP. Returns false (and logs) on failure rather than throwing,
    /// so a notification failure never rolls back the asset transaction that triggered it.
    /// </summary>
    Task<bool> SendEmailAsync(string toAddress, string subject, string body);
}
