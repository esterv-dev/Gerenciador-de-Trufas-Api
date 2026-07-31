using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Api_de_Trufas.DTOs.Pedidos;

public record PedidoItemResponse(
    int TrufaId,
    string Sabor,
    int Quantidade,
    decimal PrecoUnitario,
    decimal Subtotal
);