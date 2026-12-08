using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using PuntoVenta.Models;
using PuntoVenta.Services;

namespace PuntoVenta.Views.Modulos;

public partial class VentasView : UserControl
{
    private List<ProductoCatalogoItem> _catalogo = new();
    private readonly List<CarritoItem> _carrito = new();

    public VentasView()
    {
        InitializeComponent();
        LoadCatalogo();
        RenderCart();
    }

    // ==================== NAVEGACIÓN ENTRE PESTAÑAS ====================
    private void TabPos_Click(object? sender, RoutedEventArgs e)
    {
        PosPanel.IsVisible = true;
        HistorialPanel.IsVisible = false;
        TabPosBtn.Classes.Add("active");
        TabHistorialBtn.Classes.Remove("active");
        LoadCatalogo();
    }

    private void TabHistorial_Click(object? sender, RoutedEventArgs e)
    {
        PosPanel.IsVisible = false;
        HistorialPanel.IsVisible = true;
        TabHistorialBtn.Classes.Add("active");
        TabPosBtn.Classes.Remove("active");
        LoadHistorial();
    }

    // ==================== CATÁLOGO ====================
    private void LoadCatalogo()
    {
        _catalogo = VentasRepository.GetCatalogoProductos();
        RenderCatalogo();
    }

    private void RefreshCatalogo_Click(object? sender, RoutedEventArgs e) => LoadCatalogo();

    private void CatalogFilter_Changed(object? sender, TextChangedEventArgs e) => RenderCatalogo();

    private void CategoryFilter_Changed(object? sender, SelectionChangedEventArgs e) => RenderCatalogo();

    private void RenderCatalogo()
    {
        if (CatalogContainer == null) return;
        CatalogContainer.Children.Clear();

        string query = CatalogSearchBox?.Text?.Trim().ToLowerInvariant() ?? string.Empty;
        string? category = (CategoryFilterBox?.SelectedItem as ComboBoxItem)?.Content?.ToString();

        var filtered = _catalogo.Where(p =>
        {
            if (!string.IsNullOrEmpty(category) && category != "Todas" && p.Categoria != category)
                return false;

            if (!string.IsNullOrEmpty(query))
            {
                bool match = p.Codigo.ToLowerInvariant().Contains(query)
                          || p.Descripcion.ToLowerInvariant().Contains(query)
                          || p.Detalle.ToLowerInvariant().Contains(query)
                          || p.Categoria.ToLowerInvariant().Contains(query);
                if (!match) return false;
            }
            return true;
        }).ToList();

        if (filtered.Count == 0)
        {
            var emptyTb = new TextBlock
            {
                Text = "No se encontraron productos con ese criterio.",
                Margin = new Thickness(8)
            };
            ThemeService.BindResource(emptyTb, TextBlock.ForegroundProperty, "TextSubtleBrush");
            CatalogContainer.Children.Add(emptyTb);
            return;
        }

        foreach (var item in filtered)
        {
            var grid = new Grid
            {
                ColumnDefinitions = new ColumnDefinitions("*, Auto, Auto")
            };

            var info = new StackPanel { Spacing = 2, VerticalAlignment = VerticalAlignment.Center };
            string title = string.IsNullOrWhiteSpace(item.Codigo)
                ? item.Descripcion
                : $"[{item.Codigo}] {item.Descripcion}";
            var titleTb = new TextBlock
            {
                Text = title,
                FontWeight = FontWeight.SemiBold,
                FontSize = 13
            };
            ThemeService.BindResource(titleTb, TextBlock.ForegroundProperty, "TextPrimaryBrush");
            info.Children.Add(titleTb);

            var subTb = new TextBlock
            {
                Text = $"{item.Categoria} • {item.Detalle}",
                FontSize = 12,
                FontWeight = FontWeight.SemiBold
            };
            ThemeService.BindResource(subTb, TextBlock.ForegroundProperty, "TextMutedBrush");
            info.Children.Add(subTb);
            Grid.SetColumn(info, 0);
            grid.Children.Add(info);

            var priceStock = new StackPanel
            {
                Spacing = 2,
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Right,
                Margin = new Thickness(12, 0)
            };
            var priceTb = new TextBlock
            {
                Text = $"${item.Precio:N2}",
                FontWeight = FontWeight.Bold,
                FontSize = 14,
                HorizontalAlignment = HorizontalAlignment.Right
            };
            ThemeService.BindResource(priceTb, TextBlock.ForegroundProperty, "AccentGreenTextBrush");
            priceStock.Children.Add(priceTb);

            var stockTb = new TextBlock
            {
                Text = item.Stock > 0 ? $"Stock: {item.Stock}" : "Sin stock",
                FontSize = 12,
                FontWeight = FontWeight.Bold,
                HorizontalAlignment = HorizontalAlignment.Right
            };
            ThemeService.BindResource(stockTb, TextBlock.ForegroundProperty, item.Stock > 0 ? "AccentBlueTextBrush" : "AccentRedTextBrush");
            priceStock.Children.Add(stockTb);
            Grid.SetColumn(priceStock, 1);
            grid.Children.Add(priceStock);

            bool canAdd = item.Stock > 0 && item.Precio > 0;
            var addBtn = new Button
            {
                Content = "+ Agregar",
                IsEnabled = canAdd,
                Padding = new Thickness(10, 6),
                CornerRadius = new CornerRadius(6),
                VerticalAlignment = VerticalAlignment.Center
            };
            if (canAdd)
            {
                addBtn.Background = Brush.Parse("#2563EB");
                addBtn.Foreground = Brushes.White;
            }
            else
            {
                ThemeService.BindResource(addBtn, Button.BackgroundProperty, "SecondaryBtnBgBrush");
                ThemeService.BindResource(addBtn, Button.ForegroundProperty, "TextMutedBrush");
            }
            addBtn.Click += (_, _) => AddToCart(item);
            Grid.SetColumn(addBtn, 2);
            grid.Children.Add(addBtn);

            var cardBorder = new Border
            {
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(8),
                Padding = new Thickness(12, 10),
                Child = grid
            };
            ThemeService.BindResource(cardBorder, Border.BackgroundProperty, "InputBgBrush");
            ThemeService.BindResource(cardBorder, Border.BorderBrushProperty, "BorderBrushSubtle");
            CatalogContainer.Children.Add(cardBorder);
        }
    }

