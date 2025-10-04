using System;
using System.Linq;
using CheckPoint1.Models;
using Microsoft.EntityFrameworkCore;

namespace CheckPoint1.Services;

public class EntityFrameworkService : IDisposable
{
    private readonly CheckpointContext _context;

    public EntityFrameworkService()
    {
        _context = new CheckpointContext();
        _context.Database.EnsureCreated();
    }

    // ========== CATEGORIAS ==========
    public void CriarCategoria()
    {
        Console.Write("Nome da categoria: ");
        var nome = Console.ReadLine() ?? string.Empty;
        Console.Write("Descrição (opcional): ");
        var desc = Console.ReadLine();

        var cat = new Categoria
        {
            Nome = nome.Trim(),
            Descricao = string.IsNullOrWhiteSpace(desc) ? null : desc!.Trim(),
            DataCriacao = DateTime.UtcNow
        };
        _context.Categorias.Add(cat);
        _context.SaveChanges();
        Console.WriteLine($"Categoria #{cat.Id} criada com sucesso!");
    }

    public void ListarCategorias()
    {
        var cats = _context.Categorias
            .Include(c => c.Produtos)
            .OrderBy(c => c.Nome)
            .ToList();

        Console.WriteLine("=== CATEGORIAS ===");
        foreach (var c in cats)
            Console.WriteLine($"[{c.Id}] {c.Nome} - {c.Descricao} (Produtos: {c.Produtos.Count})");
        if (!cats.Any()) Console.WriteLine("Nenhuma categoria cadastrada.");
    }

    // ========== PRODUTOS ==========
    public void CriarProduto()
    {
        ListarCategorias();
        Console.Write("CategoriaId: ");
        int.TryParse(Console.ReadLine(), out var categoriaId);

        Console.Write("Nome do produto: ");
        var nome = Console.ReadLine() ?? string.Empty;
        Console.Write("Descrição (opcional): ");
        var desc = Console.ReadLine();
        Console.Write("Preço (ex: 99,90): ");
        decimal.TryParse(Console.ReadLine(), out var preco);
        Console.Write("Estoque inicial: ");
        int.TryParse(Console.ReadLine(), out var estoque);

        var prod = new Produto
        {
            Nome = nome.Trim(),
            Descricao = string.IsNullOrWhiteSpace(desc) ? null : desc!.Trim(),
            Preco = preco,
            Estoque = estoque,
            DataCriacao = DateTime.UtcNow,
            CategoriaId = categoriaId,
            Ativo = true
        };
        _context.Produtos.Add(prod);
        _context.SaveChanges();
        Console.WriteLine($"Produto #{prod.Id} criado!");
    }

    public void ListarProdutos()
    {
        var prods = _context.Produtos
            .Include(p => p.Categoria)
            .OrderBy(p => p.Nome)
            .ToList();

        Console.WriteLine("=== PRODUTOS ===");
        foreach (var p in prods)
            Console.WriteLine($"[{p.Id}] {p.Nome} | Cat: {p.Categoria?.Nome} | Preço: {p.Preco:C} | Estoque: {p.Estoque}");
        if (!prods.Any()) Console.WriteLine("Nenhum produto cadastrado.");
    }

