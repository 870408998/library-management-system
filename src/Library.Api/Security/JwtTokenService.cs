using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Library.Api.Domain;
using Microsoft.IdentityModel.Tokens;

namespace Library.Api.Security;

public sealed class JwtTokenService(IConfiguration configuration)
{
    public const string DevelopmentKey = "library-management-development-key-at-least-32-chars";

    public string CreateToken(User user)
    {
        var key = configuration["Jwt:Key"] ?? DevelopmentKey;
        var issuer = configuration["Jwt:Issuer"] ?? "Library.Api";
        var audience = configuration["Jwt:Audience"] ?? "Library.Client";
        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
            SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.UserName),
            new Claim(ClaimTypes.Role, user.Role),
            new Claim("displayName", user.DisplayName)
        };

        var token = new JwtSecurityToken(
            issuer,
            audience,
            claims,
            expires: DateTime.UtcNow.AddHours(8),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
