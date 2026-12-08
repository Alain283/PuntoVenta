using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using PuntoVenta.Services;

namespace PuntoVenta.Views.Components;

public enum FieldKind
{
    Text,
    Integer,
    Decimal,
    Choice
}

public class CrudColumn
{
    public string Header { get; init; } = string.Empty;
    public double WidthStar { get; init; } = 1.0;
    public double? FixedWidth { get; init; }
    public Func<object, string> ValueSelector { get; init; } = _ => string.Empty;
}

public class CrudField
{
    public string Key { get; init; } = string.Empty;
    public string Label { get; init; } = string.Empty;
    public FieldKind Kind { get; init; } = FieldKind.Text;
    public bool Required { get; init; } = true;
    public string? DefaultValue { get; init; }
    public string[] Choices { get; init; } = Array.Empty<string>();
    public Func<object, string> Getter { get; init; } = _ => string.Empty;
}

public class CrudConfig
{
    public string Title { get; init; } = string.Empty;
    public string Subtitle { get; init; } = string.Empty;
    public string AddButtonText { get; init; } = "+ Agregar";
    public string IconData { get; init; } = string.Empty;
    public string IconColor { get; init; } = "#60A5FA";
    public string IconBadgeBackground { get; init; } = "#1E2A44";
    public List<CrudColumn> Columns { get; init; } = new();
    public List<CrudField> Fields { get; init; } = new();
    public Func<List<object>> LoadItems { get; init; } = () => new();
    public Action<object?, Dictionary<string, string>> SaveItem { get; init; } = (_, _) => { };
    public Action<object> DeleteItem { get; init; } = _ => { };
    public Func<object, string> DescribeItem { get; init; } = _ => "este registro";
    public bool RequireAdminPasswordOnEdit { get; init; } = false;
    public bool CanAdd { get; init; } = true;
    public bool CanEdit { get; init; } = true;
    public bool CanDelete { get; init; } = true;
    public string? ReadOnlyNotice { get; init; }
    public Func<object, string>? SkuSelector { get; init; }
    public Func<object, int>? StockSelector { get; init; }
    public Action<object, int>? AddStockToExisting { get; init; }
}

public partial class CrudTableView : UserControl
{
    private enum PendingAuthAction
    {
        None,
        Edit,
        Delete
    }

    private CrudConfig? _config;
    private List<object> _allItems = new();
    private object? _editingItem;
    private object? _matchedSkuItem;
    private object? _pendingDeleteItem;
    private bool _isAutoFilling;
    private Dictionary<string, string>? _pendingEditValues;
    private PendingAuthAction _pendingAuthAction = PendingAuthAction.None;
    private int _adminFailedAttempts;
    private bool _isAdminPasswordVisible;
    private readonly Dictionary<string, Control> _fieldControls = new();

    public CrudTableView()
    {
        InitializeComponent();
    }

    public void Configure(CrudConfig config)
    {
        _config = config;

        TitleText.Text = config.Title;
        SubtitleText.Text = config.Subtitle;
        AddButton.Content = config.AddButtonText;
        AddButton.IsVisible = config.CanAdd;

        if (!string.IsNullOrWhiteSpace(config.ReadOnlyNotice))
        {
            NoticeBannerText.Text = config.ReadOnlyNotice;
            NoticeBanner.IsVisible = true;
        }

        if (!string.IsNullOrWhiteSpace(config.IconData))
        {
            HeaderIcon.Data = Geometry.Parse(config.IconData);
        }
        ThemeService.BindResource(HeaderIcon, PathIcon.ForegroundProperty, MapIconColorKey(config.IconColor));
        ThemeService.BindResource(IconBadge, Border.BackgroundProperty, MapIconBadgeKey(config.IconBadgeBackground));

        BuildHeader();
        BuildFormFields();
        ReloadData();
    }

