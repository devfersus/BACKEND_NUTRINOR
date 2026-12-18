using Microsoft.IdentityModel.Tokens;
using NutriNor.Api.Login_.Web.Aplicacion.Ports;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace NutriNor.Api.Servicios;

public class JwtTokenGeneratorNutriNor(IConfiguration configuration) : IJwtTokenGenerator
{
    public const string ClaimNombreUsuario = "nombre_usuario";
    public const string ClaimPerfil        = "perfil";

    public string GenerarToken(int idUsuario, string nombre, string nombreUsuario, string perfil)
    {
        var jwtCfg = configuration.GetSection("Jwt");
        var key    = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtCfg["SecretKey"]!));
        var creds  = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub,  idUsuario.ToString()),
            new(JwtRegisteredClaimNames.Name, nombre),
            new(ClaimNombreUsuario,            nombreUsuario),
            new(ClaimPerfil,                   perfil),
            new(JwtRegisteredClaimNames.Jti,  Guid.NewGuid().ToString()),
            new(JwtRegisteredClaimNames.Iat,
                DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(),
                ClaimValueTypes.Integer64)
        };

        var expiration = int.Parse(jwtCfg["ExpirationMinutes"] ?? "60");

        var token = new JwtSecurityToken(
            issuer:             jwtCfg["Issuer"],
            audience:           jwtCfg["Audience"],
            claims:             claims,
            expires:            DateTime.UtcNow.AddMinutes(expiration),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
