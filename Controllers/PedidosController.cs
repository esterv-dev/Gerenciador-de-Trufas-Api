using System.Data;
using System.Security.Claims;
using Api_de_Trufas.Context;
using Api_de_Trufas.DTOs.Pedidos;
using Api_de_Trufas.Enums;
using Api_de_Trufas.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api_de_Trufas.Controllers;

[ApiController]
[Route("api/pedidos")]
[Authorize]
public class PedidosController : ControllerBase
{
    private readonly TrufaContext _context;
    private readonly UserManager<Usuario> _userManager;

    public PedidosController(
        TrufaContext context,
        UserManager<Usuario> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    
   [Authorize(Roles = "Cliente")]
[HttpGet("carrinho")]
public async Task<ActionResult<PedidoResponse>> ObterCarrinho()
{
    var usuarioId = ObterUsuarioId();

    var carrinho = await _context.Pedidos
        .AsNoTracking()
        .Include(pedido => pedido.Cliente)
        .Include(pedido => pedido.Itens)
        .ThenInclude(item => item.Trufa)
        .FirstOrDefaultAsync(pedido =>
            pedido.ClienteId == usuarioId &&
            pedido.Status == StatusPedido.Carrinho
        );

    if (carrinho == null)
    {
        return NotFound(new
        {
            mensagem = "O carrinho está vazio."
        });
    }

    return Ok(ConverterPedidoResponse(carrinho));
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
                mensagem = "Trufa nao encontrada ou indisponivel."
            });
        }

        if (request.Quantidade > trufa.QuantidadeEstoque)
        {
            return BadRequest(new
            {
                mensagem =
                    $"Existem apenas {trufa.QuantidadeEstoque} unidades disponiveis."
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
    SaborRegistrado = trufa.Sabor,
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
                        $"Existem apenas {trufa.QuantidadeEstoque} unidades disponiveis."
                });
            }

            itemExistente.Quantidade = novaQuantidade;
            itemExistente.PrecoUnitario = trufa.Preco;
            itemExistente.SaborRegistrado = trufa.Sabor;
        }

        AtualizarValorTotal(carrinho);

        await _context.SaveChangesAsync();

        var response =
            await BuscarPedidoResponseAsync(carrinho.Id);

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
                mensagem = "Carrinho nao encontrado."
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
                mensagem = "Item nao encontrado no carrinho."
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
                mensagem = "Trufa nao encontrada ou indisponivel."
            });
        }

        if (request.Quantidade > trufa.QuantidadeEstoque)
        {
            return BadRequest(new
            {
                mensagem =
                    $"Existem apenas {trufa.QuantidadeEstoque} unidades disponiveis."
            });
        }

        item.Quantidade = request.Quantidade;
        item.PrecoUnitario = trufa.Preco;

        AtualizarValorTotal(carrinho);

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
                mensagem = "Carrinho nao encontrado."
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
                mensagem = "Item nao encontrado no carrinho."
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
[Authorize(Roles = "Cliente")]
[HttpPost("carrinho/finalizar")]
public async Task<ActionResult<PedidoResponse>> EnviarPedido()
{
    var usuarioId = ObterUsuarioId();

    await using var transacao =
        await _context.Database.BeginTransactionAsync(
            IsolationLevel.Serializable
        );

    try
    {
        var carrinho = await _context.Pedidos
            .Include(pedido => pedido.Itens)
            .ThenInclude(item => item.Trufa)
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

        if (carrinho.Itens.Count == 0)
        {
            return BadRequest(new
            {
                mensagem =
                    "Não é possível enviar um carrinho vazio."
            });
        }

        var erroEstoque =
            ObterErroEstoqueParaFinalizacao(carrinho);

        if (erroEstoque != null)
        {
            return BadRequest(new
            {
                mensagem = erroEstoque
            });
        }

        BaixarEstoque(carrinho);

        carrinho.EstoqueReservado = true;
        carrinho.Status = StatusPedido.Pendente;
        carrinho.StatusPagamento =
            StatusPagamento.Pendente;
        carrinho.DataPagamento = null;
        carrinho.DataFinalizacao = null;

        await _context.SaveChangesAsync();
        await transacao.CommitAsync();

        var pedidoResponse =
            await BuscarPedidoResponseAsync(carrinho.Id);

        return Ok(pedidoResponse);
    }
    catch
    {
        await transacao.RollbackAsync();
        throw;
    }
}
  [Authorize(Roles = "Cliente")]