    // ========== CLIENTES ==========
    public void CriarCliente()
    {
        Console.Write("Nome: ");
        var nome = Console.ReadLine() ?? string.Empty;
        Console.Write("Email: ");
        var email = Console.ReadLine() ?? string.Empty;
        Console.Write("Telefone (opcional): ");
        var tel = Console.ReadLine();
        Console.Write("Cidade (opcional): ");
        var cidade = Console.ReadLine();
        Console.Write("Estado (UF, opcional): ");
        var uf = Console.ReadLine();
        Console.Write("CEP (opcional): ");
        var cep = Console.ReadLine();

        var cli = new Cliente
        {
            Nome = nome.Trim(),
            Email = email.Trim(),
            Telefone = string.IsNullOrWhiteSpace(tel) ? null : tel!.Trim(),
            Cidade = string.IsNullOrWhiteSpace(cidade) ? null : cidade!.Trim(),
            Estado = string.IsNullOrWhiteSpace(uf) ? null : uf!.Trim(),
            CEP = string.IsNullOrWhiteSpace(cep) ? null : cep!.Trim(),
            DataCadastro = DateTime.UtcNow,
            Ativo = true
        };

        _context.Clientes.Add(cli);
        try
        {
            _context.SaveChanges();
            Console.WriteLine($"Cliente #{cli.Id} criado!");
        }
        catch (DbUpdateException ex)
        {
            Console.WriteLine($"Erro ao salvar cliente (email pode ser duplicado): {ex.Message}");
        }
    }

    public void ListarClientes()
    {
        var clientes = _context.Clientes
            .OrderBy(c => c.Nome)
            .ToList();

        Console.WriteLine("=== CLIENTES ===");
        foreach (var c in clientes)
            Console.WriteLine($"[{c.Id}] {c.Nome} | {c.Email} | {c.Cidade}/{c.Estado} | Ativo: {c.Ativo}");
        if (!clientes.Any()) Console.WriteLine("Nenhum cliente cadastrado.");
    }

    // ========== PEDIDOS ==========
    public void CriarPedido()
    {
        ListarClientes();
        Console.Write("ClienteId: ");
        int.TryParse(Console.ReadLine(), out var clienteId);

        var numero = $"PED-{DateTime.UtcNow:yyyyMMddHHmmss}";

        var pedido = new Pedido
        {
            NumeroPedido = numero,
            DataPedido = DateTime.UtcNow,
            Status = StatusPedido.Pendente,
            ClienteId = clienteId,
            ValorTotal = 0m
        };
        _context.Pedidos.Add(pedido);
        _context.SaveChanges();

        Console.WriteLine("Adicione itens (produtoId quantidade). Vazio para finalizar.");
        while (true)
        {
            Console.Write("Item: ");
            var line = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(line)) break;
            var parts = line.Split(new[] { ' ', ';', ',' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 2 || !int.TryParse(parts[0], out var prodId) || !int.TryParse(parts[1], out var q))
            {
                Console.WriteLine("Entrada inválida. Use: <produtoId> <quantidade>");
                continue;
            }

            var prod = _context.Produtos.FirstOrDefault(p => p.Id == prodId);
            if (prod == null)
            {
                Console.WriteLine("Produto não encontrado.");
                continue;
            }
            if (q <= 0)
            {
                Console.WriteLine("Quantidade inválida.");
                continue;
            }
            if (prod.Estoque < q)
            {
                Console.WriteLine($"Estoque insuficiente. Disponível: {prod.Estoque}");
                continue;
            }

            var item = new PedidoItem
            {
                PedidoId = pedido.Id,
                ProdutoId = prod.Id,
                Quantidade = q,
                PrecoUnitario = prod.Preco,
                Desconto = 0m
            };
            _context.PedidoItens.Add(item);

            prod.Estoque -= q;
            pedido.ValorTotal += item.Subtotal;

            _context.SaveChanges();
            Console.WriteLine($"Item adicionado: {prod.Nome} x{q} (Subtotal {item.Subtotal:C})");
        }

        pedido.Status = StatusPedido.Confirmado;
        _context.SaveChanges();
        Console.WriteLine($"Pedido #{pedido.Id} ({pedido.NumeroPedido}) criado. Total: {pedido.ValorTotal:C}");
    }

