using System.Collections.Generic;
using Microsoft.Data.Sqlite;
namespace PuntoVenta.Services;

public static class Obtener
{
    public static string[] Tablas()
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

public static class Authenticate
{
    public static string? Access()
    {
        string? password=null;
        
        string dbSource = "Data Source=tienda.db";

        using (var myConnection = new SqliteConnection(dbSource))
        {
            myConnection.Open();

            using (var command = myConnection.CreateCommand())
            {
                command.CommandText = "SELECT contrasena FROM Usuarios WHERE nombre_usuario = 'admin';";
                
                using var reader = command.ExecuteReader();

                if (reader.Read())
                {
                    password = reader.GetString(0);
                }
            }
        }
        return password;
    }
}