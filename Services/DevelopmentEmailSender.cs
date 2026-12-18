using Microsoft.AspNetCore.Identity.UI.Services;

namespace PrimeVideo.Services;

public class DevelopmentEmailSender : IEmailSender
{
    private readonly ILogger<DevelopmentEmailSender> _logger;

    public DevelopmentEmailSender(ILogger<DevelopmentEmailSender> logger)
    {
        _logger = logger;
    }

    public Task SendEmailAsync(string email, string subject, string htmlMessage)
    {
        _logger.LogWarning("Email delivery is not configured. A message to {Email} with subject {Subject} was not sent.", email, subject);
        return Task.CompletedTask;
    }
}
