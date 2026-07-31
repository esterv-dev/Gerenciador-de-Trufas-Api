using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using System.Security.Claims;
using Api_de_Trufas.Context;
using Api_de_Trufas.DTOs.Pedidos;
using Api_de_Trufas.Enums;
using Api_de_Trufas.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api_de_Trufas.Controllers;

[ApiController]
[Route("api/pedidos")]
[Authorize]
public class PedidosController : ControllerBase
{
    private readonly TrufaContext _context;

    public PedidosController(TrufaContext context)
    {
        _context = context;
    }

    [Authorize(Roles = "Cliente")]
    [HttpGet("carrinho")]
    public async Task<ActionResult<PedidoResponse>> ObterCarrinho()
    {
        var usuarioId = ObterUsuarioId();

        var carrinho = await _context.Pedidos
            .AsNoTracking()
            .Where(pedido =>
                pedido.ClienteId == usuarioId &&
                pedido.Status == StatusPedido.Carrinho
            )
            .Select(pedido => new PedidoResponse(
                pedido.Id,
                pedido.ClienteId,
                pedido.Cliente.Nome,
                pedido.Cliente.Email ?? string.Empty,
                pedido.DataCriacao,
                pedido.Status,
                pedido.StatusPagamento,
                pedido.ValorTotal,
                pedido.Itens
                    .OrderBy(item => item.Trufa.Sabor)
                    .Select(item => new PedidoItemResponse(
                        item.TrufaId,
                        item.Trufa.Sabor,
                        item.Quantidade,
                        item.PrecoUnitario,
                        item.Quantidade * item.PrecoUnitario
                    ))
                    .ToList()
            ))
            .FirstOrDefaultAsync();

        if (carrinho == null)
        {
            return NotFound(new
            {
                mensagem = "O carrinho está vazio."
            });
        }

        return Ok(carrinho);
    }

    [Authorize(Roles = "Cliente")]
    [HttpPost("carrinho/itens")]
    public async Task<ActionResult<PedidoResponse>> AdicionarItem(
        AdicionarItemRequest request)
    {
        var usuarioId = ObterUsuarioId();

        var trufa = await _context.Trufas
            .FirstOrDefaultAsync(item =>
                item.Id == request.TrufaId &&
                item.Ativa
            );

        if (trufa == null)
        {
            return NotFound(new
            {
                mensagem = "Trufa não encontrada ou indisponível."
            });
        }

        if (request.Quantidade > trufa.QuantidadeEstoque)
        {
            return BadRequest(new
            {
                mensagem =
                    $"Existem apenas {trufa.QuantidadeEstoque} unidades disponíveis."
            });
        }

        var carrinho = await _context.Pedidos
            .Include(pedido => pedido.Itens)
            .FirstOrDefaultAsync(pedido =>
                pedido.ClienteId == usuarioId &&
                pedido.Status == StatusPedido.Carrinho
            );

        if (carrinho == null)
        {
            carrinho = new Pedido
            {
                ClienteId = usuarioId,
                DataCriacao = DateTime.UtcNow,
                Status = StatusPedido.Carrinho,
                StatusPagamento = StatusPagamento.Pendente
            };

            _context.Pedidos.Add(carrinho);
        }

        var itemExistente = carrinho.Itens
            .FirstOrDefault(item =>
                item.TrufaId == trufa.Id
            );

        if (itemExistente == null)
        {
            carrinho.Itens.Add(new PedidoItem
            {
                TrufaId = trufa.Id,
                Quantidade = request.Quantidade,
                PrecoUnitario = trufa.Preco
            });
        }
        else
        {
            var novaQuantidade =
                itemExistente.Quantidade +
                request.Quantidade;

            if (novaQuantidade > trufa.QuantidadeEstoque)
            {
                return BadRequest(new
                {
                    mensagem =
                        $"Existem apenas {trufa.QuantidadeEstoque} unidades disponíveis."
                });
            }

            itemExistente.Quantidade = novaQuantidade;
            itemExistente.PrecoUnitario = trufa.Preco;
        }

        carrinho.ValorTotal = carrinho.Itens.Sum(
            item => item.Quantidade * item.PrecoUnitario
        );

        await _context.SaveChangesAsync();

        var response = await BuscarPedidoResponseAsync(
            carrinho.Id
        );

        return CreatedAtAction(
            nameof(ObterCarrinho),
            null,
            response
        );
    }