[HttpGet("meus")]
public async Task<ActionResult> ListarMeusPedidos(
    [FromQuery] StatusPedido? status,
    [FromQuery] StatusPagamento? pagamento,
    [FromQuery] int pagina = 1,
    [FromQuery] int tamanhoPagina = 10)
{
    var usuarioId = ObterUsuarioId();

    var validacao = ValidarPaginacao(
        pagina,
        tamanhoPagina
    );

    if (validacao != null)
    {
        return validacao;
    }

    var consulta = _context.Pedidos
        .AsNoTracking()
        .Include(pedido => pedido.Cliente)
        .Include(pedido => pedido.Itens)
        .ThenInclude(item => item.Trufa)
        .Where(pedido =>
            pedido.ClienteId == usuarioId &&
            pedido.Status != StatusPedido.Carrinho
        );

    if (status.HasValue)
    {
        consulta = consulta.Where(
            pedido => pedido.Status == status.Value
        );
    }

    if (pagamento.HasValue)
    {
        consulta = consulta.Where(
            pedido =>
                pedido.StatusPagamento == pagamento.Value
        );
    }

    var totalRegistros =
        await consulta.CountAsync();

    var pedidosDoBanco = await consulta
        .OrderByDescending(
            pedido => pedido.DataCriacao
        )
        .Skip((pagina - 1) * tamanhoPagina)
        .Take(tamanhoPagina)
        .ToListAsync();

    var pedidos = pedidosDoBanco
        .Select(ConverterPedidoResponse)
        .ToList();

    return Ok(CriarRespostaPaginada(
        pagina,
        tamanhoPagina,
        totalRegistros,
        pedidos
    ));
}

   [Authorize(Roles = "Cliente")]
[HttpGet("minha-divida")]
public async Task<ActionResult<DividaResponse>>
    ConsultarMinhaDivida()
{
    var usuarioId = ObterUsuarioId();

    var pedidosDoBanco = await _context.Pedidos
        .AsNoTracking()
        .Include(pedido => pedido.Cliente)
        .Include(pedido => pedido.Itens)
        .ThenInclude(item => item.Trufa)
        .Where(pedido =>
            pedido.ClienteId == usuarioId &&
            pedido.Status == StatusPedido.Finalizado &&
            pedido.StatusPagamento ==
                StatusPagamento.Pendente
        )
        .OrderByDescending(pedido =>
            pedido.DataFinalizacao ??
            pedido.DataCriacao
        )
        .ToListAsync();

    var pedidosPendentes = pedidosDoBanco
        .Select(ConverterPedidoResponse)
        .ToList();

    var response = new DividaResponse(
        pedidosPendentes.Sum(
            pedido => pedido.ValorTotal
        ),
        pedidosPendentes.Count,
        pedidosPendentes
    );

    return Ok(response);
}
    [Authorize(Roles = "Administrador")]
