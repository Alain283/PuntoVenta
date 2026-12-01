using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;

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
}

public partial class CrudTableView : UserControl
{
    private CrudConfig? _config;
    private List<object> _allItems = new();
    private object? _editingItem;
    private object? _pendingDeleteItem;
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

        if (!string.IsNullOrWhiteSpace(config.IconData))
        {
            HeaderIcon.Data = Geometry.Parse(config.IconData);
        }
        HeaderIcon.Foreground = Brush.Parse(config.IconColor);
        IconBadge.Background = Brush.Parse(config.IconBadgeBackground);

        BuildHeader();
        BuildFormFields();
        ReloadData();
    }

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

        // Columna fija para botones de Editar / Eliminar
        defs.Add(new ColumnDefinition(170, GridUnitType.Pixel));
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
                Foreground = Brush.Parse("#94A3B8"),
                FontSize = 11,
                FontWeight = FontWeight.Bold,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(4, 0)
            };
            Grid.SetColumn(tb, i);
            TableHeaderGrid.Children.Add(tb);
        }

        var actionsHeader = new TextBlock
        {
            Text = "ACCIONES",
            Foreground = Brush.Parse("#94A3B8"),
            FontSize = 11,
            FontWeight = FontWeight.Bold,
            HorizontalAlignment = HorizontalAlignment.Right,
            VerticalAlignment = VerticalAlignment.Center,
            Margin = new Thickness(4, 0)
        };
        Grid.SetColumn(actionsHeader, _config.Columns.Count);
        TableHeaderGrid.Children.Add(actionsHeader);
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

            container.Children.Add(new TextBlock
            {
                Text = field.Label,
                Foreground = Brush.Parse("#CBD5E1"),
                FontSize = 12,
                FontWeight = FontWeight.SemiBold
            });

            Control input;
            if (field.Kind == FieldKind.Choice)
            {
                var combo = new ComboBox
                {
                    ItemsSource = field.Choices,
                    SelectedIndex = field.Choices.Length > 0 ? 0 : -1,
                    HorizontalAlignment = HorizontalAlignment.Stretch,
                    Background = Brush.Parse("#0B111E"),
                    BorderBrush = Brush.Parse("#334155"),
                    Foreground = Brushes.White,
                    CornerRadius = new CornerRadius(8)
                };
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
                    Background = Brush.Parse("#0B111E"),
                    BorderBrush = Brush.Parse("#334155"),
                    Foreground = Brushes.White,
                    CornerRadius = new CornerRadius(8),
                    Padding = new Thickness(10, 8)
                };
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
                    Foreground = colIndex == 0 ? Brush.Parse("#94A3B8") : Brushes.White,
                    FontSize = 13,
                    VerticalAlignment = VerticalAlignment.Center,
                    TextTrimming = TextTrimming.CharacterEllipsis,
                    Margin = new Thickness(4, 0)
                };
                Grid.SetColumn(cellText, colIndex);
                rowGrid.Children.Add(cellText);
            }

            var actionsPanel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Spacing = 8,
                HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment = VerticalAlignment.Center
            };

            var editBtn = new Button
            {
                Content = "Editar",
                Classes = { "editRowBtn" }
            };
            editBtn.Click += (_, _) => OpenEditForm(item);

            var deleteBtn = new Button
            {
                Content = "Eliminar",
                Classes = { "deleteRowBtn" }
            };
            deleteBtn.Click += (_, _) => RequestDelete(item);

            actionsPanel.Children.Add(editBtn);
            actionsPanel.Children.Add(deleteBtn);

            Grid.SetColumn(actionsPanel, _config.Columns.Count);
            rowGrid.Children.Add(actionsPanel);

            var rowBorder = new Border
            {
                Background = rowIndex % 2 == 0 ? Brush.Parse("#111722") : Brush.Parse("#141C2B"),
                BorderBrush = Brush.Parse("#1E293B"),
                BorderThickness = new Thickness(0, 0, 0, 1),
                Padding = new Thickness(16, 10),
                Child = rowGrid
            };

            RowsContainer.Children.Add(rowBorder);
        }
    }

    private void OpenAddForm()
    {
        if (_config == null) return;
        _editingItem = null;
        DeleteConfirmPanel.IsVisible = false;
        FormErrorBorder.IsVisible = false;
        FormTitleText.Text = "Agregar nuevo registro";

        foreach (var field in _config.Fields)
        {
            if (_fieldControls[field.Key] is TextBox tb)
                tb.Text = string.Empty;
            else if (_fieldControls[field.Key] is ComboBox cb && cb.ItemCount > 0)
                cb.SelectedIndex = 0;
        }

        FormPanel.IsVisible = true;
    }

    private void OpenEditForm(object item)
    {
        if (_config == null) return;
        _editingItem = item;
        DeleteConfirmPanel.IsVisible = false;
        FormErrorBorder.IsVisible = false;
        FormTitleText.Text = $"Editar {_config.DescribeItem(item)}";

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

        FormPanel.IsVisible = true;
    }

    private void RequestDelete(object item)
    {
        if (_config == null) return;
        _pendingDeleteItem = item;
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
        FormErrorBorder.IsVisible = false;
        _editingItem = null;
    }

    private void SaveForm_Click(object? sender, RoutedEventArgs e)
    {
        if (_config == null) return;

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

        try
        {
            _config.SaveItem(_editingItem, values);
            FormPanel.IsVisible = false;
            FormErrorBorder.IsVisible = false;
            _editingItem = null;
            ReloadData();
        }
        catch (Exception ex)
        {
            ShowFormError($"No se pudo guardar: {ex.Message}");
        }
    }

    private void ShowFormError(string message)
    {
        FormErrorText.Text = message;
        FormErrorBorder.IsVisible = true;
    }

    private void CancelDelete_Click(object? sender, RoutedEventArgs e)
    {
        DeleteConfirmPanel.IsVisible = false;
        _pendingDeleteItem = null;
    }

    private void ConfirmDelete_Click(object? sender, RoutedEventArgs e)
    {
        if (_config == null || _pendingDeleteItem == null) return;
        try
        {
            _config.DeleteItem(_pendingDeleteItem);
            DeleteConfirmPanel.IsVisible = false;
            _pendingDeleteItem = null;
            ReloadData();
        }
        catch (Exception ex)
        {
            DeleteConfirmPanel.IsVisible = false;
            ShowFormError($"No se pudo eliminar: {ex.Message}");
            FormPanel.IsVisible = true;
        }
    }
}