    private static string MapIconColorKey(string hex) => hex.ToUpperInvariant() switch
    {
        "#C084FC" => "AccentPurpleTextBrush",
        "#34D399" => "AccentGreenTextBrush",
        "#FBBF24" => "AccentAmberTextBrush",
        "#F87171" => "AccentRedTextBrush",
        _ => "AccentBlueTextBrush"
    };

    private static string MapIconBadgeKey(string hex) => hex.ToUpperInvariant() switch
    {
        "#2D1E44" => "BadgePurpleBgBrush",
        "#1E3836" => "BadgeGreenBgBrush",
        "#422E1A" => "BadgeAmberBgBrush",
        "#14332B" => "BadgeTealBgBrush",
        _ => "BadgeBlueBgBrush"
    };

    private ColumnDefinitions CreateColumnDefinitions()
    {
        var defs = new ColumnDefinitions();
        if (_config == null) return defs;

        foreach (var col in _config.Columns)
        {
            defs.Add(col.FixedWidth.HasValue
                ? new ColumnDefinition(col.FixedWidth.Value, GridUnitType.Pixel)
                : new ColumnDefinition(col.WidthStar, GridUnitType.Star));
        }

        if (_config.CanEdit || _config.CanDelete)
        {
            // Columna fija para botones de Editar / Eliminar
            defs.Add(new ColumnDefinition(170, GridUnitType.Pixel));
        }
        return defs;
    }

    private void BuildHeader()
    {
        if (_config == null) return;

        TableHeaderGrid.ColumnDefinitions = CreateColumnDefinitions();
        TableHeaderGrid.Children.Clear();

        for (int i = 0; i < _config.Columns.Count; i++)
        {
            var tb = new TextBlock
            {
                Text = _config.Columns[i].Header.ToUpperInvariant(),
                FontSize = 12,
                FontWeight = FontWeight.Bold,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(4, 0)
            };
            ThemeService.BindResource(tb, TextBlock.ForegroundProperty, "TextMutedBrush");
            Grid.SetColumn(tb, i);
            TableHeaderGrid.Children.Add(tb);
        }

        if (_config.CanEdit || _config.CanDelete)
        {
            var actionsHeader = new TextBlock
            {
                Text = "ACCIONES",
                FontSize = 12,
                FontWeight = FontWeight.Bold,
                HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(4, 0)
            };
            ThemeService.BindResource(actionsHeader, TextBlock.ForegroundProperty, "TextMutedBrush");
            Grid.SetColumn(actionsHeader, _config.Columns.Count);
            TableHeaderGrid.Children.Add(actionsHeader);
        }
    }

    private void BuildFormFields()
    {
        if (_config == null) return;

        FormFieldsPanel.Children.Clear();
        _fieldControls.Clear();

        foreach (var field in _config.Fields)
        {
            var container = new StackPanel
            {
                Spacing = 6,
                Width = 220,
                Margin = new Thickness(0, 0, 14, 10)
            };

            var labelTb = new TextBlock
            {
                Text = field.Label,
                FontSize = 13,
                FontWeight = FontWeight.Bold
            };
            ThemeService.BindResource(labelTb, TextBlock.ForegroundProperty, "TextSecondaryBrush");
            container.Children.Add(labelTb);

            Control input;
            if (field.Kind == FieldKind.Choice)
            {
                var combo = new ComboBox
                {
                    ItemsSource = field.Choices,
                    SelectedIndex = field.Choices.Length > 0 ? 0 : -1,
                    HorizontalAlignment = HorizontalAlignment.Stretch,
                    CornerRadius = new CornerRadius(8)
                };
                ThemeService.BindResource(combo, ComboBox.BackgroundProperty, "InputBgBrush");
                ThemeService.BindResource(combo, ComboBox.BorderBrushProperty, "BorderBrushStrong");
                ThemeService.BindResource(combo, ComboBox.ForegroundProperty, "TextPrimaryBrush");
                input = combo;
            }
            else
            {
                var tb = new TextBox
                {
                    PlaceholderText = field.Kind switch
                    {
                        FieldKind.Integer => "Ej. 32",
                        FieldKind.Decimal => "Ej. 450.00",
                        _ => $"Ingresa {field.Label.ToLowerInvariant()}"
                    },
                    CornerRadius = new CornerRadius(8),
                    Padding = new Thickness(10, 8)
                };
                ThemeService.BindResource(tb, TextBox.BackgroundProperty, "InputBgBrush");
                ThemeService.BindResource(tb, TextBox.BorderBrushProperty, "BorderBrushStrong");
                ThemeService.BindResource(tb, TextBox.ForegroundProperty, "TextPrimaryBrush");
                if (field.Key == "codigo")
                {
                    tb.TextChanged += SkuTextBox_TextChanged;
                }
                input = tb;
            }

            _fieldControls[field.Key] = input;
            container.Children.Add(input);
            FormFieldsPanel.Children.Add(container);
        }
    }