[HttpGet]
public async Task<ActionResult> ListarTodosPedidos(
    [FromQuery] StatusPedido? status,
    [FromQuery] StatusPagamento? pagamento,
    [FromQuery] string? cliente,
    [FromQuery] int pagina = 1,
    [FromQuery] int tamanhoPagina = 10)
{
    var validacao = ValidarPaginacao(
        pagina,
        tamanhoPagina
    );

    if (validacao != null)
    {
        return validacao;
    }

    var consulta = _context.Pedidos
        .AsNoTracking()
        .Include(pedido => pedido.Cliente)
        .Include(pedido => pedido.Itens)
        .ThenInclude(item => item.Trufa)
        .Where(pedido =>
            pedido.Status != StatusPedido.Carrinho
        );

    if (status.HasValue)
    {
        consulta = consulta.Where(
            pedido => pedido.Status == status.Value
        );
    }

    if (pagamento.HasValue)
    {
        consulta = consulta.Where(
            pedido =>
                pedido.StatusPagamento == pagamento.Value
        );
    }

    if (!string.IsNullOrWhiteSpace(cliente))
    {
        var termo = cliente.Trim();

        consulta = consulta.Where(
            pedido =>
                pedido.Cliente.Nome.Contains(termo) ||
                (
                    pedido.Cliente.Email != null &&
                    pedido.Cliente.Email.Contains(termo)
                )
        );
    }

    var totalRegistros =
        await consulta.CountAsync();

    var pedidosDoBanco = await consulta
        .OrderByDescending(
            pedido => pedido.DataCriacao
        )
        .Skip((pagina - 1) * tamanhoPagina)
        .Take(tamanhoPagina)
        .ToListAsync();

    var pedidos = pedidosDoBanco
        .Select(ConverterPedidoResponse)
        .ToList();

    return Ok(CriarRespostaPaginada(
        pagina,
        tamanhoPagina,
        totalRegistros,
        pedidos
    ));
}

    [Authorize(Roles = "Administrador")]
    [HttpPost("manual")]
    public async Task<ActionResult<PedidoResponse>> CriarPedidoManual(
        CriarPedidoManualRequest request)
    {
        var cliente =
            await _userManager.FindByIdAsync(
                request.ClienteId
            );

        if (cliente == null)
        {
            return NotFound(new
            {
                mensagem = "Cliente nao encontrado."
            });
        }

        if (!await _userManager.IsInRoleAsync(
            cliente,
            "Cliente"))
        {
            return BadRequest(new
            {
                mensagem =
                    "O usuario informado nao possui perfil de cliente."
            });
        }

        var itensAgrupados = request.Itens
            .GroupBy(item => item.TrufaId)
            .Select(grupo => new
            {
                TrufaId = grupo.Key,
                Quantidade = grupo.Sum(item =>
                    item.Quantidade
                )
            })
            .ToList();

        if (itensAgrupados.Count == 0)
        {
            return BadRequest(new
            {
                mensagem = "Informe pelo menos uma trufa."
            });
        }

        await using var transacao =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable
            );

        try
        {
            var trufaIds = itensAgrupados
                .Select(item => item.TrufaId)
                .ToList();

            var trufas = await _context.Trufas
                .Where(trufa =>
                    trufaIds.Contains(trufa.Id)
                )
                .ToDictionaryAsync(trufa => trufa.Id);

            foreach (var item in itensAgrupados)
            {
                if (!trufas.TryGetValue(
                    item.TrufaId,
                    out var trufa))
                {
                    return NotFound(new
                    {
                        mensagem =
                            $"Trufa {item.TrufaId} nao encontrada."
                    });
                }

                if (!trufa.Ativa)
                {
                    return BadRequest(new
                    {
                        mensagem =
                            $"A trufa {trufa.Sabor} esta desativada."
                    });
                }

                if (item.Quantidade >
                    trufa.QuantidadeEstoque)
                {
                    return BadRequest(new
                    {
                        mensagem =
                            $"Estoque insuficiente para {trufa.Sabor}. " +
                            $"Disponivel: {trufa.QuantidadeEstoque}."
                    });
                }
            }

            var dataFinalizacao =
                request.DataFinalizacao ?? DateTime.UtcNow;

            var pedido = new Pedido
            {
                ClienteId = request.ClienteId,
                DataCriacao = dataFinalizacao,
                DataFinalizacao = dataFinalizacao,
                Status = StatusPedido.Finalizado,
                StatusPagamento = StatusPagamento.Pendente,
                CriadoPeloAdmin = true,
                EstoqueReservado = true,
                Observacao = request.Observacao?.Trim()
            };

            foreach (var item in itensAgrupados)
            {
                var trufa = trufas[item.TrufaId];

                trufa.QuantidadeEstoque -= item.Quantidade;

              pedido.Itens.Add(new PedidoItem
{
    TrufaId = trufa.Id,
    SaborRegistrado = trufa.Sabor,
    Quantidade = item.Quantidade,
    PrecoUnitario = trufa.Preco
});
            }

            AtualizarValorTotal(pedido);

            _context.Pedidos.Add(pedido);

            await _context.SaveChangesAsync();
            await transacao.CommitAsync();

            var response =
                await BuscarPedidoResponseAsync(pedido.Id);

            return StatusCode(
                StatusCodes.Status201Created,
                response
            );
        }
        catch
        {
            await transacao.RollbackAsync();
            throw;
        }
    }

  [Authorize(Roles = "Administrador")]
