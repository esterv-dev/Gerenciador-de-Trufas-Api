using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using Microsoft.AspNetCore.Identity;

namespace Api_de_Trufas.Models;

public class Usuario : IdentityUser
{
    public string Nome { get; set; } = string.Empty;

    public ICollection<Pedido> Pedidos { get; set; }
        = new List<Pedido>();
}