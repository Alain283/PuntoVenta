using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using PuntoVenta.Models;

namespace PuntoVenta.Services;

public static class UserSession
{
    public static Usuario? CurrentUser { get; private set; }
    public static bool IsAdmin => string.Equals(CurrentUser?.Rol, "Admin", System.StringComparison.OrdinalIgnoreCase);

    public static void SetCurrentUser(Usuario user) => CurrentUser = user;
    public static void Clear() => CurrentUser = null;
}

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

    public static Usuario? AuthenticateUser(string nombreUsuario, string password)
    {
        if (string.IsNullOrWhiteSpace(nombreUsuario) || string.IsNullOrEmpty(password))
            return null;

        using var myConnection = new SqliteConnection("Data Source=tienda.db");
        myConnection.Open();

        using var command = myConnection.CreateCommand();
        command.CommandText = @"
            SELECT id, nombre_usuario, contrasena, rol
            FROM Usuarios
            WHERE nombre_usuario = @usuario AND contrasena = @pass
            LIMIT 1;";
        command.Parameters.AddWithValue("@usuario", nombreUsuario);
        command.Parameters.AddWithValue("@pass", password);

        using var reader = command.ExecuteReader();
        if (reader.Read())
        {
            return new Usuario
            {
                Id = reader.GetInt32(0),
                NombreUsuario = reader.GetString(1),
                Contrasena = reader.GetString(2),
                Rol = reader.GetString(3)
            };
        }
        return null;
    }

    public static bool VerifyUserPassword(string nombreUsuario, string password) =>
        AuthenticateUser(nombreUsuario, password) != null;

    public static bool VerifyAdminPassword(string? password)
    {
        if (string.IsNullOrEmpty(password)) return false;

        using var myConnection = new SqliteConnection("Data Source=tienda.db");
        myConnection.Open();

        using var command = myConnection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM Usuarios WHERE rol = 'Admin' AND contrasena = @pass;";
        command.Parameters.AddWithValue("@pass", password);
        return System.Convert.ToInt32(command.ExecuteScalar()) > 0;
    }
}