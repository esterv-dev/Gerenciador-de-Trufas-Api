using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Api_de_Trufas.Models;

public class PedidoItem
{
    public int PedidoId { get; set; }

    public Pedido Pedido { get; set; } = null!;

    public int TrufaId { get; set; }

    public Trufa Trufa { get; set; } = null!;

    public int Quantidade { get; set; }

    public decimal PrecoUnitario { get; set; }
}