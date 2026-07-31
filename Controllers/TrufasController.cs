using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using Api_de_Trufas.Context;
using Api_de_Trufas.DTOs.Trufas;
using Api_de_Trufas.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api_de_Trufas.Controllers;

[ApiController]
[Route("api/trufas")]
public class TrufasController : ControllerBase
{
    private readonly TrufaContext _context;

    public TrufasController(TrufaContext context)
    {
        _context = context;
    }

    [AllowAnonymous]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TrufaResponse>>> Listar(
        [FromQuery] string? sabor,
        [FromQuery] bool? disponivel,
        [FromQuery] decimal? precoMaximo)
    {
        var consulta = _context.Trufas
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(sabor))
        {
            consulta = consulta.Where(
                trufa => trufa.Sabor.Contains(sabor)
            );
        }

        if (disponivel.HasValue)
        {
            if (disponivel.Value)
            {
                consulta = consulta.Where(
                    trufa =>
                        trufa.Ativa &&
                        trufa.QuantidadeEstoque > 0
                );
            }
            else
            {
                consulta = consulta.Where(
                    trufa =>
                        !trufa.Ativa ||
                        trufa.QuantidadeEstoque == 0
                );
            }
        }

        if (precoMaximo.HasValue)
        {
            if (precoMaximo.Value <= 0)
            {
                return BadRequest(new
                {
                    mensagem =
                        "O preço máximo deve ser maior que zero."
                });
            }

            consulta = consulta.Where(
                trufa => trufa.Preco <= precoMaximo.Value
            );
        }

        var trufas = await consulta
            .OrderBy(trufa => trufa.Sabor)
            .Select(trufa => new TrufaResponse(
                trufa.Id,
                trufa.Sabor,
                trufa.Descricao,
                trufa.Preco,
                trufa.QuantidadeEstoque,
                trufa.Ativa,
                trufa.Ativa &&
                    trufa.QuantidadeEstoque > 0,
                trufa.ImagemUrl
            ))
            .ToListAsync();

        return Ok(trufas);
    }

    [AllowAnonymous]
    [HttpGet("{id:int}")]
    public async Task<ActionResult<TrufaResponse>>
        BuscarPorId(int id)
    {
        var trufa = await _context.Trufas
            .AsNoTracking()
            .Where(item => item.Id == id)
            .Select(item => new TrufaResponse(
                item.Id,
                item.Sabor,
                item.Descricao,
                item.Preco,
                item.QuantidadeEstoque,
                item.Ativa,
                item.Ativa &&
                    item.QuantidadeEstoque > 0,
                item.ImagemUrl
            ))
            .FirstOrDefaultAsync();

        if (trufa == null)
        {
            return NotFound(new
            {
                mensagem = "Trufa não encontrada."
            });
        }

        return Ok(trufa);
    }

    [Authorize(Roles = "Administrador")]
    [HttpPost]
    public async Task<ActionResult<TrufaResponse>> Criar(
        TrufaRequest request)
    {
        var sabor = request.Sabor.Trim();

        var saborExistente =
            await _context.Trufas.AnyAsync(
                trufa => trufa.Sabor == sabor
            );

        if (saborExistente)
        {
            return BadRequest(new
            {
                mensagem =
                    "Já existe uma trufa com esse sabor."
            });
        }

        var trufa = new Trufa
        {
            Sabor = sabor,
            Descricao = request.Descricao?.Trim(),
            Preco = request.Preco,
            QuantidadeEstoque =
                request.QuantidadeEstoque,
            Ativa = request.Ativa,
            ImagemUrl = request.ImagemUrl?.Trim()
        };

        _context.Trufas.Add(trufa);

        await _context.SaveChangesAsync();

        var response = new TrufaResponse(
            trufa.Id,
            trufa.Sabor,
            trufa.Descricao,
            trufa.Preco,
            trufa.QuantidadeEstoque,
            trufa.Ativa,
            trufa.Ativa &&
                trufa.QuantidadeEstoque > 0,
            trufa.ImagemUrl
        );

        return CreatedAtAction(
            nameof(BuscarPorId),
            new { id = trufa.Id },
            response
        );
    }

    [Authorize(Roles = "Administrador")]
    [HttpPut("{id:int}")]
    public async Task<ActionResult> Atualizar(
        int id,
        TrufaRequest request)
    {
        var trufa =
            await _context.Trufas.FindAsync(id);

        if (trufa == null)
        {
            return NotFound(new
            {
                mensagem = "Trufa não encontrada."
            });
        }

        var sabor = request.Sabor.Trim();

        var saborUtilizado =
            await _context.Trufas.AnyAsync(
                item =>
                    item.Sabor == sabor &&
                    item.Id != id
            );

        if (saborUtilizado)
        {
            return BadRequest(new
            {
                mensagem =
                    "Já existe outra trufa com esse sabor."
            });
        }

        trufa.Sabor = sabor;
        trufa.Descricao =
            request.Descricao?.Trim();
        trufa.Preco = request.Preco;
        trufa.QuantidadeEstoque =
            request.QuantidadeEstoque;
        trufa.Ativa = request.Ativa;
        trufa.ImagemUrl =
            request.ImagemUrl?.Trim();

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [Authorize(Roles = "Administrador")]
    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Remover(int id)
    {
        var trufa =
            await _context.Trufas.FindAsync(id);

        if (trufa == null)
        {
            return NotFound(new
            {
                mensagem = "Trufa não encontrada."
            });
        }

        if (!trufa.Ativa)
        {
            return BadRequest(new
            {
                mensagem =
                    "Essa trufa já está desativada."
            });
        }

        trufa.Ativa = false;

        await _context.SaveChangesAsync();

        return NoContent();
    }
}