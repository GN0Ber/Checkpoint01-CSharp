using System;
using System.Data;
using System.Data.SQLite;

namespace CheckPoint1.Services;

public class AdoNetService
{
    private readonly string _connectionString;

    public AdoNetService()
    {
        // Usa o mesmo arquivo criado pelo EF
        _connectionString = "Data Source=loja.db;Version=3;";
    }

    private SQLiteConnection CreateConn() => new SQLiteConnection(_connectionString);

    // ========== CONSULTAS ==========
    // Top 5 produtos mais vendidos (quantidade)
    public void Top5ProdutosMaisVendidos()
    {
        Console.WriteLine("=== ADO.NET: TOP 5 PRODUTOS ===");

        const string sql = @"
            SELECT p.Id, p.Nome, SUM(i.Quantidade) AS Qtde
            FROM PedidoItens i
            JOIN Produtos p ON p.Id = i.ProdutoId
            GROUP BY p.Id, p.Nome
            ORDER BY Qtde DESC
            LIMIT 5;";

        using var conn = CreateConn();
        conn.Open();

        using var cmd = new SQLiteCommand(sql, conn);
        using var rd = cmd.ExecuteReader();

        var any = false;
        while (rd.Read())
        {
            any = true;
            int id = rd.GetInt32(0);
            string nome = rd.GetString(1);
            long qtde = rd.GetInt64(2);
            Console.WriteLine($"[{id}] {nome} -> {qtde} un.");
        }

        if (!any) Console.WriteLine("Sem dados.");
    }

    // Faturamento por categoria
    public void FaturamentoPorCategoria()
    {
        Console.WriteLine("=== ADO.NET: FATURAMENTO POR CATEGORIA ===");

        // Força numérico como double (1.0 * ...) para evitar problemas com decimal
        const string sql = @"
            SELECT c.Nome,
                   SUM(1.0 * i.Quantidade * i.PrecoUnitario - COALESCE(i.Desconto,0)) AS Total
            FROM PedidoItens i
            JOIN Produtos   p ON p.Id = i.ProdutoId
            JOIN Categorias c ON c.Id = p.CategoriaId
            GROUP BY c.Id, c.Nome
            ORDER BY Total DESC;";

        using var conn = CreateConn();
        conn.Open();

        using var cmd = new SQLiteCommand(sql, conn);
        using var rd = cmd.ExecuteReader();

        var any = false;
        while (rd.Read())
        {
            any = true;
            string categoria = rd.GetString(0);
            double total = Convert.ToDouble(rd["Total"]);
            Console.WriteLine($"{categoria}: R$ {total:0.00}");
        }

        if (!any) Console.WriteLine("Sem dados.");
    }

    // Pedidos com total acima de um valor
    public void PedidosComTotalAcima(decimal minimo)
    {
        Console.WriteLine($"=== ADO.NET: PEDIDOS >= {minimo:C} ===");

        // Não usar alias no HAVING; repetir a expressão do SUM
        const string sql = @"
            SELECT pe.Id, pe.NumeroPedido,
                   SUM(1.0 * i.Quantidade * i.PrecoUnitario - COALESCE(i.Desconto,0)) AS Total
            FROM Pedidos pe
            JOIN PedidoItens i ON i.PedidoId = pe.Id
            GROUP BY pe.Id, pe.NumeroPedido
            HAVING SUM(1.0 * i.Quantidade * i.PrecoUnitario - COALESCE(i.Desconto,0)) >= @min;";

        using var conn = CreateConn();
        conn.Open();

        using var cmd = new SQLiteCommand(sql, conn);
        cmd.Parameters.Add("@min", DbType.Double).Value = Convert.ToDouble(minimo);

        using var rd = cmd.ExecuteReader();

        var any = false;
        while (rd.Read())
        {
            any = true;
            int id = rd.GetInt32(0);
            string numero = rd.GetString(1);
            double total = Convert.ToDouble(rd["Total"]);
            Console.WriteLine($"[{id}] {numero} -> R$ {total:0.00}");
        }

        if (!any) Console.WriteLine("Nenhum pedido atende ao critério.");
    }

    // ========== UTIL ==========
    public void TestarConexao()
    {
        Console.WriteLine("=== TESTE DE CONEXÃO (SQLite) ===");
        try
        {
            using var conn = CreateConn();
            conn.Open();

            using (var cmd = new SQLiteCommand("SELECT sqlite_version();", conn))
            {
                var v = cmd.ExecuteScalar()?.ToString() ?? "desconhecida";
                Console.WriteLine($"SQLite versão: {v}");
            }

            // Qual arquivo .db está aberto?
            using (var cmd = new SQLiteCommand("PRAGMA database_list;", conn))
            using (var rd = cmd.ExecuteReader())
            {
                while (rd.Read())
                {
                    int seq = rd.GetInt32(0);
                    string name = rd.GetString(1);
                    string file = rd.GetString(2);
                    Console.WriteLine($"DB[{seq}] name={name} file={file}");
                }
            }

            // Listar tabelas
            using (var cmd = new SQLiteCommand(
                "SELECT name FROM sqlite_master WHERE type='table' ORDER BY name;", conn))
            using (var rd = cmd.ExecuteReader())
            {
                Console.WriteLine("Tabelas:");
                while (rd.Read())
                    Console.WriteLine(" - " + rd.GetString(0));
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Falha ao conectar: " + ex.Message);
        }
    }
}
