using System;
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

            EnsurePrecioColumns(myConnection);
        }
    }

    private static void EnsurePrecioColumns(SqliteConnection conn)
    {
        foreach (var table in ProductTables)
        {
            bool hasPrecio = false;
            using (var checkCmd = conn.CreateCommand())
            {
                checkCmd.CommandText = $"PRAGMA table_info({table});";
                using var reader = checkCmd.ExecuteReader();
                while (reader.Read())
                {
                    if (string.Equals(reader.GetString(1), "precio", StringComparison.OrdinalIgnoreCase))
                    {
                        hasPrecio = true;
                        break;
                    }
                }
            }

            if (!hasPrecio)
            {
                using var alterCmd = conn.CreateCommand();
                alterCmd.CommandText = $"ALTER TABLE {table} ADD COLUMN precio REAL NOT NULL DEFAULT 0;";
                alterCmd.ExecuteNonQuery();
            }
        }
    }
}
