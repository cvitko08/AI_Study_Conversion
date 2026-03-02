namespace BRS_API.Services;

public class EmailService : IEmailService
{
    private readonly ILogger<EmailService> _logger;

    public EmailService(ILogger<EmailService> logger)
    {
        _logger = logger;
    }

    public Task SendPasswordResetEmailAsync(string toEmail, string userName, string resetToken)
    {
        // TODO: Replace with actual SMTP/SendGrid/etc. implementation
        _logger.LogInformation(
            "Password reset requested for {UserName} ({Email}). Token: {Token}",
            userName, toEmail, resetToken);

        return Task.CompletedTask;
    }
}
