using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using System.ComponentModel.DataAnnotations;

namespace Api_de_Trufas.DTOs.Pedidos;

public class AdicionarItemRequest
{
    [Range(
        1,
        int.MaxValue,
        ErrorMessage = "Informe uma trufa válida."
    )]
    public int TrufaId { get; set; }

    [Range(
        1,
        1000,
        ErrorMessage = "A quantidade deve estar entre 1 e 1000."
    )]
    public int Quantidade { get; set; }
}