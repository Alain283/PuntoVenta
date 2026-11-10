using System.Collections.Generic;
using Microsoft.Data.Sqlite;
namespace PuntoVenta.Services;

public static class Tablas
{
    public static string[] Obtener()
    {
        List<string> tables = new List<string>();
        
        string dbSource = "Data Source=tienda.db";

        using (var myConnection = new SqliteConnection(dbSource))
        {
            myConnection.Open();

            using (var command = myConnection.CreateCommand())
            {
                command.CommandText = "select name from sqlite_master where type='table' order by name";
                
                using var reader = command.ExecuteReader();

                while (reader.Read() )
                {
                    string name = reader.GetString(0);
                    
                    tables.Add(name);
                }
            }
        }
        return tables.ToArray();
    }
}