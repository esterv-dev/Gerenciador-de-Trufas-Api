using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace Api_de_Trufas.DTOs.Trufas;

public class TrufaRequest
{
    [Required(ErrorMessage = "O sabor é obrigatório.")]
    [StringLength(
        100,
        MinimumLength = 2,
        ErrorMessage = "O sabor deve possuir entre 2 e 100 caracteres."
    )]
    public string Sabor { get; set; } = string.Empty;

    [StringLength(
        300,
        ErrorMessage = "A descrição deve possuir no máximo 300 caracteres."
    )]
    public string? Descricao { get; set; }

    [Range(
        0.01,
        1000,
        ErrorMessage = "O preço deve ser maior que zero."
    )]
    public decimal Preco { get; set; }

    [Range(
        0,
        100000,
        ErrorMessage = "A quantidade não pode ser negativa."
    )]
    public int QuantidadeEstoque { get; set; }

    public bool Ativa { get; set; } = true;

    [Url(ErrorMessage = "Informe uma URL de imagem válida.")]
    public string? ImagemUrl { get; set; }
}