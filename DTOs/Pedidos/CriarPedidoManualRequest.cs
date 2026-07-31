using System.ComponentModel.DataAnnotations;

namespace Api_de_Trufas.DTOs.Pedidos;

public class CriarPedidoManualRequest
{
    [Required(ErrorMessage = "Informe o cliente.")]
    public string ClienteId { get; set; } = string.Empty;

    public DateTime? DataFinalizacao { get; set; }

    [StringLength(
        500,
        ErrorMessage = "A observação deve possuir no máximo 500 caracteres."
    )]
    public string? Observacao { get; set; }

    [MinLength(
        1,
        ErrorMessage = "Informe pelo menos uma trufa."
    )]
    public List<CriarPedidoManualItemRequest> Itens { get; set; }
        = new();
}

public class CriarPedidoManualItemRequest
{
    [Range(
        1,
        int.MaxValue,
        ErrorMessage = "Informe uma trufa válida."
    )]
    public int TrufaId { get; set; }

    [Range(
        1,
        1000,
        ErrorMessage = "A quantidade deve estar entre 1 e 1000."
    )]
    public int Quantidade { get; set; }
}