    public void ReloadData()
    {
        if (_config == null) return;
        _allItems = _config.LoadItems();
        RenderRows();
    }

    private void RenderRows()
    {
        if (_config == null) return;

        string filter = SearchBox.Text?.Trim() ?? string.Empty;
        var filtered = string.IsNullOrEmpty(filter)
            ? _allItems
            : _allItems.Where(item => _config.Columns.Any(c =>
                c.ValueSelector(item).Contains(filter, StringComparison.OrdinalIgnoreCase))).ToList();

        CountText.Text = filtered.Count == 1 ? "1 registro" : $"{filtered.Count} registros";
        RowsContainer.Children.Clear();
        EmptyText.IsVisible = filtered.Count == 0;

        for (int rowIndex = 0; rowIndex < filtered.Count; rowIndex++)
        {
            var item = filtered[rowIndex];
            var rowGrid = new Grid
            {
                ColumnDefinitions = CreateColumnDefinitions()
            };

            for (int colIndex = 0; colIndex < _config.Columns.Count; colIndex++)
            {
                var cellText = new TextBlock
                {
                    Text = _config.Columns[colIndex].ValueSelector(item),
                    FontSize = 13.5,
                    FontWeight = FontWeight.SemiBold,
                    VerticalAlignment = VerticalAlignment.Center,
                    TextTrimming = TextTrimming.CharacterEllipsis,
                    Margin = new Thickness(4, 0)
                };
                ThemeService.BindResource(cellText, TextBlock.ForegroundProperty, colIndex == 0 ? "TextMutedBrush" : "TextPrimaryBrush");
                Grid.SetColumn(cellText, colIndex);
                rowGrid.Children.Add(cellText);
            }

            if (_config.CanEdit || _config.CanDelete)
            {
                var actionsPanel = new StackPanel
                {
                    Orientation = Orientation.Horizontal,
                    Spacing = 8,
                    HorizontalAlignment = HorizontalAlignment.Right,
                    VerticalAlignment = VerticalAlignment.Center
                };

                if (_config.CanEdit)
                {
                    var editBtn = new Button
                    {
                        Content = "Editar",
                        Classes = { "editRowBtn" }
                    };
                    editBtn.Click += (_, _) => OpenEditForm(item);
                    actionsPanel.Children.Add(editBtn);
                }

                if (_config.CanDelete)
                {
                    var deleteBtn = new Button
                    {
                        Content = "Eliminar",
                        Classes = { "deleteRowBtn" }
                    };
                    deleteBtn.Click += (_, _) => RequestDelete(item);
                    actionsPanel.Children.Add(deleteBtn);
                }

                Grid.SetColumn(actionsPanel, _config.Columns.Count);
                rowGrid.Children.Add(actionsPanel);
            }

            var rowBorder = new Border
            {
                BorderThickness = new Thickness(0, 0, 0, 1),
                Padding = new Thickness(16, 10),
                Child = rowGrid
            };
            ThemeService.BindResource(rowBorder, Border.BackgroundProperty, rowIndex % 2 == 0 ? "CardBgBrush" : "CardAltBgBrush");
            ThemeService.BindResource(rowBorder, Border.BorderBrushProperty, "BorderBrushSubtle");

            RowsContainer.Children.Add(rowBorder);
        }
    }

