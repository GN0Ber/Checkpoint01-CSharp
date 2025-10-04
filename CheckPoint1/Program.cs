using System;
using CheckPoint1.Services;

namespace CheckPoint1;

public class Program
{
    private static readonly EntityFrameworkService EfService = new();
    private static readonly AdoNetService AdoService = new();

    public static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        InicializarBanco();

        string? op;
        do
        {
            MostrarMenuPrincipal();
            op = Console.ReadLine();

            switch (op)
            {
                case "1": MenuCategorias(); break;
                case "2": MenuProdutos(); break;
                case "3": MenuClientes(); break;
                case "4": MenuPedidos(); break;
                case "5": MenuRelatoriosEf(); break;
                case "6": MenuRelatoriosAdo(); break;
                case "7": AdoService.TestarConexao(); Pausa(); break;
                case "0": break;
                default: Console.WriteLine("Opção inválida."); Pausa(); break;
            }
        } while (op != "0");

        EfService.Dispose();
        Console.WriteLine("Sistema encerrado.");
    }

    private static void InicializarBanco()
    {
        Console.WriteLine("Inicializando banco de dados (SQLite)...");
        try
        {
            using var ctx = new CheckpointContext();
            ctx.Database.EnsureCreated();
            Console.WriteLine("Banco pronto!\n");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Erro ao inicializar o banco: " + ex.Message);
        }
    }

    private static void MostrarMenuPrincipal()
    {
        Console.WriteLine();
        Console.WriteLine("╔══════════════════════════════════════╗");
        Console.WriteLine("║            MENU PRINCIPAL            ║");
        Console.WriteLine("╠══════════════════════════════════════╣");
        Console.WriteLine("║ 1 - Categorias (CRUD)                ║");
        Console.WriteLine("║ 2 - Produtos (CRUD)                  ║");
        Console.WriteLine("║ 3 - Clientes (CRUD)                  ║");
        Console.WriteLine("║ 4 - Pedidos                          ║");
        Console.WriteLine("║ 5 - Relatórios (Entity Framework)    ║");
        Console.WriteLine("║ 6 - Relatórios (ADO.NET)             ║");
        Console.WriteLine("║ 7 - Testar conexão ADO.NET           ║");
        Console.WriteLine("║ 0 - Sair                             ║");
        Console.WriteLine("╚══════════════════════════════════════╝");
        Console.Write("Escolha: ");
    }

    private static void MenuCategorias()
    {
        Console.WriteLine("\n--- CATEGORIAS ---");
        Console.WriteLine("1) Criar");
        Console.WriteLine("2) Listar");
        Console.WriteLine("0) Voltar");
        Console.Write("Opção: ");
        var op = Console.ReadLine();
        switch (op)
        {
            case "1": EfService.CriarCategoria(); Pausa(); break;
            case "2": EfService.ListarCategorias(); Pausa(); break;
        }
    }

    private static void MenuProdutos()
    {
        Console.WriteLine("\n--- PRODUTOS ---");
        Console.WriteLine("1) Criar");
        Console.WriteLine("2) Listar");
        Console.WriteLine("0) Voltar");
        Console.Write("Opção: ");
        var op = Console.ReadLine();
        switch (op)
        {
            case "1": EfService.CriarProduto(); Pausa(); break;
            case "2": EfService.ListarProdutos(); Pausa(); break;
        }
    }

    private static void MenuClientes()
    {
        Console.WriteLine("\n--- CLIENTES ---");
        Console.WriteLine("1) Criar");
        Console.WriteLine("2) Listar");
        Console.WriteLine("0) Voltar");
        Console.Write("Opção: ");
        var op = Console.ReadLine();
        switch (op)
        {
            case "1": EfService.CriarCliente(); Pausa(); break;
            case "2": EfService.ListarClientes(); Pausa(); break;
        }
    }

    private static void MenuPedidos()
    {
        Console.WriteLine("\n--- PEDIDOS ---");
        Console.WriteLine("1) Criar pedido");
        Console.WriteLine("2) Listar pedidos");
        Console.WriteLine("0) Voltar");
        Console.Write("Opção: ");
        var op = Console.ReadLine();
        switch (op)
        {
            case "1": EfService.CriarPedido(); Pausa(); break;
            case "2": EfService.ListarPedidos(); Pausa(); break;
        }
    }

    private static void MenuRelatoriosEf()
    {
        Console.WriteLine("\n--- RELATÓRIOS (EF) ---");
        Console.WriteLine("1) Top produtos vendidos");
        Console.WriteLine("2) Faturamento por categoria");
        Console.WriteLine("3) Vendas mensais");
        Console.WriteLine("4) Análise de clientes");
        Console.WriteLine("0) Voltar");
        Console.Write("Opção: ");
        var op = Console.ReadLine();
        switch (op)
        {
            case "1": EfService.RelatorioTopProdutos(); Pausa(); break;
            case "2": EfService.RelatorioFaturamentoPorCategoria(); Pausa(); break;
            case "3": EfService.RelatorioVendasMensais(); Pausa(); break;
            case "4": EfService.AnaliseClientes(); Pausa(); break;
        }
    }

    private static void MenuRelatoriosAdo()
    {
        Console.WriteLine("\n--- RELATÓRIOS (ADO.NET) ---");
        Console.WriteLine("1) Top 5 produtos vendidos");
        Console.WriteLine("2) Faturamento por categoria");
        Console.WriteLine("3) Pedidos com total acima de um valor");
        Console.WriteLine("0) Voltar");
        Console.Write("Opção: ");
        var op = Console.ReadLine();
        switch (op)
        {
            case "1": AdoService.Top5ProdutosMaisVendidos(); Pausa(); break;
            case "2": AdoService.FaturamentoPorCategoria(); Pausa(); break;
            case "3":
                Console.Write("Valor mínimo (ex: 200,00): ");
                decimal.TryParse(Console.ReadLine(), out var min);
                AdoService.PedidosComTotalAcima(min); Pausa();
                break;
        }
    }

    private static void Pausa()
    {
        Console.WriteLine("\nPressione qualquer tecla para continuar...");
        Console.ReadKey();
        Console.WriteLine();
    }
}