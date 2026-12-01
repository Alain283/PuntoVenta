using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using PuntoVenta.Models;

namespace PuntoVenta.Services;

public static class InventarioRepository
{
    private const string ConnectionString = "Data Source=tienda.db";

    private static SqliteConnection OpenConnection()
    {
        var conn = new SqliteConnection(ConnectionString);
        conn.Open();
        using var pragma = conn.CreateCommand();
        pragma.CommandText = "PRAGMA foreign_keys = ON;";
        pragma.ExecuteNonQuery();
        return conn;
    }

    private static int InsertProducto(SqliteConnection conn, SqliteTransaction tx, string categoria, string tipoVehiculo)
    {
        using var cmd = conn.CreateCommand();
        cmd.Transaction = tx;
        cmd.CommandText = @"
            INSERT INTO productos (categoria, tipo_vehiculo)
            VALUES (@categoria, @tipo);
            SELECT last_insert_rowid();";
        cmd.Parameters.AddWithValue("@categoria", categoria);
        cmd.Parameters.AddWithValue("@tipo", tipoVehiculo);
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    private static void DeleteProductoAndOrChild(string childTable, int id, int? productoId)
    {
        using var conn = OpenConnection();
        using var tx = conn.BeginTransaction();

        if (productoId.HasValue)
        {
            using var cmd = conn.CreateCommand();
            cmd.Transaction = tx;
            cmd.CommandText = "DELETE FROM productos WHERE id = @pid;";
            cmd.Parameters.AddWithValue("@pid", productoId.Value);
            cmd.ExecuteNonQuery();
        }
        else
        {
            using var cmd = conn.CreateCommand();
            cmd.Transaction = tx;
            cmd.CommandText = $"DELETE FROM {childTable} WHERE id = @id;";
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        tx.Commit();
    }

    // ==================== LLANTAS CARRO ====================
    public static List<LlantaCarro> GetLlantasCarro()
    {
        var list = new List<LlantaCarro>();
        using var conn = OpenConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT id, producto_id, marca, tamano, capacidad_maxima, psi, precio FROM llantas_carro ORDER BY id;";
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new LlantaCarro
            {
                Id = r.GetInt32(0),
                ProductoId = r.IsDBNull(1) ? null : r.GetInt32(1),
                Marca = r.IsDBNull(2) ? "" : r.GetString(2),
                Tamano = r.IsDBNull(3) ? "" : r.GetString(3),
                CapacidadMaxima = r.IsDBNull(4) ? "" : r.GetString(4),
                Psi = r.IsDBNull(5) ? 0 : r.GetInt32(5),
                Precio = r.IsDBNull(6) ? 0m : Convert.ToDecimal(r.GetDouble(6))
            });
        }
        return list;
    }

    public static void AddLlantaCarro(LlantaCarro item)
    {
        using var conn = OpenConnection();
        using var tx = conn.BeginTransaction();
        int pid = InsertProducto(conn, tx, "Llanta", "Carro");
        using var cmd = conn.CreateCommand();
        cmd.Transaction = tx;
        cmd.CommandText = @"
            INSERT INTO llantas_carro (producto_id, marca, tamano, capacidad_maxima, psi, precio)
            VALUES (@pid, @marca, @tamano, @cap, @psi, @precio);";
        cmd.Parameters.AddWithValue("@pid", pid);
        cmd.Parameters.AddWithValue("@marca", item.Marca);
        cmd.Parameters.AddWithValue("@tamano", item.Tamano);
        cmd.Parameters.AddWithValue("@cap", item.CapacidadMaxima);
        cmd.Parameters.AddWithValue("@psi", item.Psi);
        cmd.Parameters.AddWithValue("@precio", Convert.ToDouble(item.Precio));
        cmd.ExecuteNonQuery();
        tx.Commit();
    }

    public static void UpdateLlantaCarro(LlantaCarro item)
    {
        using var conn = OpenConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            UPDATE llantas_carro
            SET marca = @marca, tamano = @tamano, capacidad_maxima = @cap, psi = @psi, precio = @precio
            WHERE id = @id;";
        cmd.Parameters.AddWithValue("@marca", item.Marca);
        cmd.Parameters.AddWithValue("@tamano", item.Tamano);
        cmd.Parameters.AddWithValue("@cap", item.CapacidadMaxima);
        cmd.Parameters.AddWithValue("@psi", item.Psi);
        cmd.Parameters.AddWithValue("@precio", Convert.ToDouble(item.Precio));
        cmd.Parameters.AddWithValue("@id", item.Id);
        cmd.ExecuteNonQuery();
    }

