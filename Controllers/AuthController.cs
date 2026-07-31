using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using Api_de_Trufas.DTOs.Auth;
using Api_de_Trufas.Models;
using Api_de_Trufas.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api_de_Trufas.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly UserManager<Usuario> _userManager;
    private readonly TokenService _tokenService;

    public AuthController(
        UserManager<Usuario> userManager,
        TokenService tokenService)
    {
        _userManager = userManager;
        _tokenService = tokenService;
    }

    [AllowAnonymous]
    [HttpPost("cadastrar")]
    public async Task<ActionResult> Cadastrar(
        CadastroRequest request)
    {
        var email = request.Email
            .Trim()
            .ToLowerInvariant();

        var usuarioExistente =
            await _userManager.FindByEmailAsync(email);

        if (usuarioExistente != null)
        {
            return BadRequest(new
            {
                mensagem =
                    "Já existe um usuário com esse e-mail."
            });
        }

        var usuario = new Usuario
        {
            Nome = request.Nome.Trim(),
            Email = email,
            UserName = email,
            EmailConfirmed = true
        };

        var resultado =
            await _userManager.CreateAsync(
                usuario,
                request.Senha
            );

        if (!resultado.Succeeded)
        {
            return BadRequest(new
            {
                mensagem =
                    "Não foi possível cadastrar o usuário.",

                erros = resultado.Errors.Select(
                    erro => erro.Description
                )
            });
        }

        var resultadoPerfil =
            await _userManager.AddToRoleAsync(
                usuario,
                "Cliente"
            );

        if (!resultadoPerfil.Succeeded)
        {
            await _userManager.DeleteAsync(usuario);

            return BadRequest(new
            {
                mensagem =
                    "Não foi possível atribuir o perfil de cliente.",

                erros = resultadoPerfil.Errors.Select(
                    erro => erro.Description
                )
            });
        }

        return StatusCode(
            StatusCodes.Status201Created,
            new
            {
                usuario.Id,
                usuario.Nome,
                usuario.Email,
                perfil = "Cliente"
            }
        );
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login(
        LoginRequest request)
    {
        var email = request.Email
            .Trim()
            .ToLowerInvariant();

        var usuario =
            await _userManager.FindByEmailAsync(email);

        if (usuario == null)
        {
            return Unauthorized(new
            {
                mensagem = "E-mail ou senha inválidos."
            });
        }

        var senhaCorreta =
            await _userManager.CheckPasswordAsync(
                usuario,
                request.Senha
            );

        if (!senhaCorreta)
        {
            return Unauthorized(new
            {
                mensagem = "E-mail ou senha inválidos."
            });
        }

        var resultadoToken =
            await _tokenService.GerarTokenAsync(usuario);

        var response = new LoginResponse(
            usuario.Id,
            usuario.Nome,
            usuario.Email ?? string.Empty,
            resultadoToken.Perfis,
            resultadoToken.Token,
            resultadoToken.ExpiraEm
        );

               return Ok(response);
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<UsuarioResponse>>
        ObterUsuarioAtual()
    {
        var usuario =
            await _userManager.GetUserAsync(User);

        if (usuario == null)
        {
            return Unauthorized(new
            {
                mensagem =
                    "Usuário não encontrado ou token inválido."
            });
        }

        var perfis =
            await _userManager.GetRolesAsync(usuario);

        var response = new UsuarioResponse(
            usuario.Id,
            usuario.Nome,
            usuario.Email ?? string.Empty,
            perfis.ToList()
        );

        return Ok(response);
    }

    [Authorize(Roles = "Administrador")]
    [HttpGet("usuarios")]
    public async Task<ActionResult<IEnumerable<UsuarioResponse>>>
        ListarUsuarios([FromQuery] string? termo)
    {
        var consulta = _userManager.Users
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(termo))
        {
            var busca = termo.Trim();

            consulta = consulta.Where(usuario =>
                usuario.Nome.Contains(busca) ||
                (usuario.Email != null &&
                 usuario.Email.Contains(busca))
            );
        }

        var usuarios = await consulta
            .OrderBy(usuario => usuario.Nome)
            .ToListAsync();

        var response = new List<UsuarioResponse>();

        foreach (var usuario in usuarios)
        {
            var perfis =
                await _userManager.GetRolesAsync(usuario);

            response.Add(new UsuarioResponse(
                usuario.Id,
                usuario.Nome,
                usuario.Email ?? string.Empty,
                perfis.ToList()
            ));
        }

        return Ok(response);
    }

    [Authorize(Roles = "Administrador")]
    [HttpGet("clientes")]
    public async Task<ActionResult<IEnumerable<UsuarioResponse>>>
        ListarClientes([FromQuery] string? termo)
    {
        var clientes =
            await _userManager.GetUsersInRoleAsync("Cliente");

        if (!string.IsNullOrWhiteSpace(termo))
        {
            var busca = termo.Trim();

            clientes = clientes
                .Where(usuario =>
                    usuario.Nome.Contains(busca) ||
                    (usuario.Email != null &&
                     usuario.Email.Contains(busca))
                )
                .ToList();
        }

        var response = clientes
            .OrderBy(usuario => usuario.Nome)
            .Select(usuario => new UsuarioResponse(
                usuario.Id,
                usuario.Nome,
                usuario.Email ?? string.Empty,
                new[] { "Cliente" }
            ))
            .ToList();

        return Ok(response);
    }
}
