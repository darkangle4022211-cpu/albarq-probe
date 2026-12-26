using System;
using System.IO;
using Microsoft.Data.Sqlite;

class Probe
{
    static void Main()
    {
        var path = @"C:\Users\9.CO\.mavis\agents\mavis\workspace\.opencode\tmp\albarq_integration_test_962e8c33781d4f7698140f60bd075622.db";
        if (!File.Exists(path)) { Console.WriteLine("Not found: " + path); return; }
        Console.WriteLine($"Size: {new FileInfo(path).Length} bytes");
        using var conn = new SqliteConnection($"Data Source={path}");
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT id, sku, stock_qty_a, weighted_cost_a, sale_rate_a FROM items";
        using var r = cmd.ExecuteReader();
        while (r.Read())
            Console.WriteLine($"items: id={r.GetInt32(0)} sku={r.GetString(1)} qty={r.GetDouble(2)} cost={r.GetDouble(3)} rate={r.GetDouble(4)}");
    }
}