    public static void DeleteLlantaCarro(LlantaCarro item) =>
        DeleteProductoAndOrChild("llantas_carro", item.Id, item.ProductoId);

    // ==================== LLANTAS MOTOCICLETA ====================
    public static List<LlantaMoto> GetLlantasMoto()
    {
        var list = new List<LlantaMoto>();
        using var conn = OpenConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT id, producto_id, marca, tamano, numero_capas, modelo, precio FROM llantas_motocicleta ORDER BY id;";
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new LlantaMoto
            {
                Id = r.GetInt32(0),
                ProductoId = r.IsDBNull(1) ? null : r.GetInt32(1),
                Marca = r.IsDBNull(2) ? "" : r.GetString(2),
                Tamano = r.IsDBNull(3) ? "" : r.GetString(3),
                NumeroCapas = r.IsDBNull(4) ? "" : r.GetString(4),
                Modelo = r.IsDBNull(5) ? "" : r.GetString(5),
                Precio = r.IsDBNull(6) ? 0m : Convert.ToDecimal(r.GetDouble(6))
            });
        }
        return list;
    }

    public static void AddLlantaMoto(LlantaMoto item)
    {
        using var conn = OpenConnection();
        using var tx = conn.BeginTransaction();
        int pid = InsertProducto(conn, tx, "Llanta", "Motocicleta");
        using var cmd = conn.CreateCommand();
        cmd.Transaction = tx;
        cmd.CommandText = @"
            INSERT INTO llantas_motocicleta (producto_id, marca, tamano, numero_capas, modelo, precio)
            VALUES (@pid, @marca, @tamano, @capas, @modelo, @precio);";
        cmd.Parameters.AddWithValue("@pid", pid);
        cmd.Parameters.AddWithValue("@marca", item.Marca);
        cmd.Parameters.AddWithValue("@tamano", item.Tamano);
        cmd.Parameters.AddWithValue("@capas", item.NumeroCapas);
        cmd.Parameters.AddWithValue("@modelo", item.Modelo);
        cmd.Parameters.AddWithValue("@precio", Convert.ToDouble(item.Precio));
        cmd.ExecuteNonQuery();
        tx.Commit();
    }

    public static void UpdateLlantaMoto(LlantaMoto item)
    {
        using var conn = OpenConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            UPDATE llantas_motocicleta
            SET marca = @marca, tamano = @tamano, numero_capas = @capas, modelo = @modelo, precio = @precio
            WHERE id = @id;";
        cmd.Parameters.AddWithValue("@marca", item.Marca);
        cmd.Parameters.AddWithValue("@tamano", item.Tamano);
        cmd.Parameters.AddWithValue("@capas", item.NumeroCapas);
        cmd.Parameters.AddWithValue("@modelo", item.Modelo);
        cmd.Parameters.AddWithValue("@precio", Convert.ToDouble(item.Precio));
        cmd.Parameters.AddWithValue("@id", item.Id);
        cmd.ExecuteNonQuery();
    }

    public static void DeleteLlantaMoto(LlantaMoto item) =>
        DeleteProductoAndOrChild("llantas_motocicleta", item.Id, item.ProductoId);

    // ==================== LLANTAS BICICLETA ====================
    public static List<LlantaBici> GetLlantasBici()
    {
        var list = new List<LlantaBici>();
        using var conn = OpenConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT id, producto_id, marca, tipo, medida, precio FROM llantas_bicicleta ORDER BY id;";
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new LlantaBici
            {
                Id = r.GetInt32(0),
                ProductoId = r.IsDBNull(1) ? null : r.GetInt32(1),
                Marca = r.IsDBNull(2) ? "" : r.GetString(2),
                Tipo = r.IsDBNull(3) ? "Circular" : r.GetString(3),
                Medida = r.IsDBNull(4) ? "" : r.GetString(4),
                Precio = r.IsDBNull(5) ? 0m : Convert.ToDecimal(r.GetDouble(5))
            });
        }
        return list;
    }

    public static void AddLlantaBici(LlantaBici item)
    {
        using var conn = OpenConnection();
        using var tx = conn.BeginTransaction();
        int pid = InsertProducto(conn, tx, "Llanta", "Bicicleta");
        using var cmd = conn.CreateCommand();
        cmd.Transaction = tx;
        cmd.CommandText = @"
            INSERT INTO llantas_bicicleta (producto_id, marca, tipo, medida, precio)
            VALUES (@pid, @marca, @tipo, @medida, @precio);";
        cmd.Parameters.AddWithValue("@pid", pid);
        cmd.Parameters.AddWithValue("@marca", item.Marca);
        cmd.Parameters.AddWithValue("@tipo", item.Tipo);
        cmd.Parameters.AddWithValue("@medida", item.Medida);
        cmd.Parameters.AddWithValue("@precio", Convert.ToDouble(item.Precio));
        cmd.ExecuteNonQuery();
        tx.Commit();
    }

    public static void UpdateLlantaBici(LlantaBici item)
    {
        using var conn = OpenConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            UPDATE llantas_bicicleta
            SET marca = @marca, tipo = @tipo, medida = @medida, precio = @precio
            WHERE id = @id;";
        cmd.Parameters.AddWithValue("@marca", item.Marca);
        cmd.Parameters.AddWithValue("@tipo", item.Tipo);
        cmd.Parameters.AddWithValue("@medida", item.Medida);
        cmd.Parameters.AddWithValue("@precio", Convert.ToDouble(item.Precio));
        cmd.Parameters.AddWithValue("@id", item.Id);
        cmd.ExecuteNonQuery();
    }

    public static void DeleteLlantaBici(LlantaBici item) =>
        DeleteProductoAndOrChild("llantas_bicicleta", item.Id, item.ProductoId);

    // ==================== CAMARAS MOTOCICLETA ====================
    public static List<CamaraMoto> GetCamarasMoto()
    {
        var list = new List<CamaraMoto>();
        using var conn = OpenConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT id, producto_id, marca, tamano, precio FROM camaras_motocicleta ORDER BY id;";
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new CamaraMoto
            {
                Id = r.GetInt32(0),
                ProductoId = r.IsDBNull(1) ? null : r.GetInt32(1),
                Marca = r.IsDBNull(2) ? "" : r.GetString(2),
                Tamano = r.IsDBNull(3) ? "" : r.GetString(3),
                Precio = r.IsDBNull(4) ? 0m : Convert.ToDecimal(r.GetDouble(4))
            });
        }
        return list;
    }

    public static void AddCamaraMoto(CamaraMoto item)
    {
        using var conn = OpenConnection();
        using var tx = conn.BeginTransaction();
        int pid = InsertProducto(conn, tx, "Camara", "Motocicleta");
        using var cmd = conn.CreateCommand();
        cmd.Transaction = tx;
        cmd.CommandText = @"
            INSERT INTO camaras_motocicleta (producto_id, marca, tamano, precio)
            VALUES (@pid, @marca, @tamano, @precio);";
        cmd.Parameters.AddWithValue("@pid", pid);
        cmd.Parameters.AddWithValue("@marca", item.Marca);
        cmd.Parameters.AddWithValue("@tamano", item.Tamano);
        cmd.Parameters.AddWithValue("@precio", Convert.ToDouble(item.Precio));
        cmd.ExecuteNonQuery();
        tx.Commit();
    }

    public static void UpdateCamaraMoto(CamaraMoto item)
    {
        using var conn = OpenConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            UPDATE camaras_motocicleta
            SET marca = @marca, tamano = @tamano, precio = @precio
            WHERE id = @id;";
        cmd.Parameters.AddWithValue("@marca", item.Marca);
        cmd.Parameters.AddWithValue("@tamano", item.Tamano);
        cmd.Parameters.AddWithValue("@precio", Convert.ToDouble(item.Precio));
        cmd.Parameters.AddWithValue("@id", item.Id);
        cmd.ExecuteNonQuery();
    }

    public static void DeleteCamaraMoto(CamaraMoto item) =>
        DeleteProductoAndOrChild("camaras_motocicleta", item.Id, item.ProductoId);

    // ==================== CAMARAS BICICLETA ====================
    public static List<CamaraBici> GetCamarasBici()
    {
        var list = new List<CamaraBici>();
        using var conn = OpenConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT id, producto_id, marca, tamano, precio FROM camaras_bicicleta ORDER BY id;";
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new CamaraBici
            {
                Id = r.GetInt32(0),
                ProductoId = r.IsDBNull(1) ? null : r.GetInt32(1),
                Marca = r.IsDBNull(2) ? "" : r.GetString(2),
                Tamano = r.IsDBNull(3) ? "" : r.GetString(3),
                Precio = r.IsDBNull(4) ? 0m : Convert.ToDecimal(r.GetDouble(4))
            });
        }
        return list;
    }

    public static void AddCamaraBici(CamaraBici item)
    {
        using var conn = OpenConnection();
        using var tx = conn.BeginTransaction();
        int pid = InsertProducto(conn, tx, "Camara", "Bicicleta");
        using var cmd = conn.CreateCommand();
        cmd.Transaction = tx;
        cmd.CommandText = @"
            INSERT INTO camaras_bicicleta (producto_id, marca, tamano, precio)
            VALUES (@pid, @marca, @tamano, @precio);";
        cmd.Parameters.AddWithValue("@pid", pid);
        cmd.Parameters.AddWithValue("@marca", item.Marca);
        cmd.Parameters.AddWithValue("@tamano", item.Tamano);
        cmd.Parameters.AddWithValue("@precio", Convert.ToDouble(item.Precio));
        cmd.ExecuteNonQuery();
        tx.Commit();
    }

    public static void UpdateCamaraBici(CamaraBici item)
    {
        using var conn = OpenConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            UPDATE camaras_bicicleta
            SET marca = @marca, tamano = @tamano, precio = @precio
            WHERE id = @id;";
        cmd.Parameters.AddWithValue("@marca", item.Marca);
        cmd.Parameters.AddWithValue("@tamano", item.Tamano);
        cmd.Parameters.AddWithValue("@precio", Convert.ToDouble(item.Precio));
        cmd.Parameters.AddWithValue("@id", item.Id);
        cmd.ExecuteNonQuery();
    }

    public static void DeleteCamaraBici(CamaraBici item) =>
        DeleteProductoAndOrChild("camaras_bicicleta", item.Id, item.ProductoId);

    // ==================== USUARIOS ====================
    public static List<Usuario> GetUsuarios()
    {
        var list = new List<Usuario>();
        using var conn = OpenConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT id, nombre_usuario, contrasena, rol FROM Usuarios ORDER BY id;";
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new Usuario
            {
                Id = r.GetInt32(0),
                NombreUsuario = r.GetString(1),
                Contrasena = r.GetString(2),
                Rol = r.GetString(3)
            });
        }
        return list;
    }

    public static void AddUsuario(Usuario item)
    {
        using var conn = OpenConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            INSERT INTO Usuarios (nombre_usuario, contrasena, rol)
            VALUES (@nombre, @pass, @rol);";
        cmd.Parameters.AddWithValue("@nombre", item.NombreUsuario);
        cmd.Parameters.AddWithValue("@pass", item.Contrasena);
        cmd.Parameters.AddWithValue("@rol", item.Rol);
        cmd.ExecuteNonQuery();
    }

    public static void UpdateUsuario(Usuario item)
    {
        using var conn = OpenConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            UPDATE Usuarios
            SET nombre_usuario = @nombre, contrasena = @pass, rol = @rol
            WHERE id = @id;";
        cmd.Parameters.AddWithValue("@nombre", item.NombreUsuario);
        cmd.Parameters.AddWithValue("@pass", item.Contrasena);
        cmd.Parameters.AddWithValue("@rol", item.Rol);
        cmd.Parameters.AddWithValue("@id", item.Id);
        cmd.ExecuteNonQuery();
    }

    public static void DeleteUsuario(Usuario item)
    {
        using var conn = OpenConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "DELETE FROM Usuarios WHERE id = @id;";
        cmd.Parameters.AddWithValue("@id", item.Id);
        cmd.ExecuteNonQuery();
    }

    // ==================== DASHBOARD ====================
    public static DashboardSummary GetDashboardSummary()
    {
        using var conn = OpenConnection();
        int Count(string table)
        {
            using var cmd = conn.CreateCommand();
            cmd.CommandText = $"SELECT COUNT(*) FROM {table};";
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        return new DashboardSummary
        {
            TotalProductos = Count("productos"),
            LlantasCarro = Count("llantas_carro"),
            LlantasMoto = Count("llantas_motocicleta"),
            LlantasBici = Count("llantas_bicicleta"),
            CamarasMoto = Count("camaras_motocicleta"),
            CamarasBici = Count("camaras_bicicleta"),
            Usuarios = Count("Usuarios")
        };
    }
}