[HttpPut("{id:int}/status")]
public async Task<ActionResult> AtualizarStatus(
    int id,
    AtualizarStatusRequest request)
{
    if (request.Status == StatusPedido.Carrinho)
    {
        return BadRequest(new
        {
            mensagem =
                "Não é possível voltar um pedido para o carrinho."
        });
    }

    await using var transacao =
        await _context.Database.BeginTransactionAsync(
            IsolationLevel.Serializable
        );

    try
    {
        var pedido = await _context.Pedidos
            .Include(pedido => pedido.Itens)
            .ThenInclude(item => item.Trufa)
            .FirstOrDefaultAsync(pedido =>
                pedido.Id == id
            );

        if (pedido == null)
        {
            return NotFound(new
            {
                mensagem = "Pedido não encontrado."
            });
        }

        if (pedido.Status == StatusPedido.Carrinho)
        {
            return BadRequest(new
            {
                mensagem =
                    "Esse pedido ainda está no carrinho do cliente."
            });
        }

        if (pedido.Status == request.Status)
        {
            return BadRequest(new
            {
                mensagem =
                    "O pedido já possui esse status."
            });
        }

        var transicaoValida = pedido.Status switch
        {
            StatusPedido.Pendente =>
                request.Status == StatusPedido.EmPreparacao ||
                request.Status == StatusPedido.Cancelado,

            StatusPedido.EmPreparacao =>
                request.Status == StatusPedido.Pronto ||
                request.Status == StatusPedido.Cancelado,

            StatusPedido.Pronto =>
                request.Status == StatusPedido.Finalizado ||
                request.Status == StatusPedido.Cancelado,

            StatusPedido.Finalizado => false,
            StatusPedido.Cancelado => false,

            _ => false
        };

        if (!transicaoValida)
        {
            return BadRequest(new
            {
                mensagem =
                    $"Não é permitido alterar o pedido de " +
                    $"{pedido.Status} para {request.Status}."
            });
        }

        // Corrige pedidos antigos que ainda não tiveram
        // o estoque reservado.
        if (!pedido.EstoqueReservado &&
            request.Status != StatusPedido.Cancelado)
        {
            var erroEstoque =
                ObterErroEstoqueParaFinalizacao(pedido);

            if (erroEstoque != null)
            {
                return BadRequest(new
                {
                    mensagem = erroEstoque
                });
            }

            BaixarEstoque(pedido);
            pedido.EstoqueReservado = true;
        }

        if (request.Status == StatusPedido.Cancelado)
        {
            if (pedido.EstoqueReservado)
            {
                DevolverEstoque(pedido);
                pedido.EstoqueReservado = false;
            }

            pedido.DataFinalizacao = null;
            pedido.DataPagamento = null;
            pedido.StatusPagamento =
                StatusPagamento.Pendente;
        }

        if (request.Status == StatusPedido.Finalizado)
        {
            pedido.DataFinalizacao = DateTime.UtcNow;
            pedido.DataPagamento = null;
            pedido.StatusPagamento =
                StatusPagamento.Pendente;
        }

        pedido.Status = request.Status;

        await _context.SaveChangesAsync();
        await transacao.CommitAsync();

        return NoContent();
    }
    catch
    {
        await transacao.RollbackAsync();
        throw;
    }
}
    [Authorize(Roles = "Administrador")]
    [HttpPut("{id:int}/pagamento")]
    public async Task<ActionResult> AtualizarPagamento(
        int id,
        AtualizarPagamentoRequest request)
    {
        var pedido =
            await _context.Pedidos.FindAsync(id);

        if (pedido == null)
        {
            return NotFound(new
            {
                mensagem = "Pedido nao encontrado."
            });
        }

        if (pedido.Status != StatusPedido.Finalizado)
        {
            return BadRequest(new
            {
                mensagem =
                    "Somente pedidos finalizados podem ter pagamento alterado."
            });
        }

        pedido.StatusPagamento =
            request.StatusPagamento;

        pedido.DataPagamento =
            request.StatusPagamento == StatusPagamento.Pago
                ? DateTime.UtcNow
                : null;

        await _context.SaveChangesAsync();

        return NoContent();
    }

   [Authorize(Roles = "Administrador")]
