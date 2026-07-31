
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using System.ComponentModel.DataAnnotations;
using Api_de_Trufas.Enums;

namespace Api_de_Trufas.DTOs.Pedidos;

public class AtualizarStatusRequest
{
    [EnumDataType(
        typeof(StatusPedido),
        ErrorMessage = "Informe um status de pedido válido."
    )]
    public StatusPedido Status { get; set; }
}