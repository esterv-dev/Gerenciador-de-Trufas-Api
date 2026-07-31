using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Api_de_Trufas.Enums;

namespace Api_de_Trufas.DTOs.Pedidos;

public record PedidoResponse(
    int Id,
    string ClienteId,
    string NomeCliente,
    string EmailCliente,
    DateTime DataCriacao,
    DateTime? DataFinalizacao,
    DateTime? DataPagamento,
    bool CriadoPeloAdmin,
    string? Observacao,
    StatusPedido Status,
    StatusPagamento StatusPagamento,
    decimal ValorTotal,
    List<PedidoItemResponse> Itens
);
