using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using System.ComponentModel.DataAnnotations;
using Api_de_Trufas.Enums;

namespace Api_de_Trufas.DTOs.Pedidos;

public class AtualizarPagamentoRequest
{
    [EnumDataType(
        typeof(StatusPagamento),
        ErrorMessage = "Informe um status de pagamento válido."
    )]
    public StatusPagamento StatusPagamento { get; set; }
}