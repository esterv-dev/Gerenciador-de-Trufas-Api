using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Api_de_Trufas.Enums
{

    public enum StatusPedido
    {
        Carrinho = 1,
        Pendente = 2,
        EmPreparacao = 3,
        Pronto = 4,
        Finalizado = 5,
        Cancelado = 6
    }
}
