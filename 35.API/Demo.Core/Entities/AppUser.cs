using Microsoft.AspNetCore.Identity;

namespace Demo.Core.Entities;

public class AppUser : IdentityUser
{
    public string? FullName { get; set; }

    public string? RefreshToken { get; set; }
    public DateTime? RefreshTokenExpiresOn { get; set; }
}