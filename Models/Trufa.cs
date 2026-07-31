using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Api_de_Trufas.Models;

public class Trufa
{
    public int Id { get; set; }

    public string Sabor { get; set; } = string.Empty;

    public string? Descricao { get; set; }

    public decimal Preco { get; set; }

    public int QuantidadeEstoque { get; set; }

    public bool Ativa { get; set; } = true;

    public string? ImagemUrl { get; set; }

    public ICollection<PedidoItem> PedidoItens { get; set; }
        = new List<PedidoItem>();
}