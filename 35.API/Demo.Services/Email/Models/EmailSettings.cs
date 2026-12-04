namespace Demo.Services.Models;

public class EmailSettings
{
    public const string SectionName = nameof(EmailSettings);

    public string Host { get; set; } = string.Empty;
    public int Port { get; set; } = 587;

    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;


    public string FromName { get; set; } = string.Empty;
    public int TimeoutSeconds { get; set; } = 30;
}