    // ==================== CARRITO ====================
    private void AddToCart(ProductoCatalogoItem producto)
    {
        StatusBanner.IsVisible = false;
        var existing = _carrito.FirstOrDefault(c =>
            c.Producto.TablaOrigen == producto.TablaOrigen &&
            c.Producto.RegistroId == producto.RegistroId);

        if (existing != null)
        {
            if (existing.Cantidad >= producto.Stock)
            {
                ShowStatus($"Stock máximo alcanzado para {producto.Descripcion} ({producto.Stock} disponibles).", isError: true);
                return;
            }
            existing.Cantidad++;
        }
        else
        {
            _carrito.Add(new CarritoItem { Producto = producto, Cantidad = 1 });
        }

        RenderCart();
    }

    private void ClearCart_Click(object? sender, RoutedEventArgs e)
    {
        _carrito.Clear();
        DescuentoBox.Text = "0.00";
        MontoRecibidoBox.Text = "0.00";
        StatusBanner.IsVisible = false;
        RenderCart();
    }

    private void RenderCart()
    {
        if (CartContainer == null) return;
        CartContainer.Children.Clear();

        if (_carrito.Count == 0)
        {
            var emptyCart = new TextBlock
            {
                Text = "El carrito está vacío. Agrega productos desde el catálogo.",
                Margin = new Thickness(8)
            };
            ThemeService.BindResource(emptyCart, TextBlock.ForegroundProperty, "TextSubtleBrush");
            CartContainer.Children.Add(emptyCart);
        }
        else
        {
            foreach (var item in _carrito.ToList())
            {
                var grid = new Grid { ColumnDefinitions = new ColumnDefinitions("*, Auto, Auto") };

                var desc = new StackPanel { Spacing = 2, VerticalAlignment = VerticalAlignment.Center };
                var descTitle = new TextBlock
                {
                    Text = item.Producto.Descripcion,
                    FontSize = 12,
                    FontWeight = FontWeight.SemiBold,
                    TextWrapping = TextWrapping.Wrap
                };
                ThemeService.BindResource(descTitle, TextBlock.ForegroundProperty, "TextPrimaryBrush");
                desc.Children.Add(descTitle);

                var descSub = new TextBlock
                {
                    Text = $"${item.PrecioUnitario:N2} c/u  •  Sub: ${item.Subtotal:N2}",
                    FontSize = 12,
                    FontWeight = FontWeight.SemiBold
                };
                ThemeService.BindResource(descSub, TextBlock.ForegroundProperty, "TextMutedBrush");
                desc.Children.Add(descSub);
                Grid.SetColumn(desc, 0);
                grid.Children.Add(desc);

                var qtyPanel = new StackPanel
                {
                    Orientation = Orientation.Horizontal,
                    Spacing = 6,
                    VerticalAlignment = VerticalAlignment.Center,
                    Margin = new Thickness(8, 0)
                };

                var minusBtn = new Button
                {
                    Content = "-",
                    Width = 26,
                    Height = 26,
                    Padding = new Thickness(0),
                    HorizontalContentAlignment = HorizontalAlignment.Center,
                    VerticalContentAlignment = VerticalAlignment.Center,
                    CornerRadius = new CornerRadius(6)
                };
                ThemeService.BindResource(minusBtn, Button.BackgroundProperty, "SecondaryBtnBgBrush");
                ThemeService.BindResource(minusBtn, Button.ForegroundProperty, "SecondaryBtnFgBrush");
                minusBtn.Click += (_, _) =>
                {
                    if (item.Cantidad > 1) item.Cantidad--;
                    else _carrito.Remove(item);
                    RenderCart();
                };

                var qtyText = new TextBlock
                {
                    Text = item.Cantidad.ToString(),
                    FontWeight = FontWeight.Bold,
                    VerticalAlignment = VerticalAlignment.Center,
                    MinWidth = 20,
                    TextAlignment = TextAlignment.Center
                };
                ThemeService.BindResource(qtyText, TextBlock.ForegroundProperty, "TextPrimaryBrush");

                var plusBtn = new Button
                {
                    Content = "+",
                    Width = 26,
                    Height = 26,
                    Padding = new Thickness(0),
                    HorizontalContentAlignment = HorizontalAlignment.Center,
                    VerticalContentAlignment = VerticalAlignment.Center,
                    CornerRadius = new CornerRadius(6)
                };
                ThemeService.BindResource(plusBtn, Button.BackgroundProperty, "SecondaryBtnBgBrush");
                ThemeService.BindResource(plusBtn, Button.ForegroundProperty, "SecondaryBtnFgBrush");
                plusBtn.Click += (_, _) =>
                {
                    if (item.Cantidad < item.Producto.Stock)
                    {
                        item.Cantidad++;
                        RenderCart();
                    }
                    else
                    {
                        ShowStatus($"Stock máximo disponible: {item.Producto.Stock}", isError: true);
                    }
                };

                qtyPanel.Children.Add(minusBtn);
                qtyPanel.Children.Add(qtyText);
                qtyPanel.Children.Add(plusBtn);
                Grid.SetColumn(qtyPanel, 1);
                grid.Children.Add(qtyPanel);

                var removeBtn = new Button
                {
                    Content = "✕",
                    Width = 26,
                    Height = 26,
                    Padding = new Thickness(0),
                    HorizontalContentAlignment = HorizontalAlignment.Center,
                    VerticalContentAlignment = VerticalAlignment.Center,
                    CornerRadius = new CornerRadius(6)
                };
                ThemeService.BindResource(removeBtn, Button.BackgroundProperty, "DeleteBtnBgBrush");
                ThemeService.BindResource(removeBtn, Button.ForegroundProperty, "AccentRedTextBrush");
                removeBtn.Click += (_, _) =>
                {
                    _carrito.Remove(item);
                    RenderCart();
                };
                Grid.SetColumn(removeBtn, 2);
                grid.Children.Add(removeBtn);

                var cartBorder = new Border
                {
                    BorderThickness = new Thickness(1),
                    CornerRadius = new CornerRadius(8),
                    Padding = new Thickness(10, 8),
                    Child = grid
                };
                ThemeService.BindResource(cartBorder, Border.BackgroundProperty, "InputBgBrush");
                ThemeService.BindResource(cartBorder, Border.BorderBrushProperty, "BorderBrushSubtle");
                CartContainer.Children.Add(cartBorder);
            }
        }

        UpdateTotals();
    }

