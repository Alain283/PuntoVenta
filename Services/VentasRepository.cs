using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Data.Sqlite;
using PuntoVenta.Models;

namespace PuntoVenta.Services;

public static class VentasRepository
{
    private static readonly HashSet<string> AllowedTables = new(StringComparer.Ordinal)
    {
        "llantas_carro",
        "llantas_motocicleta",
        "llantas_bicicleta",
        "camaras_carro",
        "camaras_motocicleta",
        "camaras_bicicleta",
        "aceites_motocicleta",
        "liquidos_frenos",
        "lubricantes_multiproposito",
        "balatas",
        "cadenas",
        "bujias",
        "baleros"
    };

    private static SqliteConnection OpenConnection()
    {
        var conn = new SqliteConnection(DataBaseConnection.ConnectionString);
        conn.Open();
        using var pragma = conn.CreateCommand();
        pragma.CommandText = "PRAGMA foreign_keys = ON;";
        pragma.ExecuteNonQuery();
        return conn;
    }

    public static List<ProductoCatalogoItem> GetCatalogoProductos()
    {
        var list = new List<ProductoCatalogoItem>();

        foreach (var item in InventarioRepository.GetLlantasCarro())
        {
            list.Add(new ProductoCatalogoItem
            {
                ProductoId = item.ProductoId,
                TablaOrigen = "llantas_carro",
                RegistroId = item.Id,
                Categoria = "Llantas Carro",
                Codigo = item.Codigo,
                Descripcion = $"Llanta Carro {item.Marca} {item.Tamano}",
                Detalle = $"Cap: {item.CapacidadMaxima} | PSI: {item.Psi}",
                Precio = item.Precio,
                Stock = item.Stock
            });
        }

        foreach (var item in InventarioRepository.GetLlantasMoto())
        {
            list.Add(new ProductoCatalogoItem
            {
                ProductoId = item.ProductoId,
                TablaOrigen = "llantas_motocicleta",
                RegistroId = item.Id,
                Categoria = "Llantas Moto",
                Codigo = item.Codigo,
                Descripcion = $"Llanta Moto {item.Marca} {item.Modelo}",
                Detalle = $"Tam: {item.Tamano} | Capas: {item.NumeroCapas}",
                Precio = item.Precio,
                Stock = item.Stock
            });
        }

        foreach (var item in InventarioRepository.GetLlantasBici())
        {
            list.Add(new ProductoCatalogoItem
            {
                ProductoId = item.ProductoId,
                TablaOrigen = "llantas_bicicleta",
                RegistroId = item.Id,
                Categoria = "Llantas Bici",
                Codigo = item.Codigo,
                Descripcion = $"Llanta Bici {item.Marca} {item.Medida}",
                Detalle = $"Tipo: {item.Tipo}",
                Precio = item.Precio,
                Stock = item.Stock
            });
        }

        foreach (var item in InventarioRepository.GetCamarasCarro())
        {
            list.Add(new ProductoCatalogoItem
            {
                ProductoId = item.ProductoId,
                TablaOrigen = "camaras_carro",
                RegistroId = item.Id,
                Categoria = "Cámaras Carro",
                Codigo = item.Codigo,
                Descripcion = $"Cámara Carro {item.Marca} {item.Rin}",
                Detalle = "Cámara para carro",
                Precio = item.Precio,
                Stock = item.Stock
            });
        }

        foreach (var item in InventarioRepository.GetCamarasMoto())
        {
            list.Add(new ProductoCatalogoItem
            {
                ProductoId = item.ProductoId,
                TablaOrigen = "camaras_motocicleta",
                RegistroId = item.Id,
                Categoria = "Cámaras Moto",
                Codigo = item.Codigo,
                Descripcion = $"Cámara Moto {item.Marca} {item.Tamano}",
                Detalle = "Cámara para motocicleta",
                Precio = item.Precio,
                Stock = item.Stock
            });
        }

        foreach (var item in InventarioRepository.GetCamarasBici())
        {
            list.Add(new ProductoCatalogoItem
            {
                ProductoId = item.ProductoId,
                TablaOrigen = "camaras_bicicleta",
                RegistroId = item.Id,
                Categoria = "Cámaras Bici",
                Codigo = item.Codigo,
                Descripcion = $"Cámara Bici {item.Marca} {item.Tamano}",
                Detalle = "Cámara para bicicleta",
                Precio = item.Precio,
                Stock = item.Stock
            });
        }

        foreach (var item in InventarioRepository.GetAceitesMoto())
        {
            list.Add(new ProductoCatalogoItem
            {
                ProductoId = item.ProductoId,
                TablaOrigen = "aceites_motocicleta",
                RegistroId = item.Id,
                Categoria = "Aceites Moto",
                Codigo = item.Codigo,
                Descripcion = $"Aceite Moto {item.Marca} {item.ContenidoMl} ml",
                Detalle = $"{item.Tiempos} tiempos",
                Precio = item.Precio,
                Stock = item.Stock
            });
        }

        foreach (var item in InventarioRepository.GetLiquidosFrenos())
        {
            list.Add(new ProductoCatalogoItem
            {
                ProductoId = item.ProductoId,
                TablaOrigen = "liquidos_frenos",
                RegistroId = item.Id,
                Categoria = "Líquidos Frenos",
                Codigo = item.Codigo,
                Descripcion = $"Líquido para Frenos {item.Marca} {item.ContenidoMl} ml",
                Detalle = "Líquido para frenos",
                Precio = item.Precio,
                Stock = item.Stock
            });
        }

        foreach (var item in InventarioRepository.GetLubricantesMultiproposito())
        {
            list.Add(new ProductoCatalogoItem
            {
                ProductoId = item.ProductoId,
                TablaOrigen = "lubricantes_multiproposito",
                RegistroId = item.Id,
                Categoria = "Lubricantes",
                Codigo = item.Codigo,
                Descripcion = $"Lubricante {item.Nombre} {item.ContenidoMl} ml",
                Detalle = "Lubricante multipropósito",
                Precio = item.Precio,
                Stock = item.Stock
            });
        }

        foreach (var item in InventarioRepository.GetBalatas())
        {
            list.Add(new ProductoCatalogoItem
            {
                ProductoId = item.ProductoId,
                TablaOrigen = "balatas",
                RegistroId = item.Id,
                Categoria = "Balatas",
                Codigo = item.Codigo,
                Descripcion = $"Balata {item.Marca} {item.Tamano}",
                Detalle = $"Tipo: {item.Tipo}",
                Precio = item.Precio,
                Stock = item.Stock
            });
        }

        foreach (var item in InventarioRepository.GetCadenas())
        {
            list.Add(new ProductoCatalogoItem
            {
                ProductoId = item.ProductoId,
                TablaOrigen = "cadenas",
                RegistroId = item.Id,
                Categoria = "Cadenas",
                Codigo = item.Codigo,
                Descripcion = $"Cadena {item.Marca} #{item.Numero}",
                Detalle = $"Dientes: {item.Dientes}",
                Precio = item.Precio,
                Stock = item.Stock
            });
        }

        foreach (var item in InventarioRepository.GetBujias())
        {
            list.Add(new ProductoCatalogoItem
            {
                ProductoId = item.ProductoId,
                TablaOrigen = "bujias",
                RegistroId = item.Id,
                Categoria = "Bujías",
                Codigo = item.Codigo,
                Descripcion = $"Bujía {item.Marca} #{item.Numero}",
                Detalle = "Bujía",
                Precio = item.Precio,
                Stock = item.Stock
            });
        }

        foreach (var item in InventarioRepository.GetBaleros())
        {
            list.Add(new ProductoCatalogoItem
            {
                ProductoId = item.ProductoId,
                TablaOrigen = "baleros",
                RegistroId = item.Id,
                Categoria = "Baleros",
                Codigo = item.Codigo,
                Descripcion = $"Balero {item.Marca} #{item.Numero}",
                Detalle = "Balero",
                Precio = item.Precio,
                Stock = item.Stock
            });
        }

        return list;
    }

