using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Threading;
using PuntoVenta.Services;
using PuntoVenta.Views.Components;
using PuntoVenta.Views.Modulos;

namespace PuntoVenta.Views;

public partial class MenuWindow : Window
{
    private readonly Button[] _navButtons;
    private readonly System.Func<Control>[] _moduleFactories;
    private int _currentModuleIndex;
    private CalculadoraWindow? _calculadoraWindow;

    public MenuWindow()
    {
        InitializeComponent();

        _navButtons = new[]
        {
            NavDashboardBtn,
            NavVentasBtn,
            NavLlantasCarroBtn,
            NavLlantasMotoBtn,
            NavLlantasBiciBtn,
            NavCamarasCarroBtn,
            NavCamarasMotoBtn,
            NavCamarasBiciBtn,
            NavAceitesMotoBtn,
            NavLiquidosFrenosBtn,
            NavLubricantesBtn,
            NavBalatasBtn,
            NavCadenasBtn,
            NavBujiasBtn,
            NavBalerosBtn,
            NavUsuariosBtn
        };

        _moduleFactories = new System.Func<Control>[]
        {
            () => new DashboardView(),
            () => new VentasView(),
            () => new LlantasCarroView(),
            () => new LlantasMotoView(),
            () => new LlantasBiciView(),
            () => new CamarasCarroView(),
            () => new CamarasMotoView(),
            () => new CamarasBiciView(),
            () => new AceitesMotoView(),
            () => new LiquidosFrenosView(),
            () => new LubricantesMultipropositoView(),
            () => new BalatasView(),
            () => new CadenasView(),
            () => new BujiasView(),
            () => new BalerosView(),
            () => new UsuariosView()
        };

        AddHandler(KeyDownEvent, OnMenuKeyDown, RoutingStrategies.Tunnel);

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
        CartService.CartChanged += OnCartChanged;
        Closed += (_, _) =>
        {
            InventarioRepository.InventoryChanged -= OnInventoryChanged;
            CartService.CartChanged -= OnCartChanged;
            _calculadoraWindow?.ForceClose();
            _calculadoraWindow = null;
        };

        UpdateLowStockBadge();
        UpdateCartBadge();

        // Módulo que se muestra inicialmente al abrir el menú
        NavigateTo(NavDashboardBtn, new DashboardView());
    }

    private void OnInventoryChanged()
    {
        Dispatcher.UIThread.Post(UpdateLowStockBadge);
    }

    private void OnCartChanged()
    {
        Dispatcher.UIThread.Post(UpdateCartBadge);
    }

    private void UpdateCartBadge()
    {
        int totalQty = CartService.TotalQuantity;
        CartBadge.IsVisible = totalQty > 0;
        CartBadgeText.Text = totalQty > 99 ? "99+" : totalQty.ToString();
        ToolTip.SetTip(NavVentasBtn, totalQty > 0
            ? $"Punto de Venta (Ventas) — {totalQty} producto(s) en el carrito (Ctrl+3)"
            : "Punto de Venta (Ventas) (Ctrl+3)");
    }

    private void UpdateLowStockBadge()
    {
        int lowCount = VentasRepository.GetProductosBajoStock(10).Count;
        LowStockBadge.IsVisible = lowCount > 0;
        LowStockBadgeText.Text = lowCount > 99 ? "99+" : lowCount.ToString();
        ToolTip.SetTip(NavDashboardBtn, lowCount > 0
            ? $"Panel Principal ({lowCount} producto(s) con stock bajo) (Ctrl+1)"
            : "Panel Principal (Ctrl+1)");
    }

    private void OnMenuKeyDown(object? sender, KeyEventArgs e)
    {
        if (!e.KeyModifiers.HasFlag(KeyModifiers.Control) ||
            e.KeyModifiers.HasFlag(KeyModifiers.Alt) ||
            e.KeyModifiers.HasFlag(KeyModifiers.Meta))
        {
            return;
        }

        switch (e.Key)
        {
            case Key.D1:
            case Key.NumPad1:
                NavigateToIndex(0);
                e.Handled = true;
                break;
            case Key.D2:
            case Key.NumPad2:
                ToggleCalculadoraWindow();
                e.Handled = true;
                break;
            case Key.D3:
            case Key.NumPad3:
                NavigateToIndex(1);
                e.Handled = true;
                break;
            case Key.Up:
                NavigateToIndex((_currentModuleIndex - 1 + _navButtons.Length) % _navButtons.Length);
                e.Handled = true;
                break;
            case Key.Down:
                NavigateToIndex((_currentModuleIndex + 1) % _navButtons.Length);
                e.Handled = true;
                break;
        }
    }

