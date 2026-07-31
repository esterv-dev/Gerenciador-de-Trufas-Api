using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Api_de_Trufas.DTOs.Auth;

public record UsuarioResponse(
    string Id,
    string Nome,
    string Email,
    IReadOnlyCollection<string> Perfis
);