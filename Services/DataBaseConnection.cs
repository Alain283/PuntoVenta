using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using System.IO;

namespace PuntoVenta.Services;

public static class DataBaseConnection
{
    private static readonly string[] ProductTables =
    {
        "camaras_motocicleta",
        "camaras_bicicleta",
        "llantas_motocicleta",
        "llantas_carro",
        "llantas_bicicleta"
    };

    public static void Connect()
    {
        string connection = "Data Source=tienda.db";
        
        using (var myConnection = new SqliteConnection(connection))
        {
            string pathSchema = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Services", "schema.sql");
            
            myConnection.Open();
            
            using (var pragma = myConnection.CreateCommand())
            {
                pragma.CommandText = "PRAGMA foreign_keys = ON;";
                pragma.ExecuteNonQuery();
            }

            if (File.Exists(pathSchema))
            {
                string commandSql = File.ReadAllText(pathSchema);

                using (var command = myConnection.CreateCommand())
                {
                    command.CommandText = commandSql;
                    command.ExecuteNonQuery();
                }
                Console.WriteLine("Tabla creada correctamente");
            }
            else
            {
                Console.WriteLine($"Schema not found at: {pathSchema}");
            }

            EnsureProductColumns(myConnection);
        }
    }

    private static void EnsureProductColumns(SqliteConnection conn)
    {
        var requiredColumns = new (string Name, string Definition)[]
        {
            ("precio", "REAL NOT NULL DEFAULT 0"),
            ("codigo", "VARCHAR NOT NULL DEFAULT ''"),
            ("stock", "INTEGER NOT NULL DEFAULT 1")
        };

        foreach (var table in ProductTables)
        {
            var existing = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            using (var checkCmd = conn.CreateCommand())
            {
                checkCmd.CommandText = $"PRAGMA table_info({table});";
                using var reader = checkCmd.ExecuteReader();
                while (reader.Read())
                {
                    existing.Add(reader.GetString(1));
                }
            }

            foreach (var (name, definition) in requiredColumns)
            {
                if (!existing.Contains(name))
                {
                    using var alterCmd = conn.CreateCommand();
                    alterCmd.CommandText = $"ALTER TABLE {table} ADD COLUMN {name} {definition};";
                    alterCmd.ExecuteNonQuery();
                }
            }
        }
    }
}
