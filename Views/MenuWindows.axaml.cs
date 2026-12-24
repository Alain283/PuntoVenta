using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Threading;
using PuntoVenta.Services;
using PuntoVenta.Views.Modulos;

namespace PuntoVenta.Views;

public partial class MenuWindow : Window
{
    private readonly Button[] _navButtons;

    public MenuWindow()
    {
        InitializeComponent();

        _navButtons = new[]
        {
            NavDashboardBtn,
            NavCalculadoraBtn,
            NavVentasBtn,
            NavLlantasCarroBtn,
            NavLlantasMotoBtn,
            NavLlantasBiciBtn,
            NavCamarasCarroBtn,
            NavCamarasMotoBtn,
            NavCamarasBiciBtn,
            NavUsuariosBtn
        };

        if (UserSession.CurrentUser != null)
        {
            SessionUserText.Text = UserSession.CurrentUser.NombreUsuario;
            SessionRoleText.Text = UserSession.CurrentUser.Rol;
            if (!UserSession.IsAdmin)
            {
                ThemeService.BindResource(SessionRoleBadge, Border.BackgroundProperty, "BadgeAmberBgBrush");
                ThemeService.BindResource(SessionRoleText, TextBlock.ForegroundProperty, "AccentAmberTextBrush");
            }
        }

        InventarioRepository.InventoryChanged += OnInventoryChanged;
        Closed += (_, _) => InventarioRepository.InventoryChanged -= OnInventoryChanged;

        UpdateLowStockBadge();

        // Módulo que se muestra inicialmente al abrir el menú
        NavigateTo(NavDashboardBtn, new DashboardView());
    }

    private void OnInventoryChanged()
    {
        Dispatcher.UIThread.Post(UpdateLowStockBadge);
    }

    private void UpdateLowStockBadge()
    {
        int lowCount = VentasRepository.GetProductosBajoStock(10).Count;
        LowStockBadge.IsVisible = lowCount > 0;
        LowStockBadgeText.Text = lowCount > 99 ? "99+" : lowCount.ToString();
        ToolTip.SetTip(NavDashboardBtn, lowCount > 0
            ? $"Panel Principal ({lowCount} producto(s) con stock bajo)"
            : "Panel Principal");
    }

    private void NavigateTo(Button navButton, Control moduleView)
    {
        foreach (var btn in _navButtons)
        {
            btn.Classes.Remove("active");
        }
        navButton.Classes.Add("active");
        ModuleContainer.Content = moduleView;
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
    private void IrDashboard_Click(object? sender, RoutedEventArgs e)    => NavigateTo(NavDashboardBtn, new DashboardView());
    private void IrCalculadora_Click(object? sender, RoutedEventArgs e)  => NavigateTo(NavCalculadoraBtn, new CalculadoraView());
    private void IrVentas_Click(object? sender, RoutedEventArgs e)       => NavigateTo(NavVentasBtn, new VentasView());
    private void IrLlantasCarro_Click(object? sender, RoutedEventArgs e) => NavigateTo(NavLlantasCarroBtn, new LlantasCarroView());
    private void IrLlantasMoto_Click(object? sender, RoutedEventArgs e)  => NavigateTo(NavLlantasMotoBtn, new LlantasMotoView());
    private void IrLlantasBici_Click(object? sender, RoutedEventArgs e)  => NavigateTo(NavLlantasBiciBtn, new LlantasBiciView());
    private void IrCamarasCarro_Click(object? sender, RoutedEventArgs e) => NavigateTo(NavCamarasCarroBtn, new CamarasCarroView());
    private void IrCamarasMoto_Click(object? sender, RoutedEventArgs e)  => NavigateTo(NavCamarasMotoBtn, new CamarasMotoView());
    private void IrCamarasBici_Click(object? sender, RoutedEventArgs e)  => NavigateTo(NavCamarasBiciBtn, new CamarasBiciView());
    private void IrUsuarios_Click(object? sender, RoutedEventArgs e)     => NavigateTo(NavUsuariosBtn, new UsuariosView());

    /// <summary>
    /// Cierra el menú y regresa a la ventana de login.
    /// </summary>
    private void Logout_Click(object? sender, RoutedEventArgs e)
    {
        UserSession.Clear();
        var loginWindow = new MainWindow();
        if (Avalonia.Application.Current?.ApplicationLifetime is Avalonia.Controls.ApplicationLifetimes.IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = loginWindow;
        }
        loginWindow.Show();
        this.Close();
    }
}
