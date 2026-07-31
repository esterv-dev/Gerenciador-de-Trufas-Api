using System.ComponentModel.DataAnnotations;

namespace Api_de_Trufas.DTOs.Trufas;

public class AtualizarEstoqueRequest
{
    [Range(
        0,
        100000,
        ErrorMessage = "A quantidade nao pode ser negativa."
    )]
    public int QuantidadeEstoque { get; set; }
}