    private void OpenAddForm()
    {
        if (_config == null || !_config.CanAdd) return;
        _editingItem = null;
        _matchedSkuItem = null;
        _pendingEditValues = null;
        _adminFailedAttempts = 0;
        AdminAuthPanel.IsVisible = false;
        NoticeBanner.IsVisible = false;
        DeleteConfirmPanel.IsVisible = false;
        FormErrorBorder.IsVisible = false;
        SkuStatusBorder.IsVisible = false;
        FormTitleText.Text = "Agregar nuevo registro";

        _isAutoFilling = true;
        try
        {
            foreach (var field in _config.Fields)
            {
                if (_fieldControls[field.Key] is TextBox tb)
                    tb.Text = field.DefaultValue ?? string.Empty;
                else if (_fieldControls[field.Key] is ComboBox cb && cb.ItemCount > 0)
                    cb.SelectedIndex = 0;
            }
        }
        finally
        {
            _isAutoFilling = false;
        }

        FormPanel.IsVisible = true;
    }

    private void OpenEditForm(object item)
    {
        if (_config == null || !_config.CanEdit) return;
        _editingItem = item;
        _matchedSkuItem = null;
        _pendingEditValues = null;
        _adminFailedAttempts = 0;
        AdminAuthPanel.IsVisible = false;
        NoticeBanner.IsVisible = false;
        DeleteConfirmPanel.IsVisible = false;
        FormErrorBorder.IsVisible = false;
        SkuStatusBorder.IsVisible = false;
        FormTitleText.Text = $"Editar {_config.DescribeItem(item)}";

        _isAutoFilling = true;
        try
        {
            foreach (var field in _config.Fields)
            {
                string val = field.Getter(item);
                if (_fieldControls[field.Key] is TextBox tb)
                {
                    tb.Text = val;
                }
                else if (_fieldControls[field.Key] is ComboBox cb)
                {
                    int idx = Array.IndexOf(field.Choices, val);
                    cb.SelectedIndex = idx >= 0 ? idx : 0;
                }
            }
        }
        finally
        {
            _isAutoFilling = false;
        }

        FormPanel.IsVisible = true;
    }

    private void SkuTextBox_TextChanged(object? sender, TextChangedEventArgs e)
    {
        if (_isAutoFilling || _config == null || _config.SkuSelector == null || _editingItem != null)
            return;

        string sku = (sender as TextBox)?.Text?.Trim() ?? string.Empty;
        if (string.IsNullOrEmpty(sku))
        {
            _matchedSkuItem = null;
            SkuStatusBorder.IsVisible = false;
            return;
        }

        var match = _allItems.FirstOrDefault(item =>
        {
            string existingSku = _config.SkuSelector(item)?.Trim() ?? string.Empty;
            return !string.IsNullOrEmpty(existingSku) &&
                   string.Equals(existingSku, sku, StringComparison.OrdinalIgnoreCase);
        });

        _matchedSkuItem = match;

        if (match != null)
        {
            _isAutoFilling = true;
            try
            {
                foreach (var field in _config.Fields)
                {
                    if (field.Key == "codigo" || field.Key == "stock")
                        continue;

                    string val = field.Getter(match);
                    if (_fieldControls[field.Key] is TextBox tb)
                    {
                        tb.Text = val;
                    }
                    else if (_fieldControls[field.Key] is ComboBox cb)
                    {
                        int idx = Array.IndexOf(field.Choices, val);
                        cb.SelectedIndex = idx >= 0 ? idx : 0;
                    }
                }
            }
            finally
            {
                _isAutoFilling = false;
            }

            int currentStock = _config.StockSelector?.Invoke(match) ?? 0;
            ThemeService.BindResource(SkuStatusBorder, Border.BackgroundProperty, "InfoBannerBgBrush");
            ThemeService.BindResource(SkuStatusBorder, Border.BorderBrushProperty, "InfoBannerBorderBrush");
            ThemeService.BindResource(SkuStatusText, TextBlock.ForegroundProperty, "InfoBannerTextBrush");
            SkuStatusText.Text = $"Código/SKU existente ({_config.DescribeItem(match)}). Stock actual: {currentStock}. Al guardar se sumará al stock existente.";
            SkuStatusBorder.IsVisible = true;
        }
        else
        {
            ThemeService.BindResource(SkuStatusBorder, Border.BackgroundProperty, "ErrorBannerBgBrush");
            ThemeService.BindResource(SkuStatusBorder, Border.BorderBrushProperty, "ErrorBorderBrush");
            ThemeService.BindResource(SkuStatusText, TextBlock.ForegroundProperty, "AccentRedTextBrush");
            SkuStatusText.Text = "Código/SKU nuevo: se está agregando un nuevo producto al inventario.";
            SkuStatusBorder.IsVisible = true;
        }
    }

