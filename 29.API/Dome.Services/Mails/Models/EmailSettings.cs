namespace Dome.Services.Mails;

public class EmailSettings
{
    public const string SectionName = nameof(EmailSettings);

    public string Host { get; set; } = string.Empty;
    public int Prot { get; set; } = 587;

    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;

    public string FromName { get; set; } = "Demo.Api";
}
