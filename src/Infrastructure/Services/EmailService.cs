using Application.Interfaces;

namespace Infrastructure.Services;

/// <summary>
/// Email service implementation
/// This is a placeholder - implement actual email sending logic
/// </summary>
public class EmailService : IEmailService
{
    private readonly ILogger<EmailService> _logger;

    public EmailService(ILogger<EmailService> logger)
    {
        _logger = logger;
    }

    public Task SendEmailAsync(string to, string subject, string body, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Sending email to {To} with subject {Subject}", to, subject);
        // TODO: Implement actual email sending (e.g., using SendGrid, SMTP, etc.)
        return Task.CompletedTask;
    }
}

