using Dome.Core.Abstractions;
using Dome.Core.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace Dome.Services.Auth;

public class TokenService : ITokenService
{
    private readonly UserManager<AppUser> _userManager;
    private readonly IConfiguration _configuration;

    public TokenService(UserManager<AppUser> userManager, IConfiguration configuration)
    {
        _userManager = userManager;
        _configuration = configuration;
    }
    public async Task<LoginResponse> CreateTokenAsync(AppUser user)
    {
        DateTime expires = DateTime.UtcNow.AddMinutes(_configuration.GetValue<int>("JWT:DurationInMininsts"));

        string accessToken = await GenerateAccessToken(user, expires);

        string refreshToken = GenerateRefreshToken();
        DateTime refreshTokenExpiresOn = DateTime.UtcNow.AddDays(_configuration.GetValue<int>("JWT:RefreshTokenDuratinInDays"));

        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiresOn = refreshTokenExpiresOn;
        await _userManager.UpdateAsync(user);

        return new LoginResponse(accessToken, expires, refreshToken, refreshTokenExpiresOn);
    }

    public async Task<LoginResponse?> RefreshTokenAsync(string refreshToken)
    {
        AppUser? user = await _userManager.Users.FirstOrDefaultAsync(x => x.RefreshToken == refreshToken);

        if (user is null || user.RefreshTokenExpiresOn is null || user.RefreshTokenExpiresOn <= DateTime.UtcNow)
            return null;

        if(user.RefreshTokenExpiresOn > DateTime.UtcNow.AddDays(-2))
        {
            DateTime expires = DateTime.UtcNow.AddMinutes(_configuration.GetValue<int>("JWT:DurationInMininsts"));

            string accessToken = await GenerateAccessToken(user, expires);

            return new LoginResponse(accessToken, expires, refreshToken, user.RefreshTokenExpiresOn.Value);
        }

        return await CreateTokenAsync(user);
    }

    private async Task<string> GenerateAccessToken(AppUser user, DateTime expires)
    {
        var roles = await _userManager.GetRolesAsync(user);

        List<Claim> claims = new List<Claim>()
        {
            new(ClaimTypes.NameIdentifier,user.Id),
            new(ClaimTypes.Email,user.Email),
            new(ClaimTypes.GivenName,user.FullName),
        };

        claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

        SymmetricSecurityKey symmetricSecurityKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_configuration["JWT:SecritKey"]));

        SigningCredentials signingCredentials =
            new SigningCredentials(symmetricSecurityKey, SecurityAlgorithms.HmacSha256);

        JwtSecurityToken token = new(claims: claims, expires: expires, signingCredentials: signingCredentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private string GenerateRefreshToken()
    {
        byte[] randomBytes = RandomNumberGenerator.GetBytes(64);

        return Convert.ToBase64String(randomBytes);
    }
}