    public void ListarPedidos()
    {
        var pedidos = _context.Pedidos
            .Include(p => p.Cliente)
            .Include(p => p.Itens).ThenInclude(i => i.Produto)
            .OrderByDescending(p => p.DataPedido)
            .ToList();

        Console.WriteLine("=== PEDIDOS ===");
        foreach (var p in pedidos)
        {
            Console.WriteLine($"[{p.Id}] {p.NumeroPedido} | Cliente: {p.Cliente.Nome} | Status: {p.Status} | Total: {p.ValorTotal:C}");
            foreach (var i in p.Itens)
                Console.WriteLine($"   - {i.Produto.Nome} x{i.Quantidade} @ {i.PrecoUnitario:C} -> {i.Subtotal:C}");
        }
        if (!pedidos.Any()) Console.WriteLine("Nenhum pedido.");
    }

    // ========== RELATÓRIOS COM EF ==========
    public void RelatorioTopProdutos()
    {
        Console.WriteLine("=== TOP PRODUTOS (por quantidade vendida) ===");
        var query = _context.PedidoItens
            .Include(i => i.Produto)
            .GroupBy(i => new { i.ProdutoId, i.Produto.Nome })
            .Select(g => new { g.Key.ProdutoId, g.Key.Nome, Quantidade = g.Sum(i => i.Quantidade) })
            .OrderByDescending(x => x.Quantidade)
            .Take(5)
            .ToList();

        foreach (var x in query)
            Console.WriteLine($"[{x.ProdutoId}] {x.Nome} -> {x.Quantidade} un.");
        if (!query.Any()) Console.WriteLine("Sem vendas.");
    }

    // Conversões para double por limitação do provider SQLite com agregações em decimal
    public void RelatorioFaturamentoPorCategoria()
    {
        Console.WriteLine("=== FATURAMENTO POR CATEGORIA ===");

        // Projeta p/ double antes do GroupBy (traduz 100% no servidor)
        var query = _context.PedidoItens
            .Select(i => new
            {
                Categoria = i.Produto.Categoria.Nome,
                Valor = (double)i.Quantidade * (double)i.PrecoUnitario
                        - (double)(i.Desconto ?? 0m)
            })
            .GroupBy(x => x.Categoria)
            .Select(g => new { Categoria = g.Key, Total = g.Sum(x => x.Valor) })
            .OrderByDescending(x => x.Total)
            .ToList();

        foreach (var x in query)
            Console.WriteLine($"{x.Categoria}: {x.Total:C}");
        if (!query.Any()) Console.WriteLine("Sem dados.");
    }

    public void RelatorioVendasMensais()
    {
        Console.WriteLine("=== VENDAS MENSAIS (total de pedidos) ===");
        var query = _context.Pedidos
            .GroupBy(p => new { p.DataPedido.Year, p.DataPedido.Month })
            .Select(g => new { g.Key.Year, g.Key.Month, Total = g.Sum(p => (double)p.ValorTotal) })
            .OrderBy(x => x.Year).ThenBy(x => x.Month)
            .ToList();

        foreach (var x in query)
            Console.WriteLine($"{x.Month:00}/{x.Year}: {x.Total:C}");
        if (!query.Any()) Console.WriteLine("Sem dados.");
    }

    public void AnaliseClientes()
    {
        Console.WriteLine("=== ANÁLISE DE CLIENTES ===");

        var porEstado = _context.Clientes
            .GroupBy(c => c.Estado ?? "??")
            .Select(g => new { Estado = g.Key, Qtde = g.Count() })
            .OrderByDescending(x => x.Qtde)
            .ToList();

        Console.WriteLine("Clientes por estado:");
        foreach (var x in porEstado)
            Console.WriteLine($" - {x.Estado}: {x.Qtde}");

        // ✅ cast dentro do Sum (a soma já é double no servidor)
        var totaisPorCliente = _context.Pedidos
            .GroupBy(p => p.ClienteId)
            .Select(g => g.Sum(p => (double)p.ValorTotal))
            .ToList();

        var ticketMedio = totaisPorCliente.Count > 0 ? totaisPorCliente.Average() : 0.0;

        Console.WriteLine($"Ticket médio por cliente: {ticketMedio:C}");
    }

    public void Dispose()
    {
        _context?.Dispose();
    }
}