    private void RequestDelete(object item)
    {
        if (_config == null || !_config.CanDelete) return;
        _pendingDeleteItem = item;
        _pendingAuthAction = PendingAuthAction.None;
        _adminFailedAttempts = 0;
        AdminAuthPanel.IsVisible = false;
        NoticeBanner.IsVisible = false;
        FormPanel.IsVisible = false;
        DeleteConfirmText.Text = $"¿Seguro que deseas eliminar {_config.DescribeItem(item)}?";
        DeleteConfirmPanel.IsVisible = true;
    }

    private void SearchBox_TextChanged(object? sender, TextChangedEventArgs e) => RenderRows();

    private void RefreshButton_Click(object? sender, RoutedEventArgs e) => ReloadData();

    private void AddButton_Click(object? sender, RoutedEventArgs e) => OpenAddForm();

    private void CancelForm_Click(object? sender, RoutedEventArgs e)
    {
        FormPanel.IsVisible = false;
        AdminAuthPanel.IsVisible = false;
        FormErrorBorder.IsVisible = false;
        _editingItem = null;
        _pendingEditValues = null;
        _adminFailedAttempts = 0;
    }

    private void SaveForm_Click(object? sender, RoutedEventArgs e)
    {
        if (_config == null) return;
        if ((_editingItem == null && !_config.CanAdd) || (_editingItem != null && !_config.CanEdit)) return;

        var values = new Dictionary<string, string>();
        foreach (var field in _config.Fields)
        {
            string raw = _fieldControls[field.Key] switch
            {
                TextBox tb => tb.Text?.Trim() ?? string.Empty,
                ComboBox cb => cb.SelectedItem?.ToString() ?? string.Empty,
                _ => string.Empty
            };

            if (field.Required && string.IsNullOrWhiteSpace(raw))
            {
                ShowFormError($"El campo \"{field.Label}\" es obligatorio.");
                return;
            }

            if (field.Kind == FieldKind.Integer && !int.TryParse(raw, out _))
            {
                ShowFormError($"El campo \"{field.Label}\" debe ser un número entero válido.");
                return;
            }

            if (field.Kind == FieldKind.Decimal)
            {
                if (!decimal.TryParse(raw.Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out decimal decVal) || decVal < 0)
                {
                    ShowFormError($"El campo \"{field.Label}\" debe ser un precio válido (mayor o igual a 0).");
                    return;
                }
                raw = decVal.ToString(CultureInfo.InvariantCulture);
            }

            values[field.Key] = raw;
        }

        if (_config.RequireAdminPasswordOnEdit && _editingItem != null)
        {
            _pendingEditValues = values;
            OpenAdminAuthPrompt(
                PendingAuthAction.Edit,
                "Ingresa la contraseña del administrador para guardar los cambios del producto. Después de 3 intentos fallidos los cambios se descartarán.",
                "Confirmar y Guardar");
            return;
        }

        ExecuteSave(values);
    }

