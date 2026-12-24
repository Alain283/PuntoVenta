using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using PuntoVenta.Models;

namespace PuntoVenta.Services;

public static class InventarioRepository
{
    public static event Action? InventoryChanged;

    internal static void NotifyInventoryChanged() => InventoryChanged?.Invoke();

    private static SqliteConnection OpenConnection()
    {
        var conn = new SqliteConnection(DataBaseConnection.ConnectionString);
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
        string? imageToDelete = null;
        using var conn = OpenConnection();
        using var tx = conn.BeginTransaction();

        using (var imgCmd = conn.CreateCommand())
        {
            imgCmd.Transaction = tx;
            imgCmd.CommandText = $"SELECT imagen FROM {childTable} WHERE id = @id;";
            imgCmd.Parameters.AddWithValue("@id", id);
            imageToDelete = imgCmd.ExecuteScalar()?.ToString();
        }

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
        ImageStorageService.TryDeleteManagedImage(imageToDelete);
        NotifyInventoryChanged();
    }

    // ==================== LLANTAS CARRO ====================
    public static List<LlantaCarro> GetLlantasCarro()
    {
        var list = new List<LlantaCarro>();
        using var conn = OpenConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT id, producto_id, codigo, marca, tamano, capacidad_maxima, psi, precio, stock, imagen FROM llantas_carro ORDER BY id;";
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new LlantaCarro
            {
                Id = r.GetInt32(0),
                ProductoId = r.IsDBNull(1) ? null : r.GetInt32(1),
                Codigo = r.IsDBNull(2) ? "" : r.GetString(2),
                Marca = r.IsDBNull(3) ? "" : r.GetString(3),
                Tamano = r.IsDBNull(4) ? "" : r.GetString(4),
                CapacidadMaxima = r.IsDBNull(5) ? "" : r.GetString(5),
                Psi = r.IsDBNull(6) ? 0 : r.GetInt32(6),
                Precio = r.IsDBNull(7) ? 0m : Convert.ToDecimal(r.GetDouble(7)),
                Stock = r.IsDBNull(8) ? 1 : r.GetInt32(8),
                Imagen = r.IsDBNull(9) ? "" : r.GetString(9)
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
            INSERT INTO llantas_carro (producto_id, codigo, marca, tamano, capacidad_maxima, psi, precio, stock, imagen)
            VALUES (@pid, @codigo, @marca, @tamano, @cap, @psi, @precio, @stock, @imagen);";
        cmd.Parameters.AddWithValue("@pid", pid);
        cmd.Parameters.AddWithValue("@codigo", item.Codigo);
        cmd.Parameters.AddWithValue("@marca", item.Marca);
        cmd.Parameters.AddWithValue("@tamano", item.Tamano);
        cmd.Parameters.AddWithValue("@cap", item.CapacidadMaxima);
        cmd.Parameters.AddWithValue("@psi", item.Psi);
        cmd.Parameters.AddWithValue("@precio", Convert.ToDouble(item.Precio));
        cmd.Parameters.AddWithValue("@stock", item.Stock);
        cmd.Parameters.AddWithValue("@imagen", item.Imagen);
        cmd.ExecuteNonQuery();
        tx.Commit();
        NotifyInventoryChanged();
    }

    public static void UpdateLlantaCarro(LlantaCarro item)
    {
        using var conn = OpenConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            UPDATE llantas_carro
            SET codigo = @codigo, marca = @marca, tamano = @tamano, capacidad_maxima = @cap, psi = @psi, precio = @precio, stock = @stock, imagen = @imagen
            WHERE id = @id;";
        cmd.Parameters.AddWithValue("@codigo", item.Codigo);
        cmd.Parameters.AddWithValue("@marca", item.Marca);
        cmd.Parameters.AddWithValue("@tamano", item.Tamano);
        cmd.Parameters.AddWithValue("@cap", item.CapacidadMaxima);
        cmd.Parameters.AddWithValue("@psi", item.Psi);
        cmd.Parameters.AddWithValue("@precio", Convert.ToDouble(item.Precio));
        cmd.Parameters.AddWithValue("@stock", item.Stock);
        cmd.Parameters.AddWithValue("@imagen", item.Imagen);
        cmd.Parameters.AddWithValue("@id", item.Id);
        cmd.ExecuteNonQuery();
        NotifyInventoryChanged();
    }

    public static void DeleteLlantaCarro(LlantaCarro item) =>
        DeleteProductoAndOrChild("llantas_carro", item.Id, item.ProductoId);

    // ==================== LLANTAS MOTOCICLETA ====================
    public static List<LlantaMoto> GetLlantasMoto()
    {
        var list = new List<LlantaMoto>();
        using var conn = OpenConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT id, producto_id, codigo, marca, tamano, numero_capas, modelo, precio, stock, imagen FROM llantas_motocicleta ORDER BY id;";
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new LlantaMoto
            {
                Id = r.GetInt32(0),
                ProductoId = r.IsDBNull(1) ? null : r.GetInt32(1),
                Codigo = r.IsDBNull(2) ? "" : r.GetString(2),
                Marca = r.IsDBNull(3) ? "" : r.GetString(3),
                Tamano = r.IsDBNull(4) ? "" : r.GetString(4),
                NumeroCapas = r.IsDBNull(5) ? "" : r.GetString(5),
                Modelo = r.IsDBNull(6) ? "" : r.GetString(6),
                Precio = r.IsDBNull(7) ? 0m : Convert.ToDecimal(r.GetDouble(7)),
                Stock = r.IsDBNull(8) ? 1 : r.GetInt32(8),
                Imagen = r.IsDBNull(9) ? "" : r.GetString(9)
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
            INSERT INTO llantas_motocicleta (producto_id, codigo, marca, tamano, numero_capas, modelo, precio, stock, imagen)
            VALUES (@pid, @codigo, @marca, @tamano, @capas, @modelo, @precio, @stock, @imagen);";
        cmd.Parameters.AddWithValue("@pid", pid);
        cmd.Parameters.AddWithValue("@codigo", item.Codigo);
        cmd.Parameters.AddWithValue("@marca", item.Marca);
        cmd.Parameters.AddWithValue("@tamano", item.Tamano);
        cmd.Parameters.AddWithValue("@capas", item.NumeroCapas);
        cmd.Parameters.AddWithValue("@modelo", item.Modelo);
        cmd.Parameters.AddWithValue("@precio", Convert.ToDouble(item.Precio));
        cmd.Parameters.AddWithValue("@stock", item.Stock);
        cmd.Parameters.AddWithValue("@imagen", item.Imagen);
        cmd.ExecuteNonQuery();
        tx.Commit();
        NotifyInventoryChanged();
    }

    public static void UpdateLlantaMoto(LlantaMoto item)
    {
        using var conn = OpenConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            UPDATE llantas_motocicleta
            SET codigo = @codigo, marca = @marca, tamano = @tamano, numero_capas = @capas, modelo = @modelo, precio = @precio, stock = @stock, imagen = @imagen
            WHERE id = @id;";
        cmd.Parameters.AddWithValue("@codigo", item.Codigo);
        cmd.Parameters.AddWithValue("@marca", item.Marca);
        cmd.Parameters.AddWithValue("@tamano", item.Tamano);
        cmd.Parameters.AddWithValue("@capas", item.NumeroCapas);
        cmd.Parameters.AddWithValue("@modelo", item.Modelo);
        cmd.Parameters.AddWithValue("@precio", Convert.ToDouble(item.Precio));
        cmd.Parameters.AddWithValue("@stock", item.Stock);
        cmd.Parameters.AddWithValue("@imagen", item.Imagen);
        cmd.Parameters.AddWithValue("@id", item.Id);
        cmd.ExecuteNonQuery();
        NotifyInventoryChanged();
    }

    public static void DeleteLlantaMoto(LlantaMoto item) =>
        DeleteProductoAndOrChild("llantas_motocicleta", item.Id, item.ProductoId);

    // ==================== LLANTAS BICICLETA ====================
    public static List<LlantaBici> GetLlantasBici()
    {
        var list = new List<LlantaBici>();
        using var conn = OpenConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT id, producto_id, codigo, marca, tipo, medida, precio, stock, imagen FROM llantas_bicicleta ORDER BY id;";
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new LlantaBici
            {
                Id = r.GetInt32(0),
                ProductoId = r.IsDBNull(1) ? null : r.GetInt32(1),
                Codigo = r.IsDBNull(2) ? "" : r.GetString(2),
                Marca = r.IsDBNull(3) ? "" : r.GetString(3),
                Tipo = r.IsDBNull(4) ? "Circular" : r.GetString(4),
                Medida = r.IsDBNull(5) ? "" : r.GetString(5),
                Precio = r.IsDBNull(6) ? 0m : Convert.ToDecimal(r.GetDouble(6)),
                Stock = r.IsDBNull(7) ? 1 : r.GetInt32(7),
                Imagen = r.IsDBNull(8) ? "" : r.GetString(8)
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
            INSERT INTO llantas_bicicleta (producto_id, codigo, marca, tipo, medida, precio, stock, imagen)
            VALUES (@pid, @codigo, @marca, @tipo, @medida, @precio, @stock, @imagen);";
        cmd.Parameters.AddWithValue("@pid", pid);
        cmd.Parameters.AddWithValue("@codigo", item.Codigo);
        cmd.Parameters.AddWithValue("@marca", item.Marca);
        cmd.Parameters.AddWithValue("@tipo", item.Tipo);
        cmd.Parameters.AddWithValue("@medida", item.Medida);
        cmd.Parameters.AddWithValue("@precio", Convert.ToDouble(item.Precio));
        cmd.Parameters.AddWithValue("@stock", item.Stock);
        cmd.Parameters.AddWithValue("@imagen", item.Imagen);
        cmd.ExecuteNonQuery();
        tx.Commit();
        NotifyInventoryChanged();
    }

    public static void UpdateLlantaBici(LlantaBici item)
    {
        using var conn = OpenConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            UPDATE llantas_bicicleta
            SET codigo = @codigo, marca = @marca, tipo = @tipo, medida = @medida, precio = @precio, stock = @stock, imagen = @imagen
            WHERE id = @id;";
        cmd.Parameters.AddWithValue("@codigo", item.Codigo);
        cmd.Parameters.AddWithValue("@marca", item.Marca);
        cmd.Parameters.AddWithValue("@tipo", item.Tipo);
        cmd.Parameters.AddWithValue("@medida", item.Medida);
        cmd.Parameters.AddWithValue("@precio", Convert.ToDouble(item.Precio));
        cmd.Parameters.AddWithValue("@stock", item.Stock);
        cmd.Parameters.AddWithValue("@imagen", item.Imagen);
        cmd.Parameters.AddWithValue("@id", item.Id);
        cmd.ExecuteNonQuery();
        NotifyInventoryChanged();
    }

    public static void DeleteLlantaBici(LlantaBici item) =>
        DeleteProductoAndOrChild("llantas_bicicleta", item.Id, item.ProductoId);

    // ==================== CAMARAS CARRO ====================
    public static List<CamaraCarro> GetCamarasCarro()
    {
        var list = new List<CamaraCarro>();
        using var conn = OpenConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT id, producto_id, codigo, marca, rin, precio, stock, imagen FROM camaras_carro ORDER BY id;";
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new CamaraCarro
            {
                Id = r.GetInt32(0),
                ProductoId = r.IsDBNull(1) ? null : r.GetInt32(1),
                Codigo = r.IsDBNull(2) ? "" : r.GetString(2),
                Marca = r.IsDBNull(3) ? "" : r.GetString(3),
                Rin = r.IsDBNull(4) ? "" : r.GetString(4),
                Precio = r.IsDBNull(5) ? 0m : Convert.ToDecimal(r.GetDouble(5)),
                Stock = r.IsDBNull(6) ? 1 : r.GetInt32(6),
                Imagen = r.IsDBNull(7) ? "" : r.GetString(7)
            });
        }
        return list;
    }

    public static void AddCamaraCarro(CamaraCarro item)
    {
        using var conn = OpenConnection();
        using var tx = conn.BeginTransaction();
        int pid = InsertProducto(conn, tx, "Camara", "Carro");
        using var cmd = conn.CreateCommand();
        cmd.Transaction = tx;
        cmd.CommandText = @"
            INSERT INTO camaras_carro (producto_id, codigo, marca, rin, precio, stock, imagen)
            VALUES (@pid, @codigo, @marca, @rin, @precio, @stock, @imagen);";
        cmd.Parameters.AddWithValue("@pid", pid);
        cmd.Parameters.AddWithValue("@codigo", item.Codigo);
        cmd.Parameters.AddWithValue("@marca", item.Marca);
        cmd.Parameters.AddWithValue("@rin", item.Rin);
        cmd.Parameters.AddWithValue("@precio", Convert.ToDouble(item.Precio));
        cmd.Parameters.AddWithValue("@stock", item.Stock);
        cmd.Parameters.AddWithValue("@imagen", item.Imagen);
        cmd.ExecuteNonQuery();
        tx.Commit();
        NotifyInventoryChanged();
    }

    public static void UpdateCamaraCarro(CamaraCarro item)
    {
        using var conn = OpenConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            UPDATE camaras_carro
            SET codigo = @codigo, marca = @marca, rin = @rin, precio = @precio, stock = @stock, imagen = @imagen
            WHERE id = @id;";
        cmd.Parameters.AddWithValue("@codigo", item.Codigo);
        cmd.Parameters.AddWithValue("@marca", item.Marca);
        cmd.Parameters.AddWithValue("@rin", item.Rin);
        cmd.Parameters.AddWithValue("@precio", Convert.ToDouble(item.Precio));
        cmd.Parameters.AddWithValue("@stock", item.Stock);
        cmd.Parameters.AddWithValue("@imagen", item.Imagen);
        cmd.Parameters.AddWithValue("@id", item.Id);
        cmd.ExecuteNonQuery();
        NotifyInventoryChanged();
    }

    public static void DeleteCamaraCarro(CamaraCarro item) =>
        DeleteProductoAndOrChild("camaras_carro", item.Id, item.ProductoId);

    // ==================== CAMARAS MOTOCICLETA ====================
    public static List<CamaraMoto> GetCamarasMoto()
    {
        var list = new List<CamaraMoto>();
        using var conn = OpenConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT id, producto_id, codigo, marca, tamano, precio, stock, imagen FROM camaras_motocicleta ORDER BY id;";
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new CamaraMoto
            {
                Id = r.GetInt32(0),
                ProductoId = r.IsDBNull(1) ? null : r.GetInt32(1),
                Codigo = r.IsDBNull(2) ? "" : r.GetString(2),
                Marca = r.IsDBNull(3) ? "" : r.GetString(3),
                Tamano = r.IsDBNull(4) ? "" : r.GetString(4),
                Precio = r.IsDBNull(5) ? 0m : Convert.ToDecimal(r.GetDouble(5)),
                Stock = r.IsDBNull(6) ? 1 : r.GetInt32(6),
                Imagen = r.IsDBNull(7) ? "" : r.GetString(7)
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
            INSERT INTO camaras_motocicleta (producto_id, codigo, marca, tamano, precio, stock, imagen)
            VALUES (@pid, @codigo, @marca, @tamano, @precio, @stock, @imagen);";
        cmd.Parameters.AddWithValue("@pid", pid);
        cmd.Parameters.AddWithValue("@codigo", item.Codigo);
        cmd.Parameters.AddWithValue("@marca", item.Marca);
        cmd.Parameters.AddWithValue("@tamano", item.Tamano);
        cmd.Parameters.AddWithValue("@precio", Convert.ToDouble(item.Precio));
        cmd.Parameters.AddWithValue("@stock", item.Stock);
        cmd.Parameters.AddWithValue("@imagen", item.Imagen);
        cmd.ExecuteNonQuery();
        tx.Commit();
        NotifyInventoryChanged();
    }

    public static void UpdateCamaraMoto(CamaraMoto item)
    {
        using var conn = OpenConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            UPDATE camaras_motocicleta
            SET codigo = @codigo, marca = @marca, tamano = @tamano, precio = @precio, stock = @stock, imagen = @imagen
            WHERE id = @id;";
        cmd.Parameters.AddWithValue("@codigo", item.Codigo);
        cmd.Parameters.AddWithValue("@marca", item.Marca);
        cmd.Parameters.AddWithValue("@tamano", item.Tamano);
        cmd.Parameters.AddWithValue("@precio", Convert.ToDouble(item.Precio));
        cmd.Parameters.AddWithValue("@stock", item.Stock);
        cmd.Parameters.AddWithValue("@imagen", item.Imagen);
        cmd.Parameters.AddWithValue("@id", item.Id);
        cmd.ExecuteNonQuery();
        NotifyInventoryChanged();
    }

    public static void DeleteCamaraMoto(CamaraMoto item) =>
        DeleteProductoAndOrChild("camaras_motocicleta", item.Id, item.ProductoId);

    // ==================== CAMARAS BICICLETA ====================
    public static List<CamaraBici> GetCamarasBici()
    {
        var list = new List<CamaraBici>();
        using var conn = OpenConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT id, producto_id, codigo, marca, tamano, precio, stock, imagen FROM camaras_bicicleta ORDER BY id;";
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new CamaraBici
            {
                Id = r.GetInt32(0),
                ProductoId = r.IsDBNull(1) ? null : r.GetInt32(1),
                Codigo = r.IsDBNull(2) ? "" : r.GetString(2),
                Marca = r.IsDBNull(3) ? "" : r.GetString(3),
                Tamano = r.IsDBNull(4) ? "" : r.GetString(4),
                Precio = r.IsDBNull(5) ? 0m : Convert.ToDecimal(r.GetDouble(5)),
                Stock = r.IsDBNull(6) ? 1 : r.GetInt32(6),
                Imagen = r.IsDBNull(7) ? "" : r.GetString(7)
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
            INSERT INTO camaras_bicicleta (producto_id, codigo, marca, tamano, precio, stock, imagen)
            VALUES (@pid, @codigo, @marca, @tamano, @precio, @stock, @imagen);";
        cmd.Parameters.AddWithValue("@pid", pid);
        cmd.Parameters.AddWithValue("@codigo", item.Codigo);
        cmd.Parameters.AddWithValue("@marca", item.Marca);
        cmd.Parameters.AddWithValue("@tamano", item.Tamano);
        cmd.Parameters.AddWithValue("@precio", Convert.ToDouble(item.Precio));
        cmd.Parameters.AddWithValue("@stock", item.Stock);
        cmd.Parameters.AddWithValue("@imagen", item.Imagen);
        cmd.ExecuteNonQuery();
        tx.Commit();
        NotifyInventoryChanged();
    }

    public static void UpdateCamaraBici(CamaraBici item)
    {
        using var conn = OpenConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            UPDATE camaras_bicicleta
            SET codigo = @codigo, marca = @marca, tamano = @tamano, precio = @precio, stock = @stock, imagen = @imagen
            WHERE id = @id;";
        cmd.Parameters.AddWithValue("@codigo", item.Codigo);
        cmd.Parameters.AddWithValue("@marca", item.Marca);
        cmd.Parameters.AddWithValue("@tamano", item.Tamano);
        cmd.Parameters.AddWithValue("@precio", Convert.ToDouble(item.Precio));
        cmd.Parameters.AddWithValue("@stock", item.Stock);
        cmd.Parameters.AddWithValue("@imagen", item.Imagen);
        cmd.Parameters.AddWithValue("@id", item.Id);
        cmd.ExecuteNonQuery();
        NotifyInventoryChanged();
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

    private static int CountAdmins(SqliteConnection conn)
    {
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT COUNT(*) FROM Usuarios WHERE rol = 'Admin';";
        return Convert.ToInt32(cmd.ExecuteScalar());
    }

    private static string? GetUsuarioRol(SqliteConnection conn, int id)
    {
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT rol FROM Usuarios WHERE id = @id;";
        cmd.Parameters.AddWithValue("@id", id);
        return cmd.ExecuteScalar()?.ToString();
    }

    public static void UpdateUsuario(Usuario item)
    {
        using var conn = OpenConnection();
        string? currentRol = GetUsuarioRol(conn, item.Id);
        if (string.Equals(currentRol, "Admin", StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(item.Rol, "Admin", StringComparison.OrdinalIgnoreCase) &&
            CountAdmins(conn) <= 1)
        {
            throw new InvalidOperationException("Debe haber al menos un administrador en el sistema.");
        }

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
        NotifyInventoryChanged();
    }

    public static void DeleteUsuario(Usuario item)
    {
        using var conn = OpenConnection();
        string? currentRol = GetUsuarioRol(conn, item.Id);
        if (string.Equals(currentRol, "Admin", StringComparison.OrdinalIgnoreCase) &&
            CountAdmins(conn) <= 1)
        {
            throw new InvalidOperationException("No se puede eliminar al último administrador del sistema.");
        }

        using var cmd = conn.CreateCommand();
        cmd.CommandText = "DELETE FROM Usuarios WHERE id = @id;";
        cmd.Parameters.AddWithValue("@id", item.Id);
        cmd.ExecuteNonQuery();
        NotifyInventoryChanged();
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

        decimal ingresosTotales = 0m;
        using (var sumCmd = conn.CreateCommand())
        {
            sumCmd.CommandText = "SELECT COALESCE(SUM(total), 0) FROM ventas WHERE estado = 'Completada';";
            ingresosTotales = Convert.ToDecimal(sumCmd.ExecuteScalar());
        }

        return new DashboardSummary
        {
            TotalProductos = Count("productos"),
            LlantasCarro = Count("llantas_carro"),
            LlantasMoto = Count("llantas_motocicleta"),
            LlantasBici = Count("llantas_bicicleta"),
            CamarasCarro = Count("camaras_carro"),
            CamarasMoto = Count("camaras_motocicleta"),
            CamarasBici = Count("camaras_bicicleta"),
            Usuarios = Count("Usuarios"),
            TotalVentas = Count("ventas"),
            IngresosTotales = ingresosTotales
        };
    }
}
