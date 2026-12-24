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

    // ==================== ACEITES MOTOCICLETA ====================
    public static List<AceiteMoto> GetAceitesMoto()
    {
        var list = new List<AceiteMoto>();
        using var conn = OpenConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT id, producto_id, codigo, marca, contenido_ml, tiempos, precio, stock, imagen FROM aceites_motocicleta ORDER BY id;";
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new AceiteMoto
            {
                Id = r.GetInt32(0),
                ProductoId = r.IsDBNull(1) ? null : r.GetInt32(1),
                Codigo = r.IsDBNull(2) ? "" : r.GetString(2),
                Marca = r.IsDBNull(3) ? "" : r.GetString(3),
                ContenidoMl = r.IsDBNull(4) ? 0 : r.GetInt32(4),
                Tiempos = r.IsDBNull(5) ? (byte)4 : Convert.ToByte(r.GetInt32(5)),
                Precio = r.IsDBNull(6) ? 0m : Convert.ToDecimal(r.GetDouble(6)),
                Stock = r.IsDBNull(7) ? 1 : r.GetInt32(7),
                Imagen = r.IsDBNull(8) ? "" : r.GetString(8)
            });
        }
        return list;
    }

    public static void AddAceiteMoto(AceiteMoto item)
    {
        using var conn = OpenConnection();
        using var tx = conn.BeginTransaction();
        int pid = InsertProducto(conn, tx, "Aceite", "Motocicleta");
        using var cmd = conn.CreateCommand();
        cmd.Transaction = tx;
        cmd.CommandText = @"
            INSERT INTO aceites_motocicleta (producto_id, codigo, marca, contenido_ml, tiempos, precio, stock, imagen)
            VALUES (@pid, @codigo, @marca, @contenido, @tiempos, @precio, @stock, @imagen);";
        cmd.Parameters.AddWithValue("@pid", pid);
        cmd.Parameters.AddWithValue("@codigo", item.Codigo);
        cmd.Parameters.AddWithValue("@marca", item.Marca);
        cmd.Parameters.AddWithValue("@contenido", item.ContenidoMl);
        cmd.Parameters.AddWithValue("@tiempos", (int)item.Tiempos);
        cmd.Parameters.AddWithValue("@precio", Convert.ToDouble(item.Precio));
        cmd.Parameters.AddWithValue("@stock", item.Stock);
        cmd.Parameters.AddWithValue("@imagen", item.Imagen);
        cmd.ExecuteNonQuery();
        tx.Commit();
        NotifyInventoryChanged();
    }

    public static void UpdateAceiteMoto(AceiteMoto item)
    {
        using var conn = OpenConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            UPDATE aceites_motocicleta
            SET codigo = @codigo, marca = @marca, contenido_ml = @contenido, tiempos = @tiempos, precio = @precio, stock = @stock, imagen = @imagen
            WHERE id = @id;";
        cmd.Parameters.AddWithValue("@codigo", item.Codigo);
        cmd.Parameters.AddWithValue("@marca", item.Marca);
        cmd.Parameters.AddWithValue("@contenido", item.ContenidoMl);
        cmd.Parameters.AddWithValue("@tiempos", (int)item.Tiempos);
        cmd.Parameters.AddWithValue("@precio", Convert.ToDouble(item.Precio));
        cmd.Parameters.AddWithValue("@stock", item.Stock);
        cmd.Parameters.AddWithValue("@imagen", item.Imagen);
        cmd.Parameters.AddWithValue("@id", item.Id);
        cmd.ExecuteNonQuery();
        NotifyInventoryChanged();
    }

    public static void DeleteAceiteMoto(AceiteMoto item) =>
        DeleteProductoAndOrChild("aceites_motocicleta", item.Id, item.ProductoId);

    // ==================== LIQUIDOS PARA FRENOS ====================
    public static List<LiquidoFrenos> GetLiquidosFrenos()
    {
        var list = new List<LiquidoFrenos>();
        using var conn = OpenConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT id, producto_id, codigo, marca, contenido_ml, precio, stock, imagen FROM liquidos_frenos ORDER BY id;";
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new LiquidoFrenos
            {
                Id = r.GetInt32(0),
                ProductoId = r.IsDBNull(1) ? null : r.GetInt32(1),
                Codigo = r.IsDBNull(2) ? "" : r.GetString(2),
                Marca = r.IsDBNull(3) ? "" : r.GetString(3),
                ContenidoMl = r.IsDBNull(4) ? 0 : r.GetInt32(4),
                Precio = r.IsDBNull(5) ? 0m : Convert.ToDecimal(r.GetDouble(5)),
                Stock = r.IsDBNull(6) ? 1 : r.GetInt32(6),
                Imagen = r.IsDBNull(7) ? "" : r.GetString(7)
            });
        }
        return list;
    }

    public static void AddLiquidoFrenos(LiquidoFrenos item)
    {
        using var conn = OpenConnection();
        using var tx = conn.BeginTransaction();
        int pid = InsertProducto(conn, tx, "LiquidoFrenos", "General");
        using var cmd = conn.CreateCommand();
        cmd.Transaction = tx;
        cmd.CommandText = @"
            INSERT INTO liquidos_frenos (producto_id, codigo, marca, contenido_ml, precio, stock, imagen)
            VALUES (@pid, @codigo, @marca, @contenido, @precio, @stock, @imagen);";
        cmd.Parameters.AddWithValue("@pid", pid);
        cmd.Parameters.AddWithValue("@codigo", item.Codigo);
        cmd.Parameters.AddWithValue("@marca", item.Marca);
        cmd.Parameters.AddWithValue("@contenido", item.ContenidoMl);
        cmd.Parameters.AddWithValue("@precio", Convert.ToDouble(item.Precio));
        cmd.Parameters.AddWithValue("@stock", item.Stock);
        cmd.Parameters.AddWithValue("@imagen", item.Imagen);
        cmd.ExecuteNonQuery();
        tx.Commit();
        NotifyInventoryChanged();
    }

    public static void UpdateLiquidoFrenos(LiquidoFrenos item)
    {
        using var conn = OpenConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            UPDATE liquidos_frenos
            SET codigo = @codigo, marca = @marca, contenido_ml = @contenido, precio = @precio, stock = @stock, imagen = @imagen
            WHERE id = @id;";
        cmd.Parameters.AddWithValue("@codigo", item.Codigo);
        cmd.Parameters.AddWithValue("@marca", item.Marca);
        cmd.Parameters.AddWithValue("@contenido", item.ContenidoMl);
        cmd.Parameters.AddWithValue("@precio", Convert.ToDouble(item.Precio));
        cmd.Parameters.AddWithValue("@stock", item.Stock);
        cmd.Parameters.AddWithValue("@imagen", item.Imagen);
        cmd.Parameters.AddWithValue("@id", item.Id);
        cmd.ExecuteNonQuery();
        NotifyInventoryChanged();
    }

    public static void DeleteLiquidoFrenos(LiquidoFrenos item) =>
        DeleteProductoAndOrChild("liquidos_frenos", item.Id, item.ProductoId);

    // ==================== LUBRICANTES MULTIPROPOSITO ====================
    public static List<LubricanteMultiproposito> GetLubricantesMultiproposito()
    {
        var list = new List<LubricanteMultiproposito>();
        using var conn = OpenConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT id, producto_id, codigo, nombre, contenido_ml, precio, stock, imagen FROM lubricantes_multiproposito ORDER BY id;";
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new LubricanteMultiproposito
            {
                Id = r.GetInt32(0),
                ProductoId = r.IsDBNull(1) ? null : r.GetInt32(1),
                Codigo = r.IsDBNull(2) ? "" : r.GetString(2),
                Nombre = r.IsDBNull(3) ? "" : r.GetString(3),
                ContenidoMl = r.IsDBNull(4) ? 0 : r.GetInt32(4),
                Precio = r.IsDBNull(5) ? 0m : Convert.ToDecimal(r.GetDouble(5)),
                Stock = r.IsDBNull(6) ? 1 : r.GetInt32(6),
                Imagen = r.IsDBNull(7) ? "" : r.GetString(7)
            });
        }
        return list;
    }

    public static void AddLubricanteMultiproposito(LubricanteMultiproposito item)
    {
        using var conn = OpenConnection();
        using var tx = conn.BeginTransaction();
        int pid = InsertProducto(conn, tx, "LubricanteMultiproposito", "General");
        using var cmd = conn.CreateCommand();
        cmd.Transaction = tx;
        cmd.CommandText = @"
            INSERT INTO lubricantes_multiproposito (producto_id, codigo, nombre, contenido_ml, precio, stock, imagen)
            VALUES (@pid, @codigo, @nombre, @contenido, @precio, @stock, @imagen);";
        cmd.Parameters.AddWithValue("@pid", pid);
        cmd.Parameters.AddWithValue("@codigo", item.Codigo);
        cmd.Parameters.AddWithValue("@nombre", item.Nombre);
        cmd.Parameters.AddWithValue("@contenido", item.ContenidoMl);
        cmd.Parameters.AddWithValue("@precio", Convert.ToDouble(item.Precio));
        cmd.Parameters.AddWithValue("@stock", item.Stock);
        cmd.Parameters.AddWithValue("@imagen", item.Imagen);
        cmd.ExecuteNonQuery();
        tx.Commit();
        NotifyInventoryChanged();
    }

    public static void UpdateLubricanteMultiproposito(LubricanteMultiproposito item)
    {
        using var conn = OpenConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            UPDATE lubricantes_multiproposito
            SET codigo = @codigo, nombre = @nombre, contenido_ml = @contenido, precio = @precio, stock = @stock, imagen = @imagen
            WHERE id = @id;";
        cmd.Parameters.AddWithValue("@codigo", item.Codigo);
        cmd.Parameters.AddWithValue("@nombre", item.Nombre);
        cmd.Parameters.AddWithValue("@contenido", item.ContenidoMl);
        cmd.Parameters.AddWithValue("@precio", Convert.ToDouble(item.Precio));
        cmd.Parameters.AddWithValue("@stock", item.Stock);
        cmd.Parameters.AddWithValue("@imagen", item.Imagen);
        cmd.Parameters.AddWithValue("@id", item.Id);
        cmd.ExecuteNonQuery();
        NotifyInventoryChanged();
    }

    public static void DeleteLubricanteMultiproposito(LubricanteMultiproposito item) =>
        DeleteProductoAndOrChild("lubricantes_multiproposito", item.Id, item.ProductoId);

    // ==================== BALATAS ====================
    public static List<Balata> GetBalatas()
    {
        var list = new List<Balata>();
        using var conn = OpenConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT id, producto_id, codigo, marca, numero, modelo, tipo, precio, stock, imagen FROM balatas ORDER BY id;";
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new Balata
            {
                Id = r.GetInt32(0),
                ProductoId = r.IsDBNull(1) ? null : r.GetInt32(1),
                Codigo = r.IsDBNull(2) ? "" : r.GetString(2),
                Marca = r.IsDBNull(3) ? "" : r.GetString(3),
                Numero = r.IsDBNull(4) ? "" : r.GetString(4),
                Modelo = r.IsDBNull(5) ? "" : r.GetString(5),
                Tipo = r.IsDBNull(6) ? "Liso" : r.GetString(6),
                Precio = r.IsDBNull(7) ? 0m : Convert.ToDecimal(r.GetDouble(7)),
                Stock = r.IsDBNull(8) ? 1 : r.GetInt32(8),
                Imagen = r.IsDBNull(9) ? "" : r.GetString(9)
            });
        }
        return list;
    }

    public static void AddBalata(Balata item)
    {
        using var conn = OpenConnection();
        using var tx = conn.BeginTransaction();
        int pid = InsertProducto(conn, tx, "Balata", "General");
        using var cmd = conn.CreateCommand();
        cmd.Transaction = tx;
        cmd.CommandText = @"
            INSERT INTO balatas (producto_id, codigo, marca, numero, modelo, tipo, precio, stock, imagen)
            VALUES (@pid, @codigo, @marca, @numero, @modelo, @tipo, @precio, @stock, @imagen);";
        cmd.Parameters.AddWithValue("@pid", pid);
        cmd.Parameters.AddWithValue("@codigo", item.Codigo);
        cmd.Parameters.AddWithValue("@marca", item.Marca);
        cmd.Parameters.AddWithValue("@numero", item.Numero);
        cmd.Parameters.AddWithValue("@modelo", item.Modelo);
        cmd.Parameters.AddWithValue("@tipo", item.Tipo);
        cmd.Parameters.AddWithValue("@precio", Convert.ToDouble(item.Precio));
        cmd.Parameters.AddWithValue("@stock", item.Stock);
        cmd.Parameters.AddWithValue("@imagen", item.Imagen);
        cmd.ExecuteNonQuery();
        tx.Commit();
        NotifyInventoryChanged();
    }

    public static void UpdateBalata(Balata item)
    {
        using var conn = OpenConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            UPDATE balatas
            SET codigo = @codigo, marca = @marca, numero = @numero, modelo = @modelo, tipo = @tipo, precio = @precio, stock = @stock, imagen = @imagen
            WHERE id = @id;";
        cmd.Parameters.AddWithValue("@codigo", item.Codigo);
        cmd.Parameters.AddWithValue("@marca", item.Marca);
        cmd.Parameters.AddWithValue("@numero", item.Numero);
        cmd.Parameters.AddWithValue("@modelo", item.Modelo);
        cmd.Parameters.AddWithValue("@tipo", item.Tipo);
        cmd.Parameters.AddWithValue("@precio", Convert.ToDouble(item.Precio));
        cmd.Parameters.AddWithValue("@stock", item.Stock);
        cmd.Parameters.AddWithValue("@imagen", item.Imagen);
        cmd.Parameters.AddWithValue("@id", item.Id);
        cmd.ExecuteNonQuery();
        NotifyInventoryChanged();
    }

    public static void DeleteBalata(Balata item) =>
        DeleteProductoAndOrChild("balatas", item.Id, item.ProductoId);

    // ==================== CADENAS ====================
    public static List<Cadena> GetCadenas()
    {
        var list = new List<Cadena>();
        using var conn = OpenConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT id, producto_id, codigo, marca, numero, dientes, precio, stock, imagen FROM cadenas ORDER BY id;";
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new Cadena
            {
                Id = r.GetInt32(0),
                ProductoId = r.IsDBNull(1) ? null : r.GetInt32(1),
                Codigo = r.IsDBNull(2) ? "" : r.GetString(2),
                Marca = r.IsDBNull(3) ? "" : r.GetString(3),
                Numero = r.IsDBNull(4) ? "" : r.GetString(4),
                Dientes = r.IsDBNull(5) ? "" : r.GetString(5),
                Precio = r.IsDBNull(6) ? 0m : Convert.ToDecimal(r.GetDouble(6)),
                Stock = r.IsDBNull(7) ? 1 : r.GetInt32(7),
                Imagen = r.IsDBNull(8) ? "" : r.GetString(8)
            });
        }
        return list;
    }

    public static void AddCadena(Cadena item)
    {
        using var conn = OpenConnection();
        using var tx = conn.BeginTransaction();
        int pid = InsertProducto(conn, tx, "Cadena", "General");
        using var cmd = conn.CreateCommand();
        cmd.Transaction = tx;
        cmd.CommandText = @"
            INSERT INTO cadenas (producto_id, codigo, marca, numero, dientes, precio, stock, imagen)
            VALUES (@pid, @codigo, @marca, @numero, @dientes, @precio, @stock, @imagen);";
        cmd.Parameters.AddWithValue("@pid", pid);
        cmd.Parameters.AddWithValue("@codigo", item.Codigo);
        cmd.Parameters.AddWithValue("@marca", item.Marca);
        cmd.Parameters.AddWithValue("@numero", item.Numero);
        cmd.Parameters.AddWithValue("@dientes", item.Dientes);
        cmd.Parameters.AddWithValue("@precio", Convert.ToDouble(item.Precio));
        cmd.Parameters.AddWithValue("@stock", item.Stock);
        cmd.Parameters.AddWithValue("@imagen", item.Imagen);
        cmd.ExecuteNonQuery();
        tx.Commit();
        NotifyInventoryChanged();
    }

    public static void UpdateCadena(Cadena item)
    {
        using var conn = OpenConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            UPDATE cadenas
            SET codigo = @codigo, marca = @marca, numero = @numero, dientes = @dientes, precio = @precio, stock = @stock, imagen = @imagen
            WHERE id = @id;";
        cmd.Parameters.AddWithValue("@codigo", item.Codigo);
        cmd.Parameters.AddWithValue("@marca", item.Marca);
        cmd.Parameters.AddWithValue("@numero", item.Numero);
        cmd.Parameters.AddWithValue("@dientes", item.Dientes);
        cmd.Parameters.AddWithValue("@precio", Convert.ToDouble(item.Precio));
        cmd.Parameters.AddWithValue("@stock", item.Stock);
        cmd.Parameters.AddWithValue("@imagen", item.Imagen);
        cmd.Parameters.AddWithValue("@id", item.Id);
        cmd.ExecuteNonQuery();
        NotifyInventoryChanged();
    }

    public static void DeleteCadena(Cadena item) =>
        DeleteProductoAndOrChild("cadenas", item.Id, item.ProductoId);

    // ==================== BUJIAS ====================
    public static List<Bujia> GetBujias()
    {
        var list = new List<Bujia>();
        using var conn = OpenConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT id, producto_id, codigo, marca, numero, precio, stock, imagen FROM bujias ORDER BY id;";
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new Bujia
            {
                Id = r.GetInt32(0),
                ProductoId = r.IsDBNull(1) ? null : r.GetInt32(1),
                Codigo = r.IsDBNull(2) ? "" : r.GetString(2),
                Marca = r.IsDBNull(3) ? "" : r.GetString(3),
                Numero = r.IsDBNull(4) ? "" : r.GetString(4),
                Precio = r.IsDBNull(5) ? 0m : Convert.ToDecimal(r.GetDouble(5)),
                Stock = r.IsDBNull(6) ? 1 : r.GetInt32(6),
                Imagen = r.IsDBNull(7) ? "" : r.GetString(7)
            });
        }
        return list;
    }

    public static void AddBujia(Bujia item)
    {
        using var conn = OpenConnection();
        using var tx = conn.BeginTransaction();
        int pid = InsertProducto(conn, tx, "Bujia", "General");
        using var cmd = conn.CreateCommand();
        cmd.Transaction = tx;
        cmd.CommandText = @"
            INSERT INTO bujias (producto_id, codigo, marca, numero, precio, stock, imagen)
            VALUES (@pid, @codigo, @marca, @numero, @precio, @stock, @imagen);";
        cmd.Parameters.AddWithValue("@pid", pid);
        cmd.Parameters.AddWithValue("@codigo", item.Codigo);
        cmd.Parameters.AddWithValue("@marca", item.Marca);
        cmd.Parameters.AddWithValue("@numero", item.Numero);
        cmd.Parameters.AddWithValue("@precio", Convert.ToDouble(item.Precio));
        cmd.Parameters.AddWithValue("@stock", item.Stock);
        cmd.Parameters.AddWithValue("@imagen", item.Imagen);
        cmd.ExecuteNonQuery();
        tx.Commit();
        NotifyInventoryChanged();
    }

    public static void UpdateBujia(Bujia item)
    {
        using var conn = OpenConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            UPDATE bujias
            SET codigo = @codigo, marca = @marca, numero = @numero, precio = @precio, stock = @stock, imagen = @imagen
            WHERE id = @id;";
        cmd.Parameters.AddWithValue("@codigo", item.Codigo);
        cmd.Parameters.AddWithValue("@marca", item.Marca);
        cmd.Parameters.AddWithValue("@numero", item.Numero);
        cmd.Parameters.AddWithValue("@precio", Convert.ToDouble(item.Precio));
        cmd.Parameters.AddWithValue("@stock", item.Stock);
        cmd.Parameters.AddWithValue("@imagen", item.Imagen);
        cmd.Parameters.AddWithValue("@id", item.Id);
        cmd.ExecuteNonQuery();
        NotifyInventoryChanged();
    }

    public static void DeleteBujia(Bujia item) =>
        DeleteProductoAndOrChild("bujias", item.Id, item.ProductoId);

    // ==================== BALEROS ====================
    public static List<Balero> GetBaleros()
    {
        var list = new List<Balero>();
        using var conn = OpenConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT id, producto_id, codigo, marca, numero, precio, stock, imagen FROM baleros ORDER BY id;";
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new Balero
            {
                Id = r.GetInt32(0),
                ProductoId = r.IsDBNull(1) ? null : r.GetInt32(1),
                Codigo = r.IsDBNull(2) ? "" : r.GetString(2),
                Marca = r.IsDBNull(3) ? "" : r.GetString(3),
                Numero = r.IsDBNull(4) ? 0 : r.GetInt32(4),
                Precio = r.IsDBNull(5) ? 0m : Convert.ToDecimal(r.GetDouble(5)),
                Stock = r.IsDBNull(6) ? 1 : r.GetInt32(6),
                Imagen = r.IsDBNull(7) ? "" : r.GetString(7)
            });
        }
        return list;
    }

    public static void AddBalero(Balero item)
    {
        using var conn = OpenConnection();
        using var tx = conn.BeginTransaction();
        int pid = InsertProducto(conn, tx, "Balero", "General");
        using var cmd = conn.CreateCommand();
        cmd.Transaction = tx;
        cmd.CommandText = @"
            INSERT INTO baleros (producto_id, codigo, marca, numero, precio, stock, imagen)
            VALUES (@pid, @codigo, @marca, @numero, @precio, @stock, @imagen);";
        cmd.Parameters.AddWithValue("@pid", pid);
        cmd.Parameters.AddWithValue("@codigo", item.Codigo);
        cmd.Parameters.AddWithValue("@marca", item.Marca);
        cmd.Parameters.AddWithValue("@numero", item.Numero);
        cmd.Parameters.AddWithValue("@precio", Convert.ToDouble(item.Precio));
        cmd.Parameters.AddWithValue("@stock", item.Stock);
        cmd.Parameters.AddWithValue("@imagen", item.Imagen);
        cmd.ExecuteNonQuery();
        tx.Commit();
        NotifyInventoryChanged();
    }

    public static void UpdateBalero(Balero item)
    {
        using var conn = OpenConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            UPDATE baleros
            SET codigo = @codigo, marca = @marca, numero = @numero, precio = @precio, stock = @stock, imagen = @imagen
            WHERE id = @id;";
        cmd.Parameters.AddWithValue("@codigo", item.Codigo);
        cmd.Parameters.AddWithValue("@marca", item.Marca);
        cmd.Parameters.AddWithValue("@numero", item.Numero);
        cmd.Parameters.AddWithValue("@precio", Convert.ToDouble(item.Precio));
        cmd.Parameters.AddWithValue("@stock", item.Stock);
        cmd.Parameters.AddWithValue("@imagen", item.Imagen);
        cmd.Parameters.AddWithValue("@id", item.Id);
        cmd.ExecuteNonQuery();
        NotifyInventoryChanged();
    }

    public static void DeleteBalero(Balero item) =>
        DeleteProductoAndOrChild("baleros", item.Id, item.ProductoId);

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
            AceitesMoto = Count("aceites_motocicleta"),
            LiquidosFrenos = Count("liquidos_frenos"),
            LubricantesMultiproposito = Count("lubricantes_multiproposito"),
            Balatas = Count("balatas"),
            Cadenas = Count("cadenas"),
            Bujias = Count("bujias"),
            Baleros = Count("baleros"),
            Usuarios = Count("Usuarios"),
            TotalVentas = Count("ventas"),
            IngresosTotales = ingresosTotales
        };
    }
}
