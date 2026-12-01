namespace PuntoVenta.Models;

public class LlantaCarro
{
    public int Id { get; set; }
    public int? ProductoId { get; set; }
    public string Marca { get; set; } = string.Empty;
    public string Tamano { get; set; } = string.Empty;
    public string CapacidadMaxima { get; set; } = string.Empty;
    public int Psi { get; set; }
    public decimal Precio { get; set; }
}

public class LlantaMoto
{
    public int Id { get; set; }
    public int? ProductoId { get; set; }
    public string Marca { get; set; } = string.Empty;
    public string Tamano { get; set; } = string.Empty;
    public string NumeroCapas { get; set; } = string.Empty;
    public string Modelo { get; set; } = string.Empty;
    public decimal Precio { get; set; }
}

public class LlantaBici
{
    public int Id { get; set; }
    public int? ProductoId { get; set; }
    public string Marca { get; set; } = string.Empty;
    public string Tipo { get; set; } = "Circular";
    public string Medida { get; set; } = string.Empty;
    public decimal Precio { get; set; }
}

public class CamaraMoto
{
    public int Id { get; set; }
    public int? ProductoId { get; set; }
    public string Marca { get; set; } = string.Empty;
    public string Tamano { get; set; } = string.Empty;
    public decimal Precio { get; set; }
}

public class CamaraBici
{
    public int Id { get; set; }
    public int? ProductoId { get; set; }
    public string Marca { get; set; } = string.Empty;
    public string Tamano { get; set; } = string.Empty;
    public decimal Precio { get; set; }
}

public class Usuario
{
    public int Id { get; set; }
    public string NombreUsuario { get; set; } = string.Empty;
    public string Contrasena { get; set; } = string.Empty;
    public string Rol { get; set; } = "Vendedor";
}

public class DashboardSummary
{
    public int TotalProductos { get; set; }
    public int LlantasCarro { get; set; }
    public int LlantasMoto { get; set; }
    public int LlantasBici { get; set; }
    public int CamarasMoto { get; set; }
    public int CamarasBici { get; set; }
    public int Usuarios { get; set; }
}
