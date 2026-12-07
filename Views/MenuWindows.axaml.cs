using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using PuntoVenta.Services;
using PuntoVenta.Views.Modulos;

namespace PuntoVenta.Views;

public partial class MenuWindow : Window
{
    public MenuWindow()
    {
        InitializeComponent();

        if (UserSession.CurrentUser != null)
        {
            SessionUserText.Text = UserSession.CurrentUser.NombreUsuario;
            SessionRoleText.Text = UserSession.CurrentUser.Rol;
            if (!UserSession.IsAdmin)
            {
                SessionRoleBadge.Background = Brush.Parse("#422E1A");
                SessionRoleText.Foreground = Brush.Parse("#FBBF24");
            }
        }
        
        // Módulo que se muestra inicialmente al abrir el menú
        ModuleContainer.Content = new DashboardView();
    }

    /// <summary>
    /// Despliega o contrae la barra lateral alternando su ancho.
    /// </summary>
    private void ToggleSidebar_Click(object? sender, RoutedEventArgs e)
    {
        Sidebar.Width = (Sidebar.Width == 70) ? 220 : 70;
    }

    // ==========================================
    // VINCULACIÓN DIRECTA A CADA MÓDULO
    // ==========================================
    private void IrDashboard_Click(object? sender, RoutedEventArgs e)    => ModuleContainer.Content = new DashboardView();
    private void IrCalculadora_Click(object? sender, RoutedEventArgs e)  => ModuleContainer.Content = new CalculadoraView();
    private void IrVentas_Click(object? sender, RoutedEventArgs e)       => ModuleContainer.Content = new VentasView();
    private void IrLlantasCarro_Click(object? sender, RoutedEventArgs e) => ModuleContainer.Content = new LlantasCarroView();
    private void IrLlantasMoto_Click(object? sender, RoutedEventArgs e)  => ModuleContainer.Content = new LlantasMotoView();
    private void IrLlantasBici_Click(object? sender, RoutedEventArgs e)  => ModuleContainer.Content = new LlantasBiciView();
    private void IrCamarasMoto_Click(object? sender, RoutedEventArgs e)  => ModuleContainer.Content = new CamarasMotoView();
    private void IrCamarasBici_Click(object? sender, RoutedEventArgs e)  => ModuleContainer.Content = new CamarasBiciView();
    private void IrUsuarios_Click(object? sender, RoutedEventArgs e)     => ModuleContainer.Content = new UsuariosView();

    /// <summary>
    /// Cierra el menú y regresa a la ventana de login.
    /// </summary>
    private void Logout_Click(object? sender, RoutedEventArgs e)
    {
        PuntoVenta.Services.UserSession.Clear();
        var loginWindow = new MainWindow();
        if (Avalonia.Application.Current?.ApplicationLifetime is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = loginWindow;
        }
        loginWindow.Show();
        this.Close();
    }
}
