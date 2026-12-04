using Demo.Core.Abstractions;
using Demo.Core.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace Demo.Services.Auth;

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
        DateTime expires = DateTime.UtcNow.AddMinutes(_configuration.GetValue<int>("Jwt:DurationInMinuties"));
        string accessToken = await GenereateAccessTokenAsync(user, expires);

        // create refreshtoken
        string refreshToken = GenereateRefreshToken();

        DateTime refreshExpires = DateTime.UtcNow.AddDays(_configuration.GetValue<int>("Jwt:RefreshTokenDurationInDays"));

        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiresOn = refreshExpires;

        await _userManager.UpdateAsync(user);

        return new(accessToken, expires, refreshToken, refreshExpires);
    }

    public async Task<LoginResponse?> RefreshTokenAsync(string refreshToken)
    {
        var user = await _userManager.Users.FirstOrDefaultAsync(u => u.RefreshToken == refreshToken);

        if (user == null || user.RefreshTokenExpiresOn is null || user.RefreshTokenExpiresOn <= DateTime.UtcNow) return null;

        // reusing old refresh token
        if(user.RefreshTokenExpiresOn > DateTime.UtcNow.AddDays(-2))
        {
            DateTime expires = DateTime.UtcNow.AddMinutes(_configuration.GetValue<int>("Jwt:DurationInMinuties"));
            string accessToken = await GenereateAccessTokenAsync(user, expires);

            return new(accessToken, expires, refreshToken, user.RefreshTokenExpiresOn.Value);
        }

        return await CreateTokenAsync(user);
    }

    private async Task<string> GenereateAccessTokenAsync(AppUser user, DateTime expires)
    {
        var roles = await _userManager.GetRolesAsync(user);

        // get the claims
        List<Claim> claims =
        [
            new(ClaimTypes.NameIdentifier,user.Id),
            new(ClaimTypes.Email,user.Email),
            new(ClaimTypes.GivenName,user.FullName)
        ];

        claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

        SymmetricSecurityKey securityKey = new(Encoding.UTF8.GetBytes(_configuration["Jwt:SecretKey"]));

        SigningCredentials signingCredentials = new(securityKey, SecurityAlgorithms.HmacSha256);

        JwtSecurityToken token = new(claims: claims, expires: expires, signingCredentials: signingCredentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private string GenereateRefreshToken()
    {
        byte[] randomBytes = RandomNumberGenerator.GetBytes(64);

        return Convert.ToBase64String(randomBytes);
    }
}