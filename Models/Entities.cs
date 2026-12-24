namespace PuntoVenta.Models;

public class LlantaCarro
{
    public int Id { get; set; }
    public int? ProductoId { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Marca { get; set; } = string.Empty;
    public string Tamano { get; set; } = string.Empty;
    public string CapacidadMaxima { get; set; } = string.Empty;
    public int Psi { get; set; }
    public decimal Precio { get; set; }
    public int Stock { get; set; }
    public string Imagen { get; set; } = string.Empty;
}

public class LlantaMoto
{
    public int Id { get; set; }
    public int? ProductoId { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Marca { get; set; } = string.Empty;
    public string Tamano { get; set; } = string.Empty;
    public string NumeroCapas { get; set; } = string.Empty;
    public string Modelo { get; set; } = string.Empty;
    public decimal Precio { get; set; }
    public int Stock { get; set; }
    public string Imagen { get; set; } = string.Empty;
}

public class LlantaBici
{
    public int Id { get; set; }
    public int? ProductoId { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Marca { get; set; } = string.Empty;
    public string Tipo { get; set; } = "Circular";
    public string Medida { get; set; } = string.Empty;
    public decimal Precio { get; set; }
    public int Stock { get; set; }
    public string Imagen { get; set; } = string.Empty;
}

public class CamaraCarro
{
    public int Id { get; set; }
    public int? ProductoId { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Marca { get; set; } = string.Empty;
    public string Rin { get; set; } = string.Empty;
    public decimal Precio { get; set; }
    public int Stock { get; set; }
    public string Imagen { get; set; } = string.Empty;
}

public class CamaraMoto
{
    public int Id { get; set; }
    public int? ProductoId { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Marca { get; set; } = string.Empty;
    public string Tamano { get; set; } = string.Empty;
    public decimal Precio { get; set; }
    public int Stock { get; set; }
    public string Imagen { get; set; } = string.Empty;
}

public class CamaraBici
{
    public int Id { get; set; }
    public int? ProductoId { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Marca { get; set; } = string.Empty;
    public string Tamano { get; set; } = string.Empty;
    public decimal Precio { get; set; }
    public int Stock { get; set; }
    public string Imagen { get; set; } = string.Empty;
}

public class AceiteMoto
{
    public int Id { get; set; }
    public int? ProductoId { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Marca { get; set; } = string.Empty;
    public int ContenidoMl { get; set; }
    public byte Tiempos { get; set; }
    public decimal Precio { get; set; }
    public int Stock { get; set; }
    public string Imagen { get; set; } = string.Empty;
}

public class LiquidoFrenos
{
    public int Id { get; set; }
    public int? ProductoId { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Marca { get; set; } = string.Empty;
    public int ContenidoMl { get; set; }
    public decimal Precio { get; set; }
    public int Stock { get; set; }
    public string Imagen { get; set; } = string.Empty;
}

public class LubricanteMultiproposito
{
    public int Id { get; set; }
    public int? ProductoId { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public int ContenidoMl { get; set; }
    public decimal Precio { get; set; }
    public int Stock { get; set; }
    public string Imagen { get; set; } = string.Empty;
}

public class Balata
{
    public int Id { get; set; }
    public int? ProductoId { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Marca { get; set; } = string.Empty;
    public string Numero { get; set; } = string.Empty;
    public string Modelo { get; set; } = string.Empty;
    public string Tipo { get; set; } = "Liso";
    public decimal Precio { get; set; }
    public int Stock { get; set; }
    public string Imagen { get; set; } = string.Empty;
}

public class Cadena
{
    public int Id { get; set; }
    public int? ProductoId { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Marca { get; set; } = string.Empty;
    public string Numero { get; set; } = string.Empty;
    public string Dientes { get; set; } = string.Empty;
    public decimal Precio { get; set; }
    public int Stock { get; set; }
    public string Imagen { get; set; } = string.Empty;
}

public class Bujia
{
    public int Id { get; set; }
    public int? ProductoId { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Marca { get; set; } = string.Empty;
    public string Numero { get; set; } = string.Empty;
    public decimal Precio { get; set; }
    public int Stock { get; set; }
    public string Imagen { get; set; } = string.Empty;
}

public class Balero
{
    public int Id { get; set; }
    public int? ProductoId { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Marca { get; set; } = string.Empty;
    public int Numero { get; set; }
    public decimal Precio { get; set; }
    public int Stock { get; set; }
    public string Imagen { get; set; } = string.Empty;
}

public class Usuario
{
    public int Id { get; set; }
    public string NombreUsuario { get; set; } = string.Empty;
    public string Contrasena { get; set; } = string.Empty;
    public string Rol { get; set; } = "Vendedor";
}

public class ProductoCatalogoItem
{
    public int? ProductoId { get; set; }
    public string TablaOrigen { get; set; } = string.Empty;
    public int RegistroId { get; set; }
    public string Categoria { get; set; } = string.Empty;
    public string Codigo { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public string Detalle { get; set; } = string.Empty;
    public decimal Precio { get; set; }
    public int Stock { get; set; }
}

public class CarritoItem
{
    public ProductoCatalogoItem Producto { get; set; } = new();
    public int Cantidad { get; set; } = 1;
    public decimal PrecioUnitario => Producto.Precio;
    public decimal Subtotal => PrecioUnitario * Cantidad;
}

public class Venta
{
    public int Id { get; set; }
    public string Folio { get; set; } = string.Empty;
    public string Fecha { get; set; } = string.Empty;
    public int? UsuarioId { get; set; }
    public string MetodoPago { get; set; } = "Efectivo";
    public decimal Subtotal { get; set; }
    public decimal Descuento { get; set; }
    public decimal Total { get; set; }
    public decimal MontoRecibido { get; set; }
    public decimal Cambio { get; set; }
    public string Estado { get; set; } = "Completada";
}

public class DetalleVenta
{
    public int Id { get; set; }
    public int VentaId { get; set; }
    public int? ProductoId { get; set; }
    public string TablaOrigen { get; set; } = string.Empty;
    public int RegistroId { get; set; }
    public string Descripcion { get; set; } = string.Empty;
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal Subtotal { get; set; }
}

public class DashboardSummary
{
    public int TotalProductos { get; set; }
    public int LlantasCarro { get; set; }
    public int LlantasMoto { get; set; }
    public int LlantasBici { get; set; }
    public int CamarasCarro { get; set; }
    public int CamarasMoto { get; set; }
    public int CamarasBici { get; set; }
    public int AceitesMoto { get; set; }
    public int LiquidosFrenos { get; set; }
    public int LubricantesMultiproposito { get; set; }
    public int Balatas { get; set; }
    public int Cadenas { get; set; }
    public int Bujias { get; set; }
    public int Baleros { get; set; }
    public int Usuarios { get; set; }
    public int TotalVentas { get; set; }
    public decimal IngresosTotales { get; set; }
}