    private void PaymentField_Changed(object? sender, TextChangedEventArgs e) => UpdateTotals();

    private void MetodoPago_Changed(object? sender, SelectionChangedEventArgs e) => UpdateTotals();

    private void UpdateTotals()
    {
        if (SubtotalText == null || TotalText == null || CambioText == null) return;

        decimal subtotal = _carrito.Sum(c => c.Subtotal);
        decimal descuento = ParseDecimal(DescuentoBox?.Text);
        if (descuento < 0) descuento = 0;
        if (descuento > subtotal) descuento = subtotal;

        decimal total = subtotal - descuento;
        string metodo = (MetodoPagoBox?.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Efectivo";
        decimal recibido = metodo == "Efectivo" ? ParseDecimal(MontoRecibidoBox?.Text) : total;
        decimal cambio = metodo == "Efectivo" ? Math.Max(0m, recibido - total) : 0m;

        if (MontoRecibidoBox != null)
            MontoRecibidoBox.IsEnabled = metodo == "Efectivo";

        SubtotalText.Text = $"${subtotal:N2}";
        TotalText.Text = $"${total:N2}";
        CambioText.Text = $"${cambio:N2}";
    }

    private static decimal ParseDecimal(string? text)
    {
        if (string.IsNullOrWhiteSpace(text)) return 0m;
        return decimal.TryParse(text.Replace(",", "."), NumberStyles.Number, CultureInfo.InvariantCulture, out var val)
            ? val
            : 0m;
    }

    private void Checkout_Click(object? sender, RoutedEventArgs e)
    {
        if (_carrito.Count == 0)
        {
            ShowStatus("Agrega al menos un producto al carrito antes de cobrar.", isError: true);
            return;
        }

        decimal subtotal = _carrito.Sum(c => c.Subtotal);
        decimal descuento = ParseDecimal(DescuentoBox.Text);
        if (descuento < 0 || descuento > subtotal)
        {
            ShowStatus("El descuento no puede ser negativo ni mayor al subtotal.", isError: true);
            return;
        }

        decimal total = subtotal - descuento;
        string metodo = (MetodoPagoBox.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Efectivo";
        decimal recibido = metodo == "Efectivo" ? ParseDecimal(MontoRecibidoBox.Text) : total;

        if (metodo == "Efectivo" && recibido < total)
        {
            ShowStatus($"El monto recibido (${recibido:N2}) es menor al total (${total:N2}).", isError: true);
            return;
        }

        decimal cambio = metodo == "Efectivo" ? recibido - total : 0m;

        var venta = new Venta
        {
            UsuarioId = UserSession.CurrentUser?.Id,
            MetodoPago = metodo,
            Subtotal = subtotal,
            Descuento = descuento,
            Total = total,
            MontoRecibido = recibido,
            Cambio = cambio,
            Estado = "Completada"
        };

        var detalles = _carrito.Select(c => new DetalleVenta
        {
            ProductoId = c.Producto.ProductoId,
            TablaOrigen = c.Producto.TablaOrigen,
            RegistroId = c.Producto.RegistroId,
            Descripcion = c.Producto.Descripcion,
            Cantidad = c.Cantidad,
            PrecioUnitario = c.PrecioUnitario,
            Subtotal = c.Subtotal
        }).ToList();

        try
        {
            string folio = VentasRepository.RegistrarVenta(venta, detalles);
            _carrito.Clear();
            DescuentoBox.Text = "0.00";
            MontoRecibidoBox.Text = "0.00";
            LoadCatalogo();
            RenderCart();
            ShowStatus($"Venta registrada con folio {folio}. Total: ${total:N2} | Cambio: ${cambio:N2}", isError: false);
        }
        catch (Exception ex)
        {
            ShowStatus(ex.Message, isError: true);
        }
    }

    private void ShowStatus(string message, bool isError)
    {
        ThemeService.BindResource(StatusBanner, Border.BackgroundProperty, isError ? "ErrorBannerAltBgBrush" : "SuccessBannerBgBrush");
        ThemeService.BindResource(StatusText, TextBlock.ForegroundProperty, isError ? "ErrorTextBrush" : "SuccessBannerTextBrush");
        StatusText.Text = message;
        StatusBanner.IsVisible = true;
    }

    // ==================== HISTORIAL ====================
    private void RefreshHistorial_Click(object? sender, RoutedEventArgs e) => LoadHistorial();

    private void LoadHistorial()
    {
        if (HistorialContainer == null) return;
        HistorialContainer.Children.Clear();
        DetalleContainer.Children.Clear();
        DetalleTitleText.Text = "Detalle de Venta";

        var ventas = VentasRepository.GetHistorialVentas();
        if (ventas.Count == 0)
        {
            var emptyHist = new TextBlock
            {
                Text = "Aún no hay ventas registradas.",
                Margin = new Thickness(8)
            };
            ThemeService.BindResource(emptyHist, TextBlock.ForegroundProperty, "TextSubtleBrush");
            HistorialContainer.Children.Add(emptyHist);
            return;
        }

        foreach (var v in ventas)
        {
            var grid = new Grid { ColumnDefinitions = new ColumnDefinitions("*, Auto") };

            var left = new StackPanel { Spacing = 2 };
            var folioTb = new TextBlock
            {
                Text = $"{v.Folio}  •  {v.MetodoPago}",
                FontWeight = FontWeight.Bold,
                FontSize = 13
            };
            ThemeService.BindResource(folioTb, TextBlock.ForegroundProperty, "TextPrimaryBrush");
            left.Children.Add(folioTb);

            var fechaTb = new TextBlock
            {
                Text = v.Fecha,
                FontSize = 12,
                FontWeight = FontWeight.SemiBold
            };
            ThemeService.BindResource(fechaTb, TextBlock.ForegroundProperty, "TextMutedBrush");
            left.Children.Add(fechaTb);
            Grid.SetColumn(left, 0);
            grid.Children.Add(left);

            var right = new StackPanel { Spacing = 2, HorizontalAlignment = HorizontalAlignment.Right };
            var totalTb = new TextBlock
            {
                Text = $"${v.Total:N2}",
                FontWeight = FontWeight.Bold,
                FontSize = 14,
                HorizontalAlignment = HorizontalAlignment.Right
            };
            ThemeService.BindResource(totalTb, TextBlock.ForegroundProperty, "AccentGreenTextBrush");
            right.Children.Add(totalTb);
            if (v.Descuento > 0)
            {
                var descTb = new TextBlock
                {
                    Text = $"Desc: -${v.Descuento:N2}",
                    FontSize = 11,
                    HorizontalAlignment = HorizontalAlignment.Right
                };
                ThemeService.BindResource(descTb, TextBlock.ForegroundProperty, "AccentAmberTextBrush");
                right.Children.Add(descTb);
            }
            Grid.SetColumn(right, 1);
            grid.Children.Add(right);

            var btn = new Button
            {
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(8),
                Padding = new Thickness(12, 10),
                HorizontalAlignment = HorizontalAlignment.Stretch,
                HorizontalContentAlignment = HorizontalAlignment.Stretch,
                Content = grid
            };
            ThemeService.BindResource(btn, Button.BackgroundProperty, "InputBgBrush");
            ThemeService.BindResource(btn, Button.BorderBrushProperty, "BorderBrushSubtle");
            btn.Click += (_, _) => LoadDetalleVenta(v);

            HistorialContainer.Children.Add(btn);
        }
    }

    private void LoadDetalleVenta(Venta venta)
    {
        DetalleTitleText.Text = $"Detalle: {venta.Folio}";
        DetalleContainer.Children.Clear();

        var detalles = VentasRepository.GetDetallesVenta(venta.Id);
        foreach (var d in detalles)
        {
            var grid = new Grid { ColumnDefinitions = new ColumnDefinitions("*, Auto") };
            var left = new StackPanel { Spacing = 2 };
            var detDesc = new TextBlock
            {
                Text = d.Descripcion,
                FontSize = 12,
                FontWeight = FontWeight.SemiBold,
                TextWrapping = TextWrapping.Wrap
            };
            ThemeService.BindResource(detDesc, TextBlock.ForegroundProperty, "TextPrimaryBrush");
            left.Children.Add(detDesc);

            var detQty = new TextBlock
            {
                Text = $"{d.Cantidad} x ${d.PrecioUnitario:N2}",
                FontSize = 12,
                FontWeight = FontWeight.SemiBold
            };
            ThemeService.BindResource(detQty, TextBlock.ForegroundProperty, "TextMutedBrush");
            left.Children.Add(detQty);
            Grid.SetColumn(left, 0);
            grid.Children.Add(left);

            var sub = new TextBlock
            {
                Text = $"${d.Subtotal:N2}",
                FontWeight = FontWeight.Bold,
                VerticalAlignment = VerticalAlignment.Center
            };
            ThemeService.BindResource(sub, TextBlock.ForegroundProperty, "AccentBlueTextBrush");
            Grid.SetColumn(sub, 1);
            grid.Children.Add(sub);

            var detBorder = new Border
            {
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(8),
                Padding = new Thickness(10, 8),
                Child = grid
            };
            ThemeService.BindResource(detBorder, Border.BackgroundProperty, "InputBgBrush");
            ThemeService.BindResource(detBorder, Border.BorderBrushProperty, "BorderBrushSubtle");
            DetalleContainer.Children.Add(detBorder);
        }
    }
}
