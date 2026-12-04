using Dome.Core.Abstractions;
using MailKit;
using MailKit.Net.Smtp;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;

namespace Dome.Services.Mails;

public class EmailService : IEmailService
{
    private readonly EmailSettings _emailSettings;
    private readonly ILogger<EmailService> _logger;

    public EmailService(IOptions<EmailSettings> options, ILogger<EmailService> logger)
    {
        _emailSettings = options.Value;
        _logger = logger;
    }

    public async Task SendAsync(IReadOnlyList<string> to, string subject, string body)
    {
        MimeMessage message = new();

        message.From.Add(new MailboxAddress(_emailSettings.FromName, _emailSettings.Email));

        foreach (string email in to)
        {
            if(MailboxAddress.TryParse(email, out MailboxAddress? address))
            {
                message.To.Add(address);
            }
        }

        message.Subject = subject;

        string htmlBody = EmailTemplates.Default.Replace("{{BODY}}", body);

        BodyBuilder bodyBuilder = new()
        {
            HtmlBody = htmlBody
        };

        message.Body = bodyBuilder.ToMessageBody();

        using SmtpClient smtpClient = new SmtpClient();

        // develepomnet
        smtpClient.CheckCertificateRevocation = false;

        try
        {
            await smtpClient.ConnectAsync(_emailSettings.Host, _emailSettings.Prot, MailKit.Security.SecureSocketOptions.StartTls);
            await smtpClient.AuthenticateAsync(_emailSettings.Email, _emailSettings.Password);
            await smtpClient.SendAsync(message);
            await smtpClient.DisconnectAsync(quit: true);

            _logger.LogInformation("emails send");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
        }

    }
}
