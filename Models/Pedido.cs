using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using Api_de_Trufas.Enums;

namespace Api_de_Trufas.Models;

public class Pedido
{
    public int Id { get; set; }

    public string ClienteId { get; set; } = string.Empty;

    public Usuario Cliente { get; set; } = null!;

    public DateTime DataCriacao { get; set; }
        = DateTime.UtcNow;

    public DateTime? DataFinalizacao { get; set; }

    public DateTime? DataPagamento { get; set; }

    public bool CriadoPeloAdmin { get; set; }

    public bool EstoqueReservado { get; set; }

    public string? Observacao { get; set; }

    public StatusPedido Status { get; set; }
        = StatusPedido.Carrinho;

    public StatusPagamento StatusPagamento { get; set; }
        = StatusPagamento.Pendente;

    public decimal ValorTotal { get; set; }

    public ICollection<PedidoItem> Itens { get; set; }
        = new List<PedidoItem>();
}
