using System.Net;
using System.Net.Mail;
using AssetSphere.Services.Interfaces;

namespace AssetSphere.Services.Implementations;

public class EmailService : IEmailService
{
    private readonly IConfiguration _config;
    private readonly ILogger<EmailService> _logger;

    public EmailService(IConfiguration config, ILogger<EmailService> logger)
    {
        _config = config;
        _logger = logger;
    }

    public async Task<bool> SendEmailAsync(string toAddress, string subject, string body)
    {
        if (!bool.TryParse(_config["Smtp:Enabled"], out var enabled) || !enabled)
        {
            _logger.LogInformation("SMTP disabled - skipping email. To: {To} Subject: {Subject}", toAddress, subject);
            return true; // Not a failure - email is simply turned off in this environment.
        }

        try
        {
            using var client = new SmtpClient(_config["Smtp:Host"], int.Parse(_config["Smtp:Port"] ?? "587"))
            {
                EnableSsl = bool.TryParse(_config["Smtp:UseSsl"], out var ssl) && ssl,
                Credentials = new NetworkCredential(_config["Smtp:Username"], _config["Smtp:Password"])
            };

            var message = new MailMessage
            {
                From = new MailAddress(_config["Smtp:FromAddress"] ?? "noreply@assetsphere.local", _config["Smtp:FromName"] ?? "AssetSphere"),
                Subject = subject,
                Body = body,
                IsBodyHtml = false
            };
            message.To.Add(toAddress);

            await client.SendMailAsync(message);
            return true;
        }
        catch (Exception ex)
        {
            // Per SRS 7.12/12: email failure must never crash the triggering transaction - log and continue.
            _logger.LogError(ex, "Failed to send email to {To} with subject {Subject}", toAddress, subject);
            return false;
        }
    }
}
