using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using PuntoVenta.Services;

namespace PuntoVenta.Views.Modulos;

public partial class DashboardView : UserControl
{
    private const int LowStockThreshold = 10;

    public DashboardView()
    {
        InitializeComponent();
        AttachedToVisualTree += OnAttached;
        DetachedFromVisualTree += OnDetached;
        LoadSummary();
    }

    private void OnAttached(object? sender, VisualTreeAttachmentEventArgs e)
    {
        InventarioRepository.InventoryChanged += OnInventoryChanged;
        LoadSummary();
    }

    private void OnDetached(object? sender, VisualTreeAttachmentEventArgs e)
    {
        InventarioRepository.InventoryChanged -= OnInventoryChanged;
    }

    private void OnInventoryChanged()
    {
        Dispatcher.UIThread.Post(LoadSummary);
    }

    private void LoadSummary()
    {
        var summary = InventarioRepository.GetDashboardSummary();
        TotalProductosText.Text = summary.TotalProductos.ToString();
        LlantasCarroText.Text = summary.LlantasCarro.ToString();
        LlantasMotoText.Text = summary.LlantasMoto.ToString();
        LlantasBiciText.Text = summary.LlantasBici.ToString();
        CamarasCarroText.Text = summary.CamarasCarro.ToString();
        CamarasMotoText.Text = summary.CamarasMoto.ToString();
        CamarasBiciText.Text = summary.CamarasBici.ToString();
        AceitesMotoText.Text = summary.AceitesMoto.ToString();
        LiquidosFrenosText.Text = summary.LiquidosFrenos.ToString();
        LubricantesText.Text = summary.LubricantesMultiproposito.ToString();
        BalatasText.Text = summary.Balatas.ToString();
        CadenasText.Text = summary.Cadenas.ToString();
        BujiasText.Text = summary.Bujias.ToString();
        BalerosText.Text = summary.Baleros.ToString();
        UsuariosText.Text = summary.Usuarios.ToString();
        TotalVentasText.Text = summary.TotalVentas.ToString();
        IngresosTotalesText.Text = $"${summary.IngresosTotales:N2}";

        LoadLowStockAlerts();
    }

    private void LoadLowStockAlerts()
    {
        var lowStockItems = VentasRepository.GetProductosBajoStock(LowStockThreshold);
        LowStockItemsContainer.Children.Clear();

        if (lowStockItems.Count == 0)
        {
            LowStockAlertCard.IsVisible = false;
            LowStockOkCard.IsVisible = true;
            return;
        }

        LowStockOkCard.IsVisible = false;
        LowStockAlertCard.IsVisible = true;
        LowStockTitleText.Text = lowStockItems.Count == 1
            ? "Alerta de Stock Bajo: 1 producto requiere reposición"
            : $"Alerta de Stock Bajo: {lowStockItems.Count} productos requieren reposición";
        LowStockCountBadgeText.Text = lowStockItems.Count == 1
            ? "1 alerta"
            : $"{lowStockItems.Count} alertas";

        foreach (var item in lowStockItems)
        {
            var grid = new Grid
            {
                ColumnDefinitions = new ColumnDefinitions("*, Auto")
            };

            var info = new StackPanel { Spacing = 2, VerticalAlignment = VerticalAlignment.Center };
            string title = string.IsNullOrWhiteSpace(item.Codigo)
                ? item.Descripcion
                : $"[{item.Codigo}] {item.Descripcion}";

            var titleTb = new TextBlock
            {
                Text = title,
                FontSize = 13.5,
                FontWeight = FontWeight.Bold,
                TextWrapping = TextWrapping.Wrap
            };
            ThemeService.BindResource(titleTb, TextBlock.ForegroundProperty, "TextPrimaryBrush");
            info.Children.Add(titleTb);

            var detailTb = new TextBlock
            {
                Text = $"{item.Categoria} • {item.Detalle}",
                FontSize = 12,
                FontWeight = FontWeight.SemiBold
            };
            ThemeService.BindResource(detailTb, TextBlock.ForegroundProperty, "TextMutedBrush");
            info.Children.Add(detailTb);

            Grid.SetColumn(info, 0);
            grid.Children.Add(info);

            bool isOutOfStock = item.Stock <= 0;
            var stockPill = new Border
            {
                CornerRadius = new CornerRadius(6),
                Padding = new Thickness(10, 5),
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(12, 0, 0, 0)
            };
            ThemeService.BindResource(stockPill, Border.BackgroundProperty, isOutOfStock ? "DeleteBtnBgBrush" : "BadgeAmberBgBrush");

            var stockText = new TextBlock
            {
                Text = isOutOfStock ? "AGOTADO (0)" : $"Stock: {item.Stock}",
                FontSize = 12,
                FontWeight = FontWeight.Bold
            };
            ThemeService.BindResource(stockText, TextBlock.ForegroundProperty, isOutOfStock ? "AccentRedTextBrush" : "AccentAmberTextBrush");
            stockPill.Child = stockText;

            Grid.SetColumn(stockPill, 1);
            grid.Children.Add(stockPill);

            var rowBorder = new Border
            {
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(8),
                Padding = new Thickness(14, 10),
                Child = grid
            };
            ThemeService.BindResource(rowBorder, Border.BackgroundProperty, "CardBgBrush");
            ThemeService.BindResource(rowBorder, Border.BorderBrushProperty, isOutOfStock ? "ErrorBorderBrush" : "BorderBrushDefault");

            LowStockItemsContainer.Children.Add(rowBorder);
        }
    }

    private void RefreshButton_Click(object? sender, RoutedEventArgs e)
    {
        LoadSummary();
    }
}
