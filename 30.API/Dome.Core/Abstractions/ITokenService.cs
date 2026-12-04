using Dome.Core.Entities;

namespace Dome.Core.Abstractions;

public interface ITokenService
{
    Task<LoginResponse> CreateTokenAsync(AppUser user);
    Task<LoginResponse?> RefreshTokenAsync(string refreshToken);
}

public class LoginResponse
{
    public string Token { get; set; }
    public DateTime ExpiresOn { get; set; }
    public string RefreshToken { get; set; }
    public DateTime RefreshTokenExpiresOn { get; set; }

    public LoginResponse(string token, DateTime expiresOn, string refreshToken, DateTime refreshTokenExpiresOn)
    {
        Token = token;
        ExpiresOn = expiresOn;
        RefreshToken = refreshToken;
        RefreshTokenExpiresOn = refreshTokenExpiresOn;
    }
}
