using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using System.IO;

namespace PuntoVenta.Services;

public static class DataBaseConnection
{
    private const string AppFolderName = "PuntoVenta";
    private const string DatabaseFileName = "tienda.db";

    public static string DatabaseDirectory { get; } = ResolveDatabaseDirectory();
    public static string DatabasePath { get; } = Path.Combine(DatabaseDirectory, DatabaseFileName);
    public static string ConnectionString { get; } = new SqliteConnectionStringBuilder
    {
        DataSource = DatabasePath,
        Mode = SqliteOpenMode.ReadWriteCreate
    }.ToString();

    private static readonly string[] ProductTables =
    {
        "camaras_carro",
        "camaras_motocicleta",
        "camaras_bicicleta",
        "llantas_motocicleta",
        "llantas_carro",
        "llantas_bicicleta",
        "aceites_motocicleta",
        "liquidos_frenos",
        "lubricantes_multiproposito",
        "balatas",
        "cadenas",
        "bujias",
        "baleros"
    };

    private static string ResolveDatabaseDirectory()
    {
        string baseDir;

        if (OperatingSystem.IsWindows())
        {
            baseDir = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        }
        else if (OperatingSystem.IsLinux())
        {
            string? xdgDataHome = Environment.GetEnvironmentVariable("XDG_DATA_HOME");
            if (!string.IsNullOrWhiteSpace(xdgDataHome) && Path.IsPathRooted(xdgDataHome))
            {
                baseDir = xdgDataHome;
            }
            else
            {
                string userHome = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
                baseDir = string.IsNullOrWhiteSpace(userHome)
                    ? Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData)
                    : Path.Combine(userHome, ".local", "share");
            }
        }
        else
        {
            baseDir = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        }

        if (string.IsNullOrWhiteSpace(baseDir))
        {
            baseDir = AppContext.BaseDirectory;
        }

        return Path.Combine(baseDir, AppFolderName);
    }

    public static void Connect()
    {
        Directory.CreateDirectory(DatabaseDirectory);
        Console.WriteLine($"Base de datos: {DatabasePath}");

        using (var myConnection = new SqliteConnection(ConnectionString))
        {
            myConnection.Open();

            using (var pragma = myConnection.CreateCommand())
            {
                pragma.CommandText = "PRAGMA foreign_keys = ON;";
                pragma.ExecuteNonQuery();
            }

            string commandSql = LoadSchemaSql();
            using (var command = myConnection.CreateCommand())
            {
                command.CommandText = commandSql;
                command.ExecuteNonQuery();
            }
            Console.WriteLine("Tabla creada correctamente");

            EnsureProductColumns(myConnection);
            EnsureDefaultAdmin(myConnection);
        }
    }

    private static string LoadSchemaSql()
    {
        const string resourceName = "PuntoVenta.Services.schema.sql";
        using var stream = typeof(DataBaseConnection).Assembly.GetManifestResourceStream(resourceName);
        if (stream != null)
        {
            using var reader = new StreamReader(stream);
            return reader.ReadToEnd();
        }

        string diskPath = Path.Combine(AppContext.BaseDirectory, "Services", "schema.sql");
        if (File.Exists(diskPath))
        {
            return File.ReadAllText(diskPath);
        }

        throw new InvalidOperationException(
            $"No se encontró el esquema de base de datos '{resourceName}' ni en '{diskPath}'.");
    }

    private static void EnsureDefaultAdmin(SqliteConnection conn)
    {
        using var countCmd = conn.CreateCommand();
        countCmd.CommandText = "SELECT COUNT(*) FROM Usuarios;";
        int count = Convert.ToInt32(countCmd.ExecuteScalar());

        if (count == 0)
        {
            using var insertCmd = conn.CreateCommand();
            insertCmd.CommandText = @"
                INSERT INTO Usuarios (nombre_usuario, contrasena, rol)
                VALUES ('admin', 'admin123', 'Admin');";
            insertCmd.ExecuteNonQuery();
        }
    }

    private static void EnsureProductColumns(SqliteConnection conn)
    {
        var requiredColumns = new (string Name, string Definition)[]
        {
            ("precio", "REAL NOT NULL DEFAULT 0"),
            ("codigo", "VARCHAR NOT NULL DEFAULT ''"),
            ("stock", "INTEGER NOT NULL DEFAULT 1"),
            ("imagen", "VARCHAR NOT NULL DEFAULT ''")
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