    private void OpenAdminAuthPrompt(PendingAuthAction action, string subtitle, string confirmButtonText)
    {
        _pendingAuthAction = action;
        _adminFailedAttempts = 0;
        FormErrorBorder.IsVisible = false;
        AdminPasswordBox.Text = string.Empty;
        ResetAdminPasswordVisibility();
        AdminAuthErrorBorder.IsVisible = false;
        AdminAuthSubtitleText.Text = subtitle;
        AdminAuthConfirmBtn.Content = confirmButtonText;
        AdminAuthPanel.IsVisible = true;
        AdminPasswordBox.Focus();
    }

    private void ResetAdminPasswordVisibility()
    {
        _isAdminPasswordVisible = false;
        AdminPasswordBox.PasswordChar = '•';
        AdminPasswordBox.RevealPassword = false;
        AdminEyeOpenIcon.IsVisible = true;
        AdminEyeOffIcon.IsVisible = false;
        ToolTip.SetTip(ToggleAdminPasswordBtn, "Mostrar contraseña");
    }

    private void ToggleAdminPassword_OnClick(object? sender, RoutedEventArgs e)
    {
        _isAdminPasswordVisible = !_isAdminPasswordVisible;

        string? currentText = AdminPasswordBox.Text;
        int caret = AdminPasswordBox.CaretIndex;

        AdminPasswordBox.PasswordChar = _isAdminPasswordVisible ? '\0' : '•';
        AdminPasswordBox.RevealPassword = _isAdminPasswordVisible;

        if (!string.IsNullOrEmpty(currentText))
        {
            AdminPasswordBox.Text = string.Empty;
            AdminPasswordBox.Text = currentText;
            AdminPasswordBox.CaretIndex = caret;
        }

        AdminEyeOpenIcon.IsVisible = !_isAdminPasswordVisible;
        AdminEyeOffIcon.IsVisible = _isAdminPasswordVisible;
        ToolTip.SetTip(ToggleAdminPasswordBtn, _isAdminPasswordVisible ? "Ocultar contraseña" : "Mostrar contraseña");
        AdminPasswordBox.Focus();
    }

    private void ExecuteSave(Dictionary<string, string> values)
    {
        if (_config == null) return;

        try
        {
            if (_editingItem == null && _matchedSkuItem != null && _config.AddStockToExisting != null)
            {
                int addedStock = int.Parse(values["stock"]);
                if (addedStock <= 0)
                {
                    ShowFormError("La cantidad de stock a agregar debe ser mayor a 0.");
                    return;
                }
                _config.AddStockToExisting(_matchedSkuItem, addedStock);
            }
            else
            {
                _config.SaveItem(_editingItem, values);
            }

            FormPanel.IsVisible = false;
            AdminAuthPanel.IsVisible = false;
            FormErrorBorder.IsVisible = false;
            SkuStatusBorder.IsVisible = false;
            AdminAuthErrorBorder.IsVisible = false;
            AdminPasswordBox.Text = string.Empty;
            ResetAdminPasswordVisibility();
            _editingItem = null;
            _matchedSkuItem = null;
            _pendingEditValues = null;
            _pendingAuthAction = PendingAuthAction.None;
            _adminFailedAttempts = 0;
            ReloadData();
        }
        catch (Exception ex)
        {
            AdminAuthPanel.IsVisible = false;
            _pendingAuthAction = PendingAuthAction.None;
            ShowFormError($"No se pudo guardar: {ex.Message}");
        }
    }

    private void ConfirmAdminAuth_Click(object? sender, RoutedEventArgs e) => VerifyAndExecuteAuth();

