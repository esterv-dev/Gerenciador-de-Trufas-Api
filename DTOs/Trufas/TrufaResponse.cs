using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Api_de_Trufas.DTOs.Trufas;

public record TrufaResponse(
    int Id,
    string Sabor,
    string? Descricao,
    decimal Preco,
    int QuantidadeEstoque,
    bool Ativa,
    bool Disponivel,
    string? ImagemUrl
);