    private void NavigateToIndex(int index)
    {
        if (index < 0 || index >= _navButtons.Length) return;
        NavigateTo(_navButtons[index], _moduleFactories[index]());
    }

    private void NavigateTo(Button navButton, Control moduleView)
    {
        for (int i = 0; i < _navButtons.Length; i++)
        {
            _navButtons[i].Classes.Remove("active");
            if (_navButtons[i] == navButton)
            {
                _currentModuleIndex = i;
            }
        }
        navButton.Classes.Add("active");
        navButton.BringIntoView();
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
    private void ToggleCalculadoraWindow()
    {
        if (_calculadoraWindow == null)
        {
            _calculadoraWindow = new CalculadoraWindow();
            _calculadoraWindow.VisibilityStateChanged += isOpen =>
            {
                ToolTip.SetTip(NavCalculadoraBtn, isOpen
                    ? "Ocultar calculadora flotante (Ctrl+2)"
                    : "Calculadora flotante (Ctrl+2)");
            };
            _calculadoraWindow.Closed += (_, _) =>
            {
                _calculadoraWindow = null;
                ToolTip.SetTip(NavCalculadoraBtn, "Calculadora flotante (Ctrl+2)");
            };
            _calculadoraWindow.ShowFloating(this);
            return;
        }

        if (_calculadoraWindow.IsVisible)
            _calculadoraWindow.HideFloating();
        else
            _calculadoraWindow.ShowFloating(this);
    }

    private void IrDashboard_Click(object? sender, RoutedEventArgs e)    => NavigateTo(NavDashboardBtn, new DashboardView());
    private void IrCalculadora_Click(object? sender, RoutedEventArgs e)  => ToggleCalculadoraWindow();
    private void IrVentas_Click(object? sender, RoutedEventArgs e)       => NavigateTo(NavVentasBtn, new VentasView());
    private void IrLlantasCarro_Click(object? sender, RoutedEventArgs e) => NavigateTo(NavLlantasCarroBtn, new LlantasCarroView());
    private void IrLlantasMoto_Click(object? sender, RoutedEventArgs e)  => NavigateTo(NavLlantasMotoBtn, new LlantasMotoView());
    private void IrLlantasBici_Click(object? sender, RoutedEventArgs e)  => NavigateTo(NavLlantasBiciBtn, new LlantasBiciView());
    private void IrCamarasCarro_Click(object? sender, RoutedEventArgs e) => NavigateTo(NavCamarasCarroBtn, new CamarasCarroView());
    private void IrCamarasMoto_Click(object? sender, RoutedEventArgs e)  => NavigateTo(NavCamarasMotoBtn, new CamarasMotoView());
    private void IrCamarasBici_Click(object? sender, RoutedEventArgs e)  => NavigateTo(NavCamarasBiciBtn, new CamarasBiciView());
    private void IrAceitesMoto_Click(object? sender, RoutedEventArgs e)     => NavigateTo(NavAceitesMotoBtn, new AceitesMotoView());
    private void IrLiquidosFrenos_Click(object? sender, RoutedEventArgs e)  => NavigateTo(NavLiquidosFrenosBtn, new LiquidosFrenosView());
    private void IrLubricantes_Click(object? sender, RoutedEventArgs e)     => NavigateTo(NavLubricantesBtn, new LubricantesMultipropositoView());
    private void IrBalatas_Click(object? sender, RoutedEventArgs e)         => NavigateTo(NavBalatasBtn, new BalatasView());
    private void IrCadenas_Click(object? sender, RoutedEventArgs e)         => NavigateTo(NavCadenasBtn, new CadenasView());
    private void IrBujias_Click(object? sender, RoutedEventArgs e)          => NavigateTo(NavBujiasBtn, new BujiasView());
    private void IrBaleros_Click(object? sender, RoutedEventArgs e)         => NavigateTo(NavBalerosBtn, new BalerosView());
    private void IrUsuarios_Click(object? sender, RoutedEventArgs e)        => NavigateTo(NavUsuariosBtn, new UsuariosView());

    /// <summary>
    /// Cierra el menú y regresa a la ventana de login.
    /// </summary>
    private void Logout_Click(object? sender, RoutedEventArgs e)
    {
        CartService.Clear();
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
