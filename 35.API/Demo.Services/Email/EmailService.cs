using Demo.Core.Abstractions;
using Demo.Services.Models;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;

namespace Demo.Services.Email;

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

        foreach(string email in to)
        {
            if(MailboxAddress.TryParse(email, out MailboxAddress? address))
            {
                message.To.Add(address);
            }
        }

        message.Subject = subject;

        BodyBuilder builder = new BodyBuilder() { HtmlBody = body};

        message.Body = builder.ToMessageBody();

        using var smtp = new SmtpClient();
        smtp.CheckCertificateRevocation = false; // TODO: remove this 
        smtp.Timeout = _emailSettings.TimeoutSeconds * 1000;

        SecureSocketOptions secureSocketOptions = _emailSettings.Port == 465
            ? SecureSocketOptions.SslOnConnect
            : SecureSocketOptions.StartTls;

        try
        {
        
            await smtp.ConnectAsync(_emailSettings.Host, _emailSettings.Port, secureSocketOptions);
            await smtp.AuthenticateAsync(_emailSettings.Email, _emailSettings.Password);
            await smtp.SendAsync(message);
            await smtp.DisconnectAsync(quit: true);

            _logger.LogInformation("Email sent");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);
        }

    }
}