[HttpGet("dividas-clientes")]
public async Task<ActionResult<IEnumerable<ClienteDividaResponse>>>
    ListarDividasClientes()
{
    var pedidosPendentes = await _context.Pedidos
        .AsNoTracking()
        .Include(pedido => pedido.Cliente)
        .Where(pedido =>
            pedido.Status == StatusPedido.Finalizado &&
            pedido.StatusPagamento ==
                StatusPagamento.Pendente
        )
        .ToListAsync();

    var dividas = pedidosPendentes
        .GroupBy(pedido => new
        {
            pedido.ClienteId,
            pedido.Cliente.Nome,
            pedido.Cliente.Email
        })
        .Select(grupo => new ClienteDividaResponse(
            grupo.Key.ClienteId,
            grupo.Key.Nome,
            grupo.Key.Email ?? string.Empty,
            grupo.Sum(pedido => pedido.ValorTotal),
            grupo.Count()
        ))
        .OrderByDescending(cliente =>
            cliente.TotalPendente
        )
        .ToList();

    return Ok(dividas);
}

    [Authorize(Roles = "Administrador")]
    [HttpGet("dashboard")]
    public async Task<ActionResult<DashboardAdminResponse>>
        ObterDashboard([FromQuery] int limiteRanking = 5)
    {
        if (limiteRanking < 1 || limiteRanking > 20)
        {
            return BadRequest(new
            {
                mensagem =
                    "O limite do ranking deve estar entre 1 e 20."
            });
        }

        var pedidosPendentes = await _context.Pedidos
            .AsNoTracking()
            .CountAsync(pedido =>
                pedido.Status == StatusPedido.Pendente
            );

        var pedidosEmPreparacao = await _context.Pedidos
            .AsNoTracking()
            .CountAsync(pedido =>
                pedido.Status == StatusPedido.EmPreparacao
            );

        var pedidosProntos = await _context.Pedidos
            .AsNoTracking()
            .CountAsync(pedido =>
                pedido.Status == StatusPedido.Pronto
            );

        var pedidosFinalizados = await _context.Pedidos
            .AsNoTracking()
            .CountAsync(pedido =>
                pedido.Status == StatusPedido.Finalizado
            );

        var pedidosCancelados = await _context.Pedidos
            .AsNoTracking()
            .CountAsync(pedido =>
                pedido.Status == StatusPedido.Cancelado
            );

     var valorAReceber = await _context.Pedidos
    .AsNoTracking()
    .Where(pedido =>
        pedido.Status == StatusPedido.Finalizado &&
        pedido.StatusPagamento ==
            StatusPagamento.Pendente
    )
    .SumAsync(pedido =>
        (decimal?)pedido.ValorTotal
    ) ?? 0m;

        var clientesComDivida = await _context.Pedidos
            .AsNoTracking()
            .Where(pedido =>
                pedido.Status == StatusPedido.Finalizado &&
                pedido.StatusPagamento ==
                    StatusPagamento.Pendente
            )
            .Select(pedido => pedido.ClienteId)
            .Distinct()
            .CountAsync();

        var trufasBaixoEstoque = await _context.Trufas
            .AsNoTracking()
            .CountAsync(trufa =>
                trufa.Ativa &&
                trufa.QuantidadeEstoque <= 5
            );

   var clientesMaisCompraram =
    await BuscarClientesMaisCompraramAsync(
        limiteRanking
    );

        var response = new DashboardAdminResponse(
            pedidosPendentes,
            pedidosEmPreparacao,
            pedidosProntos,
            pedidosFinalizados,
            pedidosCancelados,
            clientesComDivida,
            trufasBaixoEstoque,
            valorAReceber,
            clientesMaisCompraram
        );

        return Ok(response);
    }

    [Authorize(Roles = "Administrador")]
[HttpGet("relatorios/clientes-mais-compraram")]
public async Task<ActionResult<IEnumerable<ClienteCompraResponse>>>
    ListarClientesQueMaisCompraram(
        [FromQuery] int limite = 10)
{
    if (limite < 1 || limite > 50)
    {
        return BadRequest(new
        {
            mensagem =
                "O limite deve estar entre 1 e 50."
        });
    }

    var clientes =
        await BuscarClientesMaisCompraramAsync(limite);

    return Ok(clientes);
}

    private string ObterUsuarioId()
    {
        return User.FindFirstValue(
            ClaimTypes.NameIdentifier
        ) ?? throw new UnauthorizedAccessException(
            "Usuario nao identificado."
        );
    }

   

