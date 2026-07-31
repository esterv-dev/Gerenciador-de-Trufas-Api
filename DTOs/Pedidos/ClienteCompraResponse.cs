namespace Api_de_Trufas.DTOs.Pedidos;

public record ClienteCompraResponse(
    string ClienteId,
    string NomeCliente,
    string EmailCliente,
    int QuantidadeTrufas,
    decimal ValorTotal
);