    public static List<ProductoCatalogoItem> GetProductosBajoStock(int maxStock = 10)
    {
        return GetCatalogoProductos()
            .Where(p => p.Stock <= maxStock)
            .OrderBy(p => p.Stock)
            .ThenBy(p => p.Descripcion, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    public static string RegistrarVenta(Venta venta, List<DetalleVenta> detalles)
    {
        if (detalles.Count == 0)
            throw new InvalidOperationException("El carrito no contiene productos.");

        using var conn = OpenConnection();
        using var tx = conn.BeginTransaction();

        foreach (var det in detalles)
        {
            if (!AllowedTables.Contains(det.TablaOrigen))
                throw new InvalidOperationException($"Tabla de producto no válida: {det.TablaOrigen}");

            using var stockCmd = conn.CreateCommand();
            stockCmd.Transaction = tx;
            stockCmd.CommandText = $"SELECT stock FROM {det.TablaOrigen} WHERE id = @id;";
            stockCmd.Parameters.AddWithValue("@id", det.RegistroId);
            var stockObj = stockCmd.ExecuteScalar();
            if (stockObj == null || stockObj == DBNull.Value)
                throw new InvalidOperationException($"El producto '{det.Descripcion}' ya no existe en el inventario.");

            int stockActual = Convert.ToInt32(stockObj);
            if (stockActual < det.Cantidad)
                throw new InvalidOperationException($"Stock insuficiente para '{det.Descripcion}'. Disponible: {stockActual}, solicitado: {det.Cantidad}.");
        }

        using var countCmd = conn.CreateCommand();
        countCmd.Transaction = tx;
        countCmd.CommandText = "SELECT COUNT(*) + 1 FROM ventas;";
        int consecutivo = Convert.ToInt32(countCmd.ExecuteScalar());
        string folio = $"V-{DateTime.Now:yyyyMMdd}-{consecutivo:D4}";

        venta.Folio = folio;
        venta.Fecha = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

        using var ventaCmd = conn.CreateCommand();
        ventaCmd.Transaction = tx;
        ventaCmd.CommandText = @"
            INSERT INTO ventas (folio, fecha, usuario_id, metodo_pago, subtotal, descuento, total, monto_recibido, cambio, estado)
            VALUES (@folio, @fecha, @uid, @metodo, @sub, @desc, @total, @recibido, @cambio, @estado);
            SELECT last_insert_rowid();";
        ventaCmd.Parameters.AddWithValue("@folio", venta.Folio);
        ventaCmd.Parameters.AddWithValue("@fecha", venta.Fecha);
        ventaCmd.Parameters.AddWithValue("@uid", venta.UsuarioId.HasValue ? venta.UsuarioId.Value : DBNull.Value);
        ventaCmd.Parameters.AddWithValue("@metodo", venta.MetodoPago);
        ventaCmd.Parameters.AddWithValue("@sub", Convert.ToDouble(venta.Subtotal));
        ventaCmd.Parameters.AddWithValue("@desc", Convert.ToDouble(venta.Descuento));
        ventaCmd.Parameters.AddWithValue("@total", Convert.ToDouble(venta.Total));
        ventaCmd.Parameters.AddWithValue("@recibido", Convert.ToDouble(venta.MontoRecibido));
        ventaCmd.Parameters.AddWithValue("@cambio", Convert.ToDouble(venta.Cambio));
        ventaCmd.Parameters.AddWithValue("@estado", venta.Estado);

        int ventaId = Convert.ToInt32(ventaCmd.ExecuteScalar());

        foreach (var det in detalles)
        {
            using var detCmd = conn.CreateCommand();
            detCmd.Transaction = tx;
            detCmd.CommandText = @"
                INSERT INTO detalle_ventas (venta_id, producto_id, tabla_origen, registro_id, descripcion, cantidad, precio_unitario, subtotal)
                VALUES (@vid, @pid, @tabla, @rid, @desc, @cant, @pu, @sub);";
            detCmd.Parameters.AddWithValue("@vid", ventaId);
            detCmd.Parameters.AddWithValue("@pid", det.ProductoId.HasValue ? det.ProductoId.Value : DBNull.Value);
            detCmd.Parameters.AddWithValue("@tabla", det.TablaOrigen);
            detCmd.Parameters.AddWithValue("@rid", det.RegistroId);
            detCmd.Parameters.AddWithValue("@desc", det.Descripcion);
            detCmd.Parameters.AddWithValue("@cant", det.Cantidad);
            detCmd.Parameters.AddWithValue("@pu", Convert.ToDouble(det.PrecioUnitario));
            detCmd.Parameters.AddWithValue("@sub", Convert.ToDouble(det.Subtotal));
            detCmd.ExecuteNonQuery();

            using var updCmd = conn.CreateCommand();
            updCmd.Transaction = tx;
            updCmd.CommandText = $"UPDATE {det.TablaOrigen} SET stock = stock - @cant WHERE id = @id;";
            updCmd.Parameters.AddWithValue("@cant", det.Cantidad);
            updCmd.Parameters.AddWithValue("@id", det.RegistroId);
            updCmd.ExecuteNonQuery();
        }

        tx.Commit();
        InventarioRepository.NotifyInventoryChanged();
        return folio;
    }

    public static List<Venta> GetHistorialVentas()
    {
        var list = new List<Venta>();
        using var conn = OpenConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            SELECT id, folio, fecha, usuario_id, metodo_pago, subtotal, descuento, total, monto_recibido, cambio, estado
            FROM ventas
            ORDER BY id DESC
            LIMIT 100;";
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new Venta
            {
                Id = r.GetInt32(0),
                Folio = r.GetString(1),
                Fecha = r.GetString(2),
                UsuarioId = r.IsDBNull(3) ? null : r.GetInt32(3),
                MetodoPago = r.GetString(4),
                Subtotal = Convert.ToDecimal(r.GetDouble(5)),
                Descuento = Convert.ToDecimal(r.GetDouble(6)),
                Total = Convert.ToDecimal(r.GetDouble(7)),
                MontoRecibido = Convert.ToDecimal(r.GetDouble(8)),
                Cambio = Convert.ToDecimal(r.GetDouble(9)),
                Estado = r.GetString(10)
            });
        }
        return list;
    }

    public static List<DetalleVenta> GetDetallesVenta(int ventaId)
    {
        var list = new List<DetalleVenta>();
        using var conn = OpenConnection();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
            SELECT id, venta_id, producto_id, tabla_origen, registro_id, descripcion, cantidad, precio_unitario, subtotal
            FROM detalle_ventas
            WHERE venta_id = @vid
            ORDER BY id;";
        cmd.Parameters.AddWithValue("@vid", ventaId);
        using var r = cmd.ExecuteReader();
        while (r.Read())
        {
            list.Add(new DetalleVenta
            {
                Id = r.GetInt32(0),
                VentaId = r.GetInt32(1),
                ProductoId = r.IsDBNull(2) ? null : r.GetInt32(2),
                TablaOrigen = r.GetString(3),
                RegistroId = r.GetInt32(4),
                Descripcion = r.GetString(5),
                Cantidad = r.GetInt32(6),
                PrecioUnitario = Convert.ToDecimal(r.GetDouble(7)),
                Subtotal = Convert.ToDecimal(r.GetDouble(8))
            });
        }
        return list;
    }
}
