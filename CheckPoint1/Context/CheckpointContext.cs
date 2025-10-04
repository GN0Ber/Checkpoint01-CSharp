using Microsoft.EntityFrameworkCore;
using CheckPoint1.Models;
using System;

namespace CheckPoint1;

public class CheckpointContext : DbContext
{
    // DbSets
    public DbSet<Categoria> Categorias => Set<Categoria>();
    public DbSet<Produto> Produtos => Set<Produto>();
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Pedido> Pedidos => Set<Pedido>();
    public DbSet<PedidoItem> PedidoItens => Set<PedidoItem>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlite("Data Source=loja.db");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Relationships
        modelBuilder.Entity<Categoria>()
            .HasMany(c => c.Produtos)
            .WithOne(p => p.Categoria)
            .HasForeignKey(p => p.CategoriaId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Cliente>()
            .HasMany(c => c.Pedidos)
            .WithOne(p => p.Cliente)
            .HasForeignKey(p => p.ClienteId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Pedido>()
            .HasMany(p => p.Itens)
            .WithOne(i => i.Pedido)
            .HasForeignKey(i => i.PedidoId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Produto>()
            .HasMany(p => p.PedidoItens)
            .WithOne(i => i.Produto)
            .HasForeignKey(i => i.ProdutoId)
            .OnDelete(DeleteBehavior.Restrict);

        // Unique Indexes
        modelBuilder.Entity<Cliente>()
            .HasIndex(c => c.Email)
            .IsUnique();

        modelBuilder.Entity<Pedido>()
            .HasIndex(p => p.NumeroPedido)
            .IsUnique();

        // Seed data
        var now = new DateTime(2025,10,03,12,0,0,DateTimeKind.Utc);

        // Categorias
        var cat1 = new Categoria { Id = 1, Nome = "Eletrônicos", Descricao = "Gadgets e dispositivos", DataCriacao = now };
        var cat2 = new Categoria { Id = 2, Nome = "Vestuário", Descricao = "Roupas e acessórios", DataCriacao = now };
        var cat3 = new Categoria { Id = 3, Nome = "Livros", Descricao = "Livros impressos", DataCriacao = now };
        modelBuilder.Entity<Categoria>().HasData(cat1, cat2, cat3);

        // Produtos (2 por categoria)
        var prod1 = new Produto { Id = 1, Nome = "Fone Bluetooth", Descricao = "Fone in-ear com case", Preco = 199.90m, Estoque = 50, DataCriacao = now, Ativo = true, CategoriaId = 1 };
        var prod2 = new Produto { Id = 2, Nome = "Mouse Gamer", Descricao = "RGB 6 botões", Preco = 149.90m, Estoque = 30, DataCriacao = now, Ativo = true, CategoriaId = 1 };
        var prod3 = new Produto { Id = 3, Nome = "Camiseta Algodão", Descricao = "100% algodão", Preco = 49.90m, Estoque = 100, DataCriacao = now, Ativo = true, CategoriaId = 2 };
        var prod4 = new Produto { Id = 4, Nome = "Jaqueta Jeans", Descricao = "Unissex", Preco = 199.00m, Estoque = 15, DataCriacao = now, Ativo = true, CategoriaId = 2 };
        var prod5 = new Produto { Id = 5, Nome = "Livro C# Básico", Descricao = "Programação para iniciantes", Preco = 89.90m, Estoque = 40, DataCriacao = now, Ativo = true, CategoriaId = 3 };
        var prod6 = new Produto { Id = 6, Nome = "Livro EF Core", Descricao = "Mapeando entidades", Preco = 119.90m, Estoque = 25, DataCriacao = now, Ativo = true, CategoriaId = 3 };
        modelBuilder.Entity<Produto>().HasData(prod1, prod2, prod3, prod4, prod5, prod6);

        // Clientes
        var cli1 = new Cliente { Id = 1, Nome = "Ana Silva", Email = "ana.silva@example.com", Telefone = "(11) 90000-0001", Cidade = "São Paulo", Estado = "SP", CEP = "01000-000", DataCadastro = now, Ativo = true };
        var cli2 = new Cliente { Id = 2, Nome = "Bruno Souza", Email = "bruno.souza@example.com", Telefone = "(21) 90000-0002", Cidade = "Rio de Janeiro", Estado = "RJ", CEP = "20000-000", DataCadastro = now, Ativo = true };
        modelBuilder.Entity<Cliente>().HasData(cli1, cli2);

        // Pedidos (com ValorTotal já calculado)
        var ped1 = new Pedido { Id = 1, NumeroPedido = "PED-0001", DataPedido = now, Status = StatusPedido.Confirmado, ValorTotal = 549.50m, Desconto = 0m, Observacoes = "Pedido inicial", ClienteId = 1 };
        var ped2 = new Pedido { Id = 2, NumeroPedido = "PED-0002", DataPedido = now.AddMinutes(5), Status = StatusPedido.EmAndamento, ValorTotal = 229.80m, Desconto = 0m, Observacoes = "Segundo pedido", ClienteId = 2 };
        modelBuilder.Entity<Pedido>().HasData(ped1, ped2);

        // Itens de Pedido
        var item1 = new PedidoItem { Id = 1, PedidoId = 1, ProdutoId = 1, Quantidade = 2, PrecoUnitario = 199.90m, Desconto = 0m };
        var item2 = new PedidoItem { Id = 2, PedidoId = 1, ProdutoId = 3, Quantidade = 3, PrecoUnitario = 49.90m, Desconto = 0m };
        var item3 = new PedidoItem { Id = 3, PedidoId = 2, ProdutoId = 2, Quantidade = 1, PrecoUnitario = 149.90m, Desconto = 10m };
        var item4 = new PedidoItem { Id = 4, PedidoId = 2, ProdutoId = 5, Quantidade = 1, PrecoUnitario = 89.90m, Desconto = 0m };
        modelBuilder.Entity<PedidoItem>().HasData(item1, item2, item3, item4);
    }
}