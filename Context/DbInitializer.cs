using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using Api_de_Trufas.Models;
using Microsoft.AspNetCore.Identity;

namespace Api_de_Trufas.Context;

public static class DbInitializer
{
    public static async Task InicializarAsync(
        RoleManager<IdentityRole> roleManager,
        UserManager<Usuario> userManager,
        IConfiguration configuration)
    {
        var perfis = new[]
        {
            "Administrador",
            "Cliente"
        };

        foreach (var perfil in perfis)
        {
            if (!await roleManager.RoleExistsAsync(perfil))
            {
                var resultadoPerfil =
                    await roleManager.CreateAsync(
                        new IdentityRole(perfil)
                    );

                if (!resultadoPerfil.Succeeded)
                {
                    var erros = string.Join(
                        " | ",
                        resultadoPerfil.Errors
                            .Select(erro => erro.Description)
                    );

                    throw new InvalidOperationException(
                        $"Erro ao criar o perfil {perfil}: {erros}"
                    );
                }
            }
        }

        var emailAdministrador =
            configuration["Admin:Email"]
            ?? throw new InvalidOperationException(
                "O e-mail do administrador não foi configurado."
            );

        var senhaAdministrador =
            configuration["Admin:Senha"]
            ?? throw new InvalidOperationException(
                "A senha do administrador não foi configurada."
            );

        var administrador =
            await userManager.FindByEmailAsync(
                emailAdministrador
            );

        if (administrador == null)
        {
            administrador = new Usuario
            {
                Nome = "Administrador",
                UserName = emailAdministrador,
                Email = emailAdministrador,
                EmailConfirmed = true
            };

            var resultadoUsuario =
                await userManager.CreateAsync(
                    administrador,
                    senhaAdministrador
                );

            if (!resultadoUsuario.Succeeded)
            {
                var erros = string.Join(
                    " | ",
                    resultadoUsuario.Errors
                        .Select(erro => erro.Description)
                );

                throw new InvalidOperationException(
                    $"Erro ao criar o administrador: {erros}"
                );
            }
        }

        if (!await userManager.IsInRoleAsync(
            administrador,
            "Administrador"))
        {
            var resultadoPerfil =
                await userManager.AddToRoleAsync(
                    administrador,
                    "Administrador"
                );

            if (!resultadoPerfil.Succeeded)
            {
                var erros = string.Join(
                    " | ",
                    resultadoPerfil.Errors
                        .Select(erro => erro.Description)
                );

                throw new InvalidOperationException(
                    $"Erro ao atribuir o perfil de administrador: {erros}"
                );
            }
        }
    }
}