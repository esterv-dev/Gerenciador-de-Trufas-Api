using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Api_de_Trufas.DTOs.Pedidos;

public record ClienteDividaResponse(
    string ClienteId,
    string NomeCliente,
    string EmailCliente,
    decimal TotalPendente,
    int QuantidadePedidosPendentes
);