private async Task<PedidoResponse?>
    BuscarPedidoResponseAsync(int pedidoId)
{
    var pedido = await _context.Pedidos
        .AsNoTracking()
        .Include(pedido => pedido.Cliente)
        .Include(pedido => pedido.Itens)
        .ThenInclude(item => item.Trufa)
        .FirstOrDefaultAsync(pedido =>
            pedido.Id == pedidoId
        );

    if (pedido == null)
    {
        return null;
    }

    return ConverterPedidoResponse(pedido);
}

    private async Task<List<ClienteCompraResponse>>
    BuscarClientesMaisCompraramAsync(int limite)
{
    var compras = await _context.PedidoItens
        .AsNoTracking()
        .Where(item =>
            item.Pedido.Status ==
                StatusPedido.Finalizado
        )
        .Select(item => new
        {
            item.Pedido.ClienteId,

            NomeCliente =
                item.Pedido.Cliente.Nome,

            EmailCliente =
                item.Pedido.Cliente.Email ??
                string.Empty,

            item.Quantidade,
            item.PrecoUnitario
        })
        .ToListAsync();

    return compras
        .GroupBy(item => new
        {
            item.ClienteId,
            item.NomeCliente,
            item.EmailCliente
        })
        .Select(grupo => new ClienteCompraResponse(
            grupo.Key.ClienteId,
            grupo.Key.NomeCliente,
            grupo.Key.EmailCliente,
            grupo.Sum(item => item.Quantidade),
            grupo.Sum(item =>
                item.Quantidade *
                item.PrecoUnitario
            )
        ))
        .OrderByDescending(cliente =>
            cliente.QuantidadeTrufas
        )
        .ThenByDescending(cliente =>
            cliente.ValorTotal
        )
        .Take(limite)
        .ToList();
}

private static PedidoResponse ConverterPedidoResponse(
    Pedido pedido)
{
    var itens = pedido.Itens
        .OrderBy(item =>
            string.IsNullOrWhiteSpace(
                item.SaborRegistrado
            )
                ? item.Trufa.Sabor
                : item.SaborRegistrado
        )
        .Select(item =>
        {
            var sabor =
                string.IsNullOrWhiteSpace(
                    item.SaborRegistrado
                )
                    ? item.Trufa.Sabor
                    : item.SaborRegistrado;

            return new PedidoItemResponse(
                item.TrufaId,
                sabor,
                item.Quantidade,
                item.PrecoUnitario,
                item.Quantidade *
                    item.PrecoUnitario
            );
        })
        .ToList();

    return new PedidoResponse(
        pedido.Id,
        pedido.ClienteId,
        pedido.Cliente.Nome,
        pedido.Cliente.Email ?? string.Empty,
        pedido.DataCriacao,
        pedido.DataFinalizacao,
        pedido.DataPagamento,
        pedido.CriadoPeloAdmin,
        pedido.Observacao,
        pedido.Status,
        pedido.StatusPagamento,
        pedido.ValorTotal,
        itens
    );
}
    private static ActionResult? ValidarPaginacao(
        int pagina,
        int tamanhoPagina)
    {
        if (pagina < 1)
        {
            return new BadRequestObjectResult(new
            {
                mensagem =
                    "A pagina deve ser maior ou igual a 1."
            });
        }

        if (tamanhoPagina < 1 || tamanhoPagina > 50)
        {
            return new BadRequestObjectResult(new
            {
                mensagem =
                    "O tamanho da pagina deve estar entre 1 e 50."
            });
        }

        return null;
    }

    private static object CriarRespostaPaginada(
        int pagina,
        int tamanhoPagina,
        int totalRegistros,
        List<PedidoResponse> pedidos)
    {
        var totalPaginas = (int)Math.Ceiling(
            totalRegistros /
            (double)tamanhoPagina
        );

        return new
        {
            paginaAtual = pagina,
            tamanhoPagina,
            totalRegistros,
            totalPaginas,
            pedidos
        };
    }

    private static void AtualizarValorTotal(Pedido pedido)
    {
        pedido.ValorTotal = pedido.Itens.Sum(
            item => item.Quantidade * item.PrecoUnitario
        );
    }

    private static string? ObterErroEstoqueParaFinalizacao(
        Pedido pedido)
    {
        foreach (var item in pedido.Itens)
        {
            if (!item.Trufa.Ativa)
            {
                return
                    $"A trufa {item.Trufa.Sabor} nao esta mais disponivel.";
            }

            if (item.Quantidade >
                item.Trufa.QuantidadeEstoque)
            {
                return
                    $"Estoque insuficiente para {item.Trufa.Sabor}. " +
                    $"Disponivel: {item.Trufa.QuantidadeEstoque}.";
            }
        }

        return null;
    }

  private static void BaixarEstoque(Pedido pedido)
{
    foreach (var item in pedido.Itens)
    {
        item.SaborRegistrado = item.Trufa.Sabor;
        item.PrecoUnitario = item.Trufa.Preco;

        item.Trufa.QuantidadeEstoque -= item.Quantidade;
    }

    AtualizarValorTotal(pedido);
}

    private static void DevolverEstoque(Pedido pedido)
    {
        foreach (var item in pedido.Itens)
        {
            item.Trufa.QuantidadeEstoque += item.Quantidade;
        }
    }
}
