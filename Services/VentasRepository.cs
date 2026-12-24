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

    public static ProductoCatalogoItem ToCatalogoItem(object item) => item switch
    {
        LlantaCarro x => new ProductoCatalogoItem
        {
            ProductoId = x.ProductoId,
            TablaOrigen = "llantas_carro",
            RegistroId = x.Id,
            Categoria = "Llantas Carro",
            Codigo = x.Codigo,
            Descripcion = $"Llanta Carro {x.Marca} {x.Tamano}",
            Detalle = $"Cap: {x.CapacidadMaxima} | PSI: {x.Psi}",
            Precio = x.Precio,
            Stock = x.Stock
        },
        LlantaMoto x => new ProductoCatalogoItem
        {
            ProductoId = x.ProductoId,
            TablaOrigen = "llantas_motocicleta",
            RegistroId = x.Id,
            Categoria = "Llantas Moto",
            Codigo = x.Codigo,
            Descripcion = $"Llanta Moto {x.Marca} {x.Modelo}",
            Detalle = $"Tam: {x.Tamano} | Capas: {x.NumeroCapas}",
            Precio = x.Precio,
            Stock = x.Stock
        },
        LlantaBici x => new ProductoCatalogoItem
        {
            ProductoId = x.ProductoId,
            TablaOrigen = "llantas_bicicleta",
            RegistroId = x.Id,
            Categoria = "Llantas Bici",
            Codigo = x.Codigo,
            Descripcion = $"Llanta Bici {x.Marca} {x.Medida}",
            Detalle = $"Tipo: {x.Tipo}",
            Precio = x.Precio,
            Stock = x.Stock
        },
        CamaraCarro x => new ProductoCatalogoItem
        {
            ProductoId = x.ProductoId,
            TablaOrigen = "camaras_carro",
            RegistroId = x.Id,
            Categoria = "Cámaras Carro",
            Codigo = x.Codigo,
            Descripcion = $"Cámara Carro {x.Marca} {x.Rin}",
            Detalle = "Cámara para carro",
            Precio = x.Precio,
            Stock = x.Stock
        },
        CamaraMoto x => new ProductoCatalogoItem
        {
            ProductoId = x.ProductoId,
            TablaOrigen = "camaras_motocicleta",
            RegistroId = x.Id,
            Categoria = "Cámaras Moto",
            Codigo = x.Codigo,
            Descripcion = $"Cámara Moto {x.Marca} {x.Tamano}",
            Detalle = "Cámara para motocicleta",
            Precio = x.Precio,
            Stock = x.Stock
        },
        CamaraBici x => new ProductoCatalogoItem
        {
            ProductoId = x.ProductoId,
            TablaOrigen = "camaras_bicicleta",
            RegistroId = x.Id,
            Categoria = "Cámaras Bici",
            Codigo = x.Codigo,
            Descripcion = $"Cámara Bici {x.Marca} {x.Tamano}",
            Detalle = "Cámara para bicicleta",
            Precio = x.Precio,
            Stock = x.Stock
        },
        AceiteMoto x => new ProductoCatalogoItem
        {
            ProductoId = x.ProductoId,
            TablaOrigen = "aceites_motocicleta",
            RegistroId = x.Id,
            Categoria = "Aceites Moto",
            Codigo = x.Codigo,
            Descripcion = $"Aceite Moto {x.Marca} {x.ContenidoMl} ml",
            Detalle = $"{x.Tiempos} tiempos",
            Precio = x.Precio,
            Stock = x.Stock
        },
        LiquidoFrenos x => new ProductoCatalogoItem
        {
            ProductoId = x.ProductoId,
            TablaOrigen = "liquidos_frenos",
            RegistroId = x.Id,
            Categoria = "Líquidos Frenos",
            Codigo = x.Codigo,
            Descripcion = $"Líquido para Frenos {x.Marca} {x.ContenidoMl} ml",
            Detalle = "Líquido para frenos",
            Precio = x.Precio,
            Stock = x.Stock
        },
        LubricanteMultiproposito x => new ProductoCatalogoItem
        {
            ProductoId = x.ProductoId,
            TablaOrigen = "lubricantes_multiproposito",
            RegistroId = x.Id,
            Categoria = "Lubricantes",
            Codigo = x.Codigo,
            Descripcion = $"Lubricante {x.Nombre} {x.ContenidoMl} ml",
            Detalle = "Lubricante multipropósito",
            Precio = x.Precio,
            Stock = x.Stock
        },
        Balata x => new ProductoCatalogoItem
        {
            ProductoId = x.ProductoId,
            TablaOrigen = "balatas",
            RegistroId = x.Id,
            Categoria = "Balatas",
            Codigo = x.Codigo,
            Descripcion = $"Balata {x.Marca} #{x.Numero}",
            Detalle = string.IsNullOrWhiteSpace(x.Modelo) ? $"Tipo: {x.Tipo}" : $"Modelo: {x.Modelo} | Tipo: {x.Tipo}",
            Precio = x.Precio,
            Stock = x.Stock
        },
        Cadena x => new ProductoCatalogoItem
        {
            ProductoId = x.ProductoId,
            TablaOrigen = "cadenas",
            RegistroId = x.Id,
            Categoria = "Cadenas",
            Codigo = x.Codigo,
            Descripcion = $"Cadena {x.Marca} #{x.Numero}",
            Detalle = $"Dientes: {x.Dientes}",
            Precio = x.Precio,
            Stock = x.Stock
        },
        Bujia x => new ProductoCatalogoItem
        {
            ProductoId = x.ProductoId,
            TablaOrigen = "bujias",
            RegistroId = x.Id,
            Categoria = "Bujías",
            Codigo = x.Codigo,
            Descripcion = $"Bujía {x.Marca} #{x.Numero}",
            Detalle = "Bujía",
            Precio = x.Precio,
            Stock = x.Stock
        },
        Balero x => new ProductoCatalogoItem
        {
            ProductoId = x.ProductoId,
            TablaOrigen = "baleros",
            RegistroId = x.Id,
            Categoria = "Baleros",
            Codigo = x.Codigo,
            Descripcion = $"Balero {x.Marca} #{x.Numero}",
            Detalle = "Balero",
            Precio = x.Precio,
            Stock = x.Stock
        },
        _ => throw new ArgumentException($"Tipo de producto no soportado: {item.GetType().Name}", nameof(item))
    };

    public static List<ProductoCatalogoItem> GetCatalogoProductos()
    {
        var list = new List<ProductoCatalogoItem>();

        foreach (var item in InventarioRepository.GetLlantasCarro())
            list.Add(ToCatalogoItem(item));

        foreach (var item in InventarioRepository.GetLlantasMoto())
            list.Add(ToCatalogoItem(item));

        foreach (var item in InventarioRepository.GetLlantasBici())
            list.Add(ToCatalogoItem(item));

        foreach (var item in InventarioRepository.GetCamarasCarro())
            list.Add(ToCatalogoItem(item));

        foreach (var item in InventarioRepository.GetCamarasMoto())
            list.Add(ToCatalogoItem(item));

        foreach (var item in InventarioRepository.GetCamarasBici())
            list.Add(ToCatalogoItem(item));

        foreach (var item in InventarioRepository.GetAceitesMoto())
            list.Add(ToCatalogoItem(item));

        foreach (var item in InventarioRepository.GetLiquidosFrenos())
            list.Add(ToCatalogoItem(item));

        foreach (var item in InventarioRepository.GetLubricantesMultiproposito())
            list.Add(ToCatalogoItem(item));

        foreach (var item in InventarioRepository.GetBalatas())
            list.Add(ToCatalogoItem(item));

        foreach (var item in InventarioRepository.GetCadenas())
            list.Add(ToCatalogoItem(item));

        foreach (var item in InventarioRepository.GetBujias())
            list.Add(ToCatalogoItem(item));

        foreach (var item in InventarioRepository.GetBaleros())
            list.Add(ToCatalogoItem(item));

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