    [Authorize(Roles = "Cliente")]
    [HttpPut("carrinho/itens/{trufaId:int}")]
    public async Task<ActionResult> AtualizarQuantidade(
        int trufaId,
        AtualizarQuantidadeRequest request)
    {
        var usuarioId = ObterUsuarioId();

        var carrinho = await _context.Pedidos
            .Include(pedido => pedido.Itens)
            .FirstOrDefaultAsync(pedido =>
                pedido.ClienteId == usuarioId &&
                pedido.Status == StatusPedido.Carrinho
            );

        if (carrinho == null)
        {
            return NotFound(new
            {
                mensagem = "Carrinho não encontrado."
            });
        }

        var item = carrinho.Itens
            .FirstOrDefault(item =>
                item.TrufaId == trufaId
            );

        if (item == null)
        {
            return NotFound(new
            {
                mensagem = "Item não encontrado no carrinho."
            });
        }

        var trufa = await _context.Trufas
            .FirstOrDefaultAsync(item =>
                item.Id == trufaId &&
                item.Ativa
            );

        if (trufa == null)
        {
            return NotFound(new
            {
                mensagem = "Trufa não encontrada ou indisponível."
            });
        }

        if (request.Quantidade > trufa.QuantidadeEstoque)
        {
            return BadRequest(new
            {
                mensagem =
                    $"Existem apenas {trufa.QuantidadeEstoque} unidades disponíveis."
            });
        }

        item.Quantidade = request.Quantidade;
        item.PrecoUnitario = trufa.Preco;

        carrinho.ValorTotal = carrinho.Itens.Sum(
            pedidoItem =>
                pedidoItem.Quantidade *
                pedidoItem.PrecoUnitario
        );

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [Authorize(Roles = "Cliente")]
    [HttpDelete("carrinho/itens/{trufaId:int}")]
    public async Task<ActionResult> RemoverItem(int trufaId)
    {
        var usuarioId = ObterUsuarioId();

        var carrinho = await _context.Pedidos
            .Include(pedido => pedido.Itens)
            .FirstOrDefaultAsync(pedido =>
                pedido.ClienteId == usuarioId &&
                pedido.Status == StatusPedido.Carrinho
            );

        if (carrinho == null)
        {
            return NotFound(new
            {
                mensagem = "Carrinho não encontrado."
            });
        }

        var item = carrinho.Itens
            .FirstOrDefault(pedidoItem =>
                pedidoItem.TrufaId == trufaId
            );

        if (item == null)
        {
            return NotFound(new
            {
                mensagem = "Item não encontrado no carrinho."
            });
        }

        _context.PedidoItens.Remove(item);

        carrinho.ValorTotal = carrinho.Itens
            .Where(pedidoItem =>
                pedidoItem.TrufaId != trufaId
            )
            .Sum(pedidoItem =>
                pedidoItem.Quantidade *
                pedidoItem.PrecoUnitario
            );

        await _context.SaveChangesAsync();

        return NoContent();
    }

    private string ObterUsuarioId()
    {
        return User.FindFirstValue(
            ClaimTypes.NameIdentifier
        ) ?? throw new UnauthorizedAccessException(
            "Usuário não identificado."
        );
    }

    private async Task<PedidoResponse?>
        BuscarPedidoResponseAsync(int pedidoId)
    {
        return await _context.Pedidos
            .AsNoTracking()
            .Where(pedido =>
                pedido.Id == pedidoId
            )
            .Select(pedido => new PedidoResponse(
                pedido.Id,
                pedido.ClienteId,
                pedido.Cliente.Nome,
                pedido.Cliente.Email ?? string.Empty,
                pedido.DataCriacao,
                pedido.Status,
                pedido.StatusPagamento,
                pedido.ValorTotal,
                pedido.Itens
                    .OrderBy(item => item.Trufa.Sabor)
                    .Select(item => new PedidoItemResponse(
                        item.TrufaId,
                        item.Trufa.Sabor,
                        item.Quantidade,
                        item.PrecoUnitario,
                        item.Quantidade *
                            item.PrecoUnitario
                    ))
                    .ToList()
            ))
            .FirstOrDefaultAsync();
    }
}