    private void AdminPasswordBox_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            VerifyAndExecuteAuth();
        }
    }

    private void VerifyAndExecuteAuth()
    {
        if (_pendingAuthAction == PendingAuthAction.None) return;

        string password = AdminPasswordBox.Text ?? string.Empty;
        if (Authenticate.VerifyAdminPassword(password))
        {
            if (_pendingAuthAction == PendingAuthAction.Edit && _pendingEditValues != null)
            {
                ExecuteSave(_pendingEditValues);
            }
            else if (_pendingAuthAction == PendingAuthAction.Delete)
            {
                ExecuteDelete();
            }
            return;
        }

        _adminFailedAttempts++;
        AdminPasswordBox.Text = string.Empty;

        if (_adminFailedAttempts >= 3)
        {
            var failedAction = _pendingAuthAction;
            FormPanel.IsVisible = false;
            DeleteConfirmPanel.IsVisible = false;
            AdminAuthPanel.IsVisible = false;
            FormErrorBorder.IsVisible = false;
            AdminAuthErrorBorder.IsVisible = false;
            ResetAdminPasswordVisibility();
            _editingItem = null;
            _pendingEditValues = null;
            _pendingDeleteItem = null;
            _pendingAuthAction = PendingAuthAction.None;
            _adminFailedAttempts = 0;

            NoticeBannerText.Text = failedAction == PendingAuthAction.Delete
                ? "Se canceló la eliminación: la contraseña de administrador fue incorrecta 3 veces seguidas."
                : "Se descartaron los cambios: la contraseña de administrador fue incorrecta 3 veces seguidas.";
            NoticeBanner.IsVisible = true;
            return;
        }

        AdminAuthErrorText.Text = $"Contraseña de administrador incorrecta. Intento {_adminFailedAttempts} de 3.";
        AdminAuthErrorBorder.IsVisible = true;
        AdminPasswordBox.Focus();
    }

    private void CancelAdminAuth_Click(object? sender, RoutedEventArgs e)
    {
        AdminAuthPanel.IsVisible = false;
        AdminAuthErrorBorder.IsVisible = false;
        AdminPasswordBox.Text = string.Empty;
        ResetAdminPasswordVisibility();
        _pendingEditValues = null;
        _pendingAuthAction = PendingAuthAction.None;
        _adminFailedAttempts = 0;
    }

    private void CloseNoticeBanner_Click(object? sender, RoutedEventArgs e)
    {
        NoticeBanner.IsVisible = false;
    }

    private void ShowFormError(string message)
    {
        FormErrorText.Text = message;
        FormErrorBorder.IsVisible = true;
    }

    private void CancelDelete_Click(object? sender, RoutedEventArgs e)
    {
        DeleteConfirmPanel.IsVisible = false;
        AdminAuthPanel.IsVisible = false;
        _pendingDeleteItem = null;
        _pendingAuthAction = PendingAuthAction.None;
        _adminFailedAttempts = 0;
    }

    private void ConfirmDelete_Click(object? sender, RoutedEventArgs e)
    {
        if (_config == null || _pendingDeleteItem == null || !_config.CanDelete) return;

        if (_config.RequireAdminPasswordOnEdit)
        {
            OpenAdminAuthPrompt(
                PendingAuthAction.Delete,
                "Ingresa la contraseña del administrador para eliminar el producto. Después de 3 intentos fallidos la eliminación se cancelará.",
                "Confirmar y Eliminar");
            return;
        }

        ExecuteDelete();
    }

    private void ExecuteDelete()
    {
        if (_config == null || _pendingDeleteItem == null) return;
        try
        {
            _config.DeleteItem(_pendingDeleteItem);
            DeleteConfirmPanel.IsVisible = false;
            AdminAuthPanel.IsVisible = false;
            AdminAuthErrorBorder.IsVisible = false;
            AdminPasswordBox.Text = string.Empty;
            ResetAdminPasswordVisibility();
            _pendingDeleteItem = null;
            _pendingAuthAction = PendingAuthAction.None;
            _adminFailedAttempts = 0;
            ReloadData();
        }
        catch (Exception ex)
        {
            DeleteConfirmPanel.IsVisible = false;
            AdminAuthPanel.IsVisible = false;
            _pendingDeleteItem = null;
            _pendingAuthAction = PendingAuthAction.None;
            _adminFailedAttempts = 0;
            NoticeBannerText.Text = $"No se pudo eliminar: {ex.Message}";
            NoticeBanner.IsVisible = true;
        }
    }
}
