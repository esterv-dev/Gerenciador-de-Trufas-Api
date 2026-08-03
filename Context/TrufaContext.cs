using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using Api_de_Trufas.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Api_de_Trufas.Context;

public class TrufaContext : IdentityDbContext<Usuario>
{
    public TrufaContext(
        DbContextOptions<TrufaContext> options)
        : base(options)
    {
    }

    public DbSet<Trufa> Trufas { get; set; }

    public DbSet<Pedido> Pedidos { get; set; }

    public DbSet<PedidoItem> PedidoItens { get; set; }

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        ConfigurarTrufas(modelBuilder);
        ConfigurarPedidos(modelBuilder);
        ConfigurarPedidoItens(modelBuilder);
        AdicionarDadosIniciais(modelBuilder);
    }

    private static void ConfigurarTrufas(
        ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Trufa>()
            .HasIndex(trufa => trufa.Sabor)
            .IsUnique();

        modelBuilder.Entity<Trufa>()
            .Property(trufa => trufa.Preco)
            .HasPrecision(10, 2);
    }

    private static void ConfigurarPedidos(
        ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Pedido>()
            .Property(pedido => pedido.ValorTotal)
            .HasPrecision(10, 2);

        modelBuilder.Entity<Pedido>()
            .Property(pedido => pedido.Observacao)
            .HasMaxLength(500);

        modelBuilder.Entity<Pedido>()
            .HasIndex(pedido => pedido.ClienteId)
            .IsUnique()
            .HasFilter("[Status] = 1")
            .HasDatabaseName(
                "IX_Pedidos_ClienteId_Carrinho"
            );

        modelBuilder.Entity<Usuario>()
            .HasMany(usuario => usuario.Pedidos)
            .WithOne(pedido => pedido.Cliente)
            .HasForeignKey(pedido => pedido.ClienteId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    private static void ConfigurarPedidoItens(
        ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PedidoItem>()
            .HasKey(item => new
            {
                item.PedidoId,
                item.TrufaId
            });

        modelBuilder.Entity<PedidoItem>()
            .Property(item => item.PrecoUnitario)
            .HasPrecision(10, 2);

            modelBuilder.Entity<PedidoItem>()
    .Property(item => item.SaborRegistrado)
    .HasMaxLength(100)
    .IsRequired();

        modelBuilder.Entity<PedidoItem>()
            .HasOne(item => item.Pedido)
            .WithMany(pedido => pedido.Itens)
            .HasForeignKey(item => item.PedidoId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<PedidoItem>()
            .HasOne(item => item.Trufa)
            .WithMany(trufa => trufa.PedidoItens)
            .HasForeignKey(item => item.TrufaId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    private static void AdicionarDadosIniciais(
        ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Trufa>().HasData(
            new Trufa
            {
                Id = 1,
                Sabor = "Brigadeiro",
                Descricao =
                    "Trufa de chocolate com recheio de brigadeiro.",
                Preco = 4.00m,
                QuantidadeEstoque = 30,
                Ativa = false,
                ImagemUrl = null
            },
            new Trufa
            {
                Id = 2,
                Sabor = "Morango",
                Descricao =
                    "Trufa com recheio cremoso de morango.",
                Preco = 4.00m,
                QuantidadeEstoque = 25,
                Ativa = false,
                ImagemUrl = null
            },
            new Trufa
            {
                Id = 3,
                Sabor = "Maracujá",
                Descricao =
                    "Trufa de chocolate com recheio de maracujá.",
                Preco = 4.50m,
                QuantidadeEstoque = 20,
                Ativa = false,
                ImagemUrl = null
            },
            new Trufa
            {
                Id = 4,
                Sabor = "Ninho com Nutella",
                Descricao =
                    "Trufa de leite Ninho com creme de avelã.",
                Preco = 5.00m,
                QuantidadeEstoque = 15,
                Ativa = false,
                ImagemUrl = null
            }
        );
    }
}
