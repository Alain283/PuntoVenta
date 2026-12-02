using Avalonia.Controls;
using Avalonia.Interactivity;
using PuntoVenta.Services;

namespace PuntoVenta.Views.Modulos;

public partial class DashboardView : UserControl
{
    public DashboardView()
    {
        InitializeComponent();
        LoadSummary();
    }

    private void LoadSummary()
    {
        var summary = InventarioRepository.GetDashboardSummary();
        TotalProductosText.Text = summary.TotalProductos.ToString();
        LlantasCarroText.Text = summary.LlantasCarro.ToString();
        LlantasMotoText.Text = summary.LlantasMoto.ToString();
        LlantasBiciText.Text = summary.LlantasBici.ToString();
        CamarasMotoText.Text = summary.CamarasMoto.ToString();
        CamarasBiciText.Text = summary.CamarasBici.ToString();
        UsuariosText.Text = summary.Usuarios.ToString();
        TotalVentasText.Text = summary.TotalVentas.ToString();
        IngresosTotalesText.Text = $"${summary.IngresosTotales:N2}";
    }

    private void RefreshButton_Click(object? sender, RoutedEventArgs e)
    {
        LoadSummary();
    }
}
