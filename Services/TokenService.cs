using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Api_de_Trufas.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;

namespace Api_de_Trufas.Services;

public record TokenResultado(
    string Token,
    DateTime ExpiraEm,
    IReadOnlyCollection<string> Perfis
);

public class TokenService
{
    private readonly IConfiguration _configuration;
    private readonly UserManager<Usuario> _userManager;

    public TokenService(
        IConfiguration configuration,
        UserManager<Usuario> userManager)
    {
        _configuration = configuration;
        _userManager = userManager;
    }

    public async Task<TokenResultado> GerarTokenAsync(
        Usuario usuario)
    {
        var chaveJwt = _configuration["Jwt:Key"]
            ?? throw new InvalidOperationException(
                "A chave JWT não foi configurada."
            );

        var emissor = _configuration["Jwt:Issuer"]
            ?? "ApiDeTrufas";

        var publico = _configuration["Jwt:Audience"]
            ?? "ApiDeTrufasFrontend";

        var expiracaoTexto =
            _configuration["Jwt:ExpiracaoHoras"];

        var expiracaoHoras = double.TryParse(
            expiracaoTexto,
            out var horas)
                ? horas
                : 8;

        var perfis =
            await _userManager.GetRolesAsync(usuario);

        var claims = new List<Claim>
        {
            new(
                JwtRegisteredClaimNames.Sub,
                usuario.Id
            ),

            new(
                ClaimTypes.NameIdentifier,
                usuario.Id
            ),

            new(
                ClaimTypes.Name,
                usuario.Nome
            ),

            new(
                ClaimTypes.Email,
                usuario.Email ?? string.Empty
            ),

            new(
                JwtRegisteredClaimNames.Jti,
                Guid.NewGuid().ToString()
            )
        };

        foreach (var perfil in perfis)
        {
            claims.Add(
                new Claim(
                    ClaimTypes.Role,
                    perfil
                )
            );
        }

        var chave = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(chaveJwt)
        );

        var credenciais = new SigningCredentials(
            chave,
            SecurityAlgorithms.HmacSha256
        );

        var expiraEm = DateTime.UtcNow.AddHours(
            expiracaoHoras
        );

        var token = new JwtSecurityToken(
            issuer: emissor,
            audience: publico,
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: expiraEm,
            signingCredentials: credenciais
        );

        var tokenTexto =
            new JwtSecurityTokenHandler()
                .WriteToken(token);

        return new TokenResultado(
            tokenTexto,
            expiraEm,
            perfis.ToArray()
        );
    }
}