namespace Api_de_Trufas.DTOs.Pedidos;

public record DashboardAdminResponse(
    int PedidosPendentes,
    int PedidosEmPreparacao,
    int PedidosProntos,
    int PedidosFinalizados,
    int PedidosCancelados,
    int ClientesComDivida,
    int TrufasBaixoEstoque,
    decimal ValorAReceber,
    List<ClienteCompraResponse> ClientesMaisCompraram
);
