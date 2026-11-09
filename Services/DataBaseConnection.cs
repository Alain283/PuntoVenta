using System;
using System.Diagnostics;
using Microsoft.Data.Sqlite;
using System.IO;

namespace PuntoVenta.Services;

public static class DataBaseConnection
{
    public static void Connect()
    {
        string connection = "Data Source=tienda.db";
        
        using (var myConnection = new SqliteConnection(connection))
        {
            string pathSchema = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Services", "schema.sql");
            
            myConnection.Open();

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
        }
    }
}
