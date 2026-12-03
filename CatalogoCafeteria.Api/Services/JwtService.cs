using CatalogoCafeteria.Api.Models;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace CatalogoCafeteria.Api.Services;

public class JwtService
{
    private readonly IConfiguration _configuration;

    public JwtService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public (string Token, DateTime Expira) GenerarToken(
        ApplicationUser usuario,
        IList<string> roles)
    {
        var jwtKey = _configuration["Jwt:Key"]
            ?? throw new InvalidOperationException("JWT Key no configurada.");

        var jwtIssuer = _configuration["Jwt:Issuer"]
            ?? throw new InvalidOperationException("JWT Issuer no configurado.");

        var jwtAudience = _configuration["Jwt:Audience"]
            ?? throw new InvalidOperationException("JWT Audience no configurado.");

        if (!int.TryParse(
                _configuration["Jwt:ExpirationMinutes"],
                out var expirationMinutes))
        {
            expirationMinutes = 60;
        }

        var claims = new List<Claim>
        {
            new Claim(
                JwtRegisteredClaimNames.Sub,
                usuario.Id),

            new Claim(
                ClaimTypes.NameIdentifier,
                usuario.Id),

            new Claim(
                ClaimTypes.Email,
                usuario.Email ?? string.Empty),

            new Claim(
                JwtRegisteredClaimNames.Email,
                usuario.Email ?? string.Empty)
        };

        if (!string.IsNullOrWhiteSpace(usuario.NombreCompleto))
        {
            var nombreCompleto = usuario.NombreCompleto.Trim();

            claims.Add(
                new Claim(
                    "NombreCompleto",
                    nombreCompleto));

            claims.Add(
                new Claim(
                    JwtRegisteredClaimNames.Name,
                    nombreCompleto));
        }

        foreach (var role in roles)
        {
            claims.Add(
                new Claim(
                    ClaimTypes.Role,
                    role));
        }

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(jwtKey));

        var credentials = new SigningCredentials(
            key,
            SecurityAlgorithms.HmacSha256);

        var expiration =
            DateTime.UtcNow.AddMinutes(expirationMinutes);

        var token = new JwtSecurityToken(
            issuer: jwtIssuer,
            audience: jwtAudience,
            claims: claims,
            expires: expiration,
            signingCredentials: credentials);

        var tokenString =
            new JwtSecurityTokenHandler().WriteToken(token);

        return (tokenString, expiration);
    }
}
