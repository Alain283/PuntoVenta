using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using Avalonia.VisualTree;
using PuntoVenta.Models;
using PuntoVenta.Services;

namespace PuntoVenta.Views.Components;

public enum FieldKind
{
    Text,
    Integer,
    Byte,
    Decimal,
    Choice,
    Image
}

public class CrudColumn
{
    public string Header { get; init; } = string.Empty;
    public double WidthStar { get; init; } = 1.0;
    public double? FixedWidth { get; init; }
    public double? MinWidth { get; init; }
    public double? MaxWidth { get; init; }
    public bool AutoFit { get; init; } = false;
    public bool IsImage { get; init; } = false;
    public bool IsCart { get; init; } = false;
    public Func<object, string> ValueSelector { get; init; } = _ => string.Empty;
}

public class CrudField
{
    public string Key { get; init; } = string.Empty;
    public string Label { get; init; } = string.Empty;
    public FieldKind Kind { get; init; } = FieldKind.Text;
    public bool Required { get; init; } = true;
    public bool EnableSuggestions { get; init; } = true;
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
    public Func<object, ProductoCatalogoItem>? ToCatalogItem { get; init; }
}

public partial class CrudTableView : UserControl
{
    private enum PendingAuthAction
    {
        None,
        Edit,
        Delete
    }

    private sealed class SuggestionState
    {
        public required CrudField Field { get; init; }
        public required TextBox TextBox { get; init; }
        public required Popup Popup { get; init; }
        public required Border PopupBorder { get; init; }
        public required ListBox ListBox { get; init; }
        public List<string> CurrentItems { get; set; } = new();
        public bool IsApplyingSelection { get; set; }
    }

    private sealed class ImageFieldState
    {
        public string CurrentValue { get; set; } = string.Empty;
        public required TextBlock FileNameText { get; init; }
        public required Button ViewButton { get; init; }
        public required Button ClearButton { get; init; }

        public void RefreshUi()
        {
            bool hasVal = !string.IsNullOrWhiteSpace(CurrentValue);
            FileNameText.Text = hasVal
                ? ImageStorageService.GetDisplayName(CurrentValue)
                : "Sin imagen";
            ViewButton.IsVisible = hasVal;
            ClearButton.IsVisible = hasVal;
        }
    }

    private const string ImageIconGeometry =
        "M21 19V5c0-1.1-.9-2-2-2H5c-1.1 0-2 .9-2 2v14c0 1.1.9 2 2 2h14c1.1 0 2-.9 2-2zM8.5 13.5l2.5 3.01L14.5 12l4.5 6H5l3.5-4.5z";
    private const string CartIconGeometry =
        "M7 18c-1.1 0-1.99.9-1.99 2S5.9 22 7 22s2-.9 2-2-.9-2-2-2zM1 2v2h2l3.6 7.59-1.35 2.45c-.16.28-.25.61-.25.96 0 1.1.9 2 2 2h12v-2H7.42c-.14 0-.25-.11-.25-.25l.03-.12.9-1.63h7.45c.75 0 1.41-.41 1.75-1.03l3.58-6.49A1.003 1.003 0 0 0 20 4H5.21l-.94-2H1zm16 16c-1.1 0-1.99.9-1.99 2s.9 2 1.99 2 2-.9 2-2-.9-2-2-2z";
    private const int LowStockThreshold = 10;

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
    private readonly Dictionary<string, SuggestionState> _suggestionStates = new();
    private readonly Dictionary<string, ImageFieldState> _imageFieldStates = new();

    public CrudTableView()
    {
        InitializeComponent();
        DetachedFromVisualTree += (_, _) => CloseAllSuggestionPopups();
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
        "#451A1A" => "DeleteBtnBgBrush",
        _ => "BadgeBlueBgBrush"
    };

    private ColumnDefinitions CreateColumnDefinitions(IReadOnlyList<object>? items = null)
    {
        var defs = new ColumnDefinitions();
        if (_config == null) return defs;

        var sourceItems = items ?? _allItems;

        foreach (var col in _config.Columns)
        {
            if (col.AutoFit)
            {
                double maxTextLen = col.Header.Length;
                foreach (var item in sourceItems)
                {
                    string val = col.ValueSelector(item) ?? string.Empty;
                    if (val.Length > maxTextLen)
                        maxTextLen = val.Length;
                }

                double width = maxTextLen * 8.5 + 24;
                if (col.MinWidth.HasValue && width < col.MinWidth.Value)
                    width = col.MinWidth.Value;
                if (col.MaxWidth.HasValue && width > col.MaxWidth.Value)
                    width = col.MaxWidth.Value;

                defs.Add(new ColumnDefinition(width, GridUnitType.Pixel));
            }
            else if (col.FixedWidth.HasValue)
            {
                defs.Add(new ColumnDefinition(col.FixedWidth.Value, GridUnitType.Pixel));
            }
            else
            {
                defs.Add(new ColumnDefinition(col.WidthStar, GridUnitType.Star));
            }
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
            var col = _config.Columns[i];
            var tb = new TextBlock
            {
                Text = col.Header.ToUpperInvariant(),
                FontSize = 12,
                FontWeight = FontWeight.Bold,
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = (col.IsImage || col.IsCart) ? HorizontalAlignment.Center : HorizontalAlignment.Left,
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

        CloseAllSuggestionPopups();
        FormFieldsPanel.Children.Clear();
        _fieldControls.Clear();
        _suggestionStates.Clear();
        _imageFieldStates.Clear();

        foreach (var field in _config.Fields)
        {
            var container = new StackPanel
            {
                Spacing = 6,
                Width = field.Kind == FieldKind.Image ? 330 : 220,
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
            if (field.Kind == FieldKind.Image)
            {
                var row = new Grid
                {
                    ColumnDefinitions = new ColumnDefinitions("Auto, *, Auto, Auto"),
                    VerticalAlignment = VerticalAlignment.Center
                };

                var pickBtn = new Button
                {
                    Content = "Seleccionar...",
                    Classes = { "secondaryBtn" },
                    Padding = new Thickness(10, 7),
                    FontSize = 12.5,
                    Margin = new Thickness(0, 0, 8, 0)
                };

                var fileNameTb = new TextBlock
                {
                    Text = "Sin imagen",
                    FontSize = 12.5,
                    VerticalAlignment = VerticalAlignment.Center,
                    TextTrimming = TextTrimming.CharacterEllipsis,
                    Margin = new Thickness(0, 0, 6, 0)
                };
                ThemeService.BindResource(fileNameTb, TextBlock.ForegroundProperty, "TextMutedBrush");

                var viewBtn = new Button
                {
                    Content = "Ver",
                    Classes = { "editRowBtn" },
                    Padding = new Thickness(8, 5),
                    IsVisible = false,
                    Margin = new Thickness(0, 0, 6, 0)
                };

                var clearBtn = new Button
                {
                    Content = "Quitar",
                    Classes = { "deleteRowBtn" },
                    Padding = new Thickness(8, 5),
                    IsVisible = false
                };

                var imgState = new ImageFieldState
                {
                    FileNameText = fileNameTb,
                    ViewButton = viewBtn,
                    ClearButton = clearBtn
                };

                pickBtn.Click += async (_, _) => await PickImageForFieldAsync(imgState);
                viewBtn.Click += (_, _) =>
                {
                    string title = _editingItem != null
                        ? _config.DescribeItem(_editingItem)
                        : "Vista previa de imagen";
                    OpenImageViewer(title, imgState.CurrentValue);
                };
                clearBtn.Click += (_, _) =>
                {
                    imgState.CurrentValue = string.Empty;
                    imgState.RefreshUi();
                };

                Grid.SetColumn(pickBtn, 0);
                Grid.SetColumn(fileNameTb, 1);
                Grid.SetColumn(viewBtn, 2);
                Grid.SetColumn(clearBtn, 3);
                row.Children.Add(pickBtn);
                row.Children.Add(fileNameTb);
                row.Children.Add(viewBtn);
                row.Children.Add(clearBtn);

                var boxBorder = new Border
                {
                    CornerRadius = new CornerRadius(8),
                    BorderThickness = new Thickness(1),
                    Padding = new Thickness(6, 5),
                    Child = row
                };
                ThemeService.BindResource(boxBorder, Border.BackgroundProperty, "InputBgBrush");
                ThemeService.BindResource(boxBorder, Border.BorderBrushProperty, "BorderBrushStrong");

                _imageFieldStates[field.Key] = imgState;
                input = boxBorder;
                _fieldControls[field.Key] = input;
                container.Children.Add(input);
                FormFieldsPanel.Children.Add(container);
                continue;
            }
            else if (field.Kind == FieldKind.Choice)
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
                _fieldControls[field.Key] = input;
                container.Children.Add(input);
                FormFieldsPanel.Children.Add(container);
            }
            else
            {
                var tb = new TextBox
                {
                    PlaceholderText = field.Kind switch
                    {
                        FieldKind.Integer => "Ej. 32",
                        FieldKind.Byte => "Ej. 4",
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
                _fieldControls[field.Key] = input;
                container.Children.Add(input);

                if (field.EnableSuggestions)
                {
                    AttachSuggestions(field, tb, container);
                }

                FormFieldsPanel.Children.Add(container);
            }
        }
    }

    private void AttachSuggestions(CrudField field, TextBox tb, StackPanel container)
    {
        var listBox = new ListBox
        {
            Classes = { "suggestionList" },
            Focusable = false,
            MaxHeight = 200
        };

        var popupBorder = new Border
        {
            CornerRadius = new CornerRadius(8),
            BorderThickness = new Thickness(1),
            MinWidth = 220,
            Child = listBox,
            ClipToBounds = true
        };
        ThemeService.BindResource(popupBorder, Border.BackgroundProperty, "CardBgBrush");
        ThemeService.BindResource(popupBorder, Border.BorderBrushProperty, "BorderBrushStrong");

        var popup = new Popup
        {
            PlacementTarget = tb,
            Placement = PlacementMode.Bottom,
            VerticalOffset = 4,
            IsLightDismissEnabled = false,
            Focusable = false,
            Child = popupBorder
        };

        var state = new SuggestionState
        {
            Field = field,
            TextBox = tb,
            Popup = popup,
            PopupBorder = popupBorder,
            ListBox = listBox
        };
        _suggestionStates[field.Key] = state;

        tb.GotFocus += (_, _) =>
        {
            if (!_isAutoFilling && !state.IsApplyingSelection && FormPanel.IsVisible)
            {
                UpdateSuggestions(state, openIfMatches: true);
            }
        };

        tb.TextChanged += (_, _) =>
        {
            if (_isAutoFilling || state.IsApplyingSelection || !tb.IsFocused || !FormPanel.IsVisible)
                return;

            UpdateSuggestions(state, openIfMatches: true);
        };

        tb.LostFocus += (_, _) =>
        {
            Dispatcher.UIThread.Post(() =>
            {
                if (!tb.IsFocused && !listBox.IsPointerOver)
                {
                    popup.IsOpen = false;
                }
            });
        };

        tb.AddHandler(KeyDownEvent, (_, e) => HandleSuggestionKeyDown(state, e), RoutingStrategies.Tunnel);

        listBox.AddHandler(PointerPressedEvent, (_, e) =>
        {
            if (e.Source is Control src)
            {
                var itemContainer = src as ListBoxItem ?? src.FindAncestorOfType<ListBoxItem>();
                string? chosen = itemContainer?.Content as string ?? itemContainer?.DataContext as string;
                if (!string.IsNullOrEmpty(chosen))
                {
                    ApplySuggestion(state, chosen);
                    tb.Focus();
                    e.Handled = true;
                }
            }
        }, RoutingStrategies.Tunnel);

        container.Children.Add(popup);
    }

    private void UpdateSuggestions(SuggestionState state, bool openIfMatches)
    {
        if (_config == null || !FormPanel.IsVisible)
        {
            state.Popup.IsOpen = false;
            return;
        }

        string query = state.TextBox.Text?.Trim() ?? string.Empty;
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var distinctValues = new List<string>();

        foreach (var item in _allItems)
        {
            if (_editingItem != null && ReferenceEquals(item, _editingItem))
                continue;

            string val = state.Field.Getter(item)?.Trim() ?? string.Empty;
            if (!string.IsNullOrEmpty(val) && seen.Add(val))
            {
                distinctValues.Add(val);
            }
        }

        List<string> matches;
        if (string.IsNullOrEmpty(query))
        {
            matches = distinctValues
                .OrderBy(v => v, StringComparer.OrdinalIgnoreCase)
                .Take(12)
                .ToList();
        }
        else
        {
            matches = distinctValues
                .Where(v => v.Contains(query, StringComparison.OrdinalIgnoreCase))
                .OrderBy(v => v.StartsWith(query, StringComparison.OrdinalIgnoreCase) ? 0 : 1)
                .ThenBy(v => v, StringComparer.OrdinalIgnoreCase)
                .Take(12)
                .ToList();

            if (matches.Count == 1 && string.Equals(matches[0], query, StringComparison.OrdinalIgnoreCase))
            {
                matches.Clear();
            }
        }

        state.CurrentItems = matches;
        state.ListBox.ItemsSource = matches;
        state.ListBox.SelectedIndex = -1;

        if (openIfMatches && matches.Count > 0)
        {
            state.PopupBorder.Width = Math.Max(state.TextBox.Bounds.Width, 220);
            state.Popup.IsOpen = true;
        }
        else
        {
            state.Popup.IsOpen = false;
        }
    }

    private void HandleSuggestionKeyDown(SuggestionState state, KeyEventArgs e)
    {
        if (e.Key == Key.Down)
        {
            if (!state.Popup.IsOpen)
            {
                UpdateSuggestions(state, openIfMatches: true);
                if (state.CurrentItems.Count > 0)
                {
                    state.ListBox.SelectedIndex = 0;
                    state.ListBox.ScrollIntoView(state.CurrentItems[0]);
                    e.Handled = true;
                }
            }
            else if (state.CurrentItems.Count > 0)
            {
                int next = state.ListBox.SelectedIndex < 0
                    ? 0
                    : (state.ListBox.SelectedIndex + 1) % state.CurrentItems.Count;
                state.ListBox.SelectedIndex = next;
                state.ListBox.ScrollIntoView(state.CurrentItems[next]);
                e.Handled = true;
            }
        }
        else if (e.Key == Key.Up)
        {
            if (!state.Popup.IsOpen)
            {
                UpdateSuggestions(state, openIfMatches: true);
                if (state.CurrentItems.Count > 0)
                {
                    int last = state.CurrentItems.Count - 1;
                    state.ListBox.SelectedIndex = last;
                    state.ListBox.ScrollIntoView(state.CurrentItems[last]);
                    e.Handled = true;
                }
            }
            else if (state.CurrentItems.Count > 0)
            {
                int prev = state.ListBox.SelectedIndex <= 0
                    ? state.CurrentItems.Count - 1
                    : state.ListBox.SelectedIndex - 1;
                state.ListBox.SelectedIndex = prev;
                state.ListBox.ScrollIntoView(state.CurrentItems[prev]);
                e.Handled = true;
            }
        }
        else if (e.Key == Key.Enter)
        {
            if (state.Popup.IsOpen && state.ListBox.SelectedIndex >= 0 && state.ListBox.SelectedIndex < state.CurrentItems.Count)
            {
                ApplySuggestion(state, state.CurrentItems[state.ListBox.SelectedIndex]);
                e.Handled = true;
            }
            else if (state.Popup.IsOpen)
            {
                state.Popup.IsOpen = false;
            }
        }
        else if (e.Key == Key.Tab)
        {
            if (state.Popup.IsOpen && state.ListBox.SelectedIndex >= 0 && state.ListBox.SelectedIndex < state.CurrentItems.Count)
            {
                ApplySuggestion(state, state.CurrentItems[state.ListBox.SelectedIndex]);
            }
            else
            {
                state.Popup.IsOpen = false;
            }
        }
        else if (e.Key == Key.Escape)
        {
            if (state.Popup.IsOpen)
            {
                state.Popup.IsOpen = false;
                e.Handled = true;
            }
        }
    }

    private void ApplySuggestion(SuggestionState state, string value)
    {
        state.IsApplyingSelection = true;
        try
        {
            state.TextBox.Text = value;
            state.TextBox.CaretIndex = value.Length;
            state.Popup.IsOpen = false;
            state.ListBox.SelectedIndex = -1;
        }
        finally
        {
            state.IsApplyingSelection = false;
        }
    }

    private void CloseAllSuggestionPopups()
    {
        foreach (var state in _suggestionStates.Values)
        {
            state.Popup.IsOpen = false;
        }
    }

    private async Task PickImageForFieldAsync(ImageFieldState imgState)
    {
        var topLevel = TopLevel.GetTopLevel(this);
        if (topLevel?.StorageProvider == null) return;

        var files = await topLevel.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Seleccionar imagen del producto",
            AllowMultiple = false,
            FileTypeFilter = new[]
            {
                FilePickerFileTypes.ImageAll,
                new FilePickerFileType("Todos los archivos") { Patterns = new[] { "*.*" } }
            }
        });

        if (files.Count == 0) return;

        string? localPath = files[0].TryGetLocalPath();
        if (!string.IsNullOrWhiteSpace(localPath))
        {
            imgState.CurrentValue = localPath;
            imgState.RefreshUi();
        }
    }

    private void OpenImageViewer(string title, string? storedImageValue)
    {
        var viewer = new ImageViewerWindow(title, storedImageValue);
        if (TopLevel.GetTopLevel(this) is Window owner)
        {
            _ = viewer.ShowDialog(owner);
        }
        else
        {
            viewer.Show();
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
                !c.IsImage && !c.IsCart && c.ValueSelector(item).Contains(filter, StringComparison.OrdinalIgnoreCase))).ToList();

        var columnWidths = CreateColumnDefinitions(filtered);
        TableHeaderGrid.ColumnDefinitions = columnWidths;

        CountText.Text = filtered.Count == 1 ? "1 registro" : $"{filtered.Count} registros";
        RowsContainer.Children.Clear();
        EmptyText.IsVisible = filtered.Count == 0;

        for (int rowIndex = 0; rowIndex < filtered.Count; rowIndex++)
        {
            var item = filtered[rowIndex];
            int? rowStock = _config.StockSelector?.Invoke(item);
            bool isOutOfStock = rowStock.HasValue && rowStock.Value <= 0;
            bool isLowStock = rowStock.HasValue && rowStock.Value > 0 && rowStock.Value <= LowStockThreshold;

            var rowGrid = new Grid
            {
                ColumnDefinitions = CreateColumnDefinitions(filtered)
            };

            for (int colIndex = 0; colIndex < _config.Columns.Count; colIndex++)
            {
                var col = _config.Columns[colIndex];
                if (col.IsImage)
                {
                    string imgValue = col.ValueSelector(item);
                    bool hasImg = ImageStorageService.HasImage(imgValue);

                    var imgBtn = new Button
                    {
                        Classes = { hasImg ? "imageCellBtn" : "imageCellBtnEmpty" },
                        HorizontalAlignment = HorizontalAlignment.Center,
                        VerticalAlignment = VerticalAlignment.Center,
                        Content = new PathIcon
                        {
                            Data = Geometry.Parse(ImageIconGeometry),
                            Width = 16,
                            Height = 16
                        }
                    };
                    ToolTip.SetTip(imgBtn, hasImg ? "Ver imagen" : "Sin imagen (clic para ver)");
                    imgBtn.Click += (_, _) => OpenImageViewer(_config.DescribeItem(item), imgValue);

                    Grid.SetColumn(imgBtn, colIndex);
                    rowGrid.Children.Add(imgBtn);
                }
                else if (col.IsCart && _config.ToCatalogItem != null)
                {
                    var catalogItem = _config.ToCatalogItem(item);
                    bool canAdd = catalogItem.Stock > 0 && catalogItem.Precio > 0;

                    var icon = new PathIcon
                    {
                        Data = Geometry.Parse(CartIconGeometry),
                        Width = 15,
                        Height = 15,
                        HorizontalAlignment = HorizontalAlignment.Center,
                        VerticalAlignment = VerticalAlignment.Center
                    };

                    var badgeText = new TextBlock
                    {
                        FontSize = 9.5,
                        FontWeight = FontWeight.Bold,
                        Foreground = Brushes.White,
                        HorizontalAlignment = HorizontalAlignment.Center,
                        VerticalAlignment = VerticalAlignment.Center
                    };

                    var badgeBorder = new Border
                    {
                        Background = Brush.Parse("#0F766E"),
                        CornerRadius = new CornerRadius(7),
                        MinWidth = 15,
                        Height = 15,
                        Padding = new Thickness(3, 0),
                        HorizontalAlignment = HorizontalAlignment.Right,
                        VerticalAlignment = VerticalAlignment.Top,
                        Margin = new Thickness(0, 0, 0, 0),
                        IsHitTestVisible = false,
                        Child = badgeText
                    };

                    var cartBtn = new Button
                    {
                        IsEnabled = canAdd,
                        HorizontalAlignment = HorizontalAlignment.Center,
                        VerticalAlignment = VerticalAlignment.Center,
                        Content = icon
                    };

                    UpdateCartButtonState(cartBtn, badgeBorder, badgeText, catalogItem);

                    cartBtn.Click += (_, _) =>
                    {
                        if (CartService.TryAdd(catalogItem, out string errorMessage))
                        {
                            int qty = CartService.GetQuantity(catalogItem);
                            UpdateCartButtonState(cartBtn, badgeBorder, badgeText, catalogItem);
                            ShowCartStatus($"Agregado al carrito: {catalogItem.Descripcion} ({qty} en carrito). Ya está en el módulo de Ventas.", isError: false);
                        }
                        else
                        {
                            ShowCartStatus(errorMessage, isError: true);
                        }
                    };

                    var cellHost = new Grid
                    {
                        Width = 40,
                        Height = 34,
                        HorizontalAlignment = HorizontalAlignment.Center,
                        VerticalAlignment = VerticalAlignment.Center
                    };
                    cellHost.Children.Add(cartBtn);
                    cellHost.Children.Add(badgeBorder);

                    Grid.SetColumn(cellHost, colIndex);
                    rowGrid.Children.Add(cellHost);
                }
                else
                {
                    var cellText = new TextBlock
                    {
                        Text = col.ValueSelector(item),
                        FontSize = 13.5,
                        FontWeight = (isOutOfStock || isLowStock) && string.Equals(col.Header, "Stock", StringComparison.OrdinalIgnoreCase)
                            ? FontWeight.Bold
                            : FontWeight.SemiBold,
                        VerticalAlignment = VerticalAlignment.Center,
                        TextTrimming = TextTrimming.CharacterEllipsis,
                        Margin = new Thickness(4, 0)
                    };
                    string fgKey = string.Equals(col.Header, "Stock", StringComparison.OrdinalIgnoreCase) && isOutOfStock
                        ? "AccentRedTextBrush"
                        : string.Equals(col.Header, "Stock", StringComparison.OrdinalIgnoreCase) && isLowStock
                            ? "AccentAmberTextBrush"
                            : colIndex == 0 ? "TextMutedBrush" : "TextPrimaryBrush";
                    ThemeService.BindResource(cellText, TextBlock.ForegroundProperty, fgKey);
                    Grid.SetColumn(cellText, colIndex);
                    rowGrid.Children.Add(cellText);
                }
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
                BorderThickness = (isOutOfStock || isLowStock) ? new Thickness(4, 0, 0, 1) : new Thickness(0, 0, 0, 1),
                Padding = (isOutOfStock || isLowStock) ? new Thickness(12, 10, 16, 10) : new Thickness(16, 10),
                Child = rowGrid
            };
            if (isOutOfStock)
            {
                ThemeService.BindResource(rowBorder, Border.BackgroundProperty, "OutOfStockRowBgBrush");
                ThemeService.BindResource(rowBorder, Border.BorderBrushProperty, "OutOfStockRowBorderBrush");
                ToolTip.SetTip(rowBorder, $"Producto agotado (stock: {rowStock})");
            }
            else if (isLowStock)
            {
                ThemeService.BindResource(rowBorder, Border.BackgroundProperty, "LowStockRowBgBrush");
                ThemeService.BindResource(rowBorder, Border.BorderBrushProperty, "LowStockRowBorderBrush");
                ToolTip.SetTip(rowBorder, $"Stock bajo ({rowStock} disponibles)");
            }
            else
            {
                ThemeService.BindResource(rowBorder, Border.BackgroundProperty, rowIndex % 2 == 0 ? "CardBgBrush" : "CardAltBgBrush");
                ThemeService.BindResource(rowBorder, Border.BorderBrushProperty, "BorderBrushSubtle");
            }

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

        CloseAllSuggestionPopups();
        _isAutoFilling = true;
        try
        {
            foreach (var field in _config.Fields)
            {
                if (field.Kind == FieldKind.Image && _imageFieldStates.TryGetValue(field.Key, out var imgState))
                {
                    imgState.CurrentValue = string.Empty;
                    imgState.RefreshUi();
                }
                else if (_fieldControls[field.Key] is TextBox tb)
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

        CloseAllSuggestionPopups();
        _isAutoFilling = true;
        try
        {
            foreach (var field in _config.Fields)
            {
                string val = field.Getter(item);
                if (field.Kind == FieldKind.Image && _imageFieldStates.TryGetValue(field.Key, out var imgState))
                {
                    imgState.CurrentValue = val;
                    imgState.RefreshUi();
                }
                else if (_fieldControls[field.Key] is TextBox tb)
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
                    if (field.Key == "codigo" || field.Key == "stock" || field.Kind == FieldKind.Image)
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
        CloseAllSuggestionPopups();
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
        CloseAllSuggestionPopups();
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

        CloseAllSuggestionPopups();

        var values = new Dictionary<string, string>();
        foreach (var field in _config.Fields)
        {
            string raw;
            if (field.Kind == FieldKind.Image && _imageFieldStates.TryGetValue(field.Key, out var imgState))
            {
                raw = imgState.CurrentValue?.Trim() ?? string.Empty;
            }
            else
            {
                raw = _fieldControls[field.Key] switch
                {
                    TextBox tb => tb.Text?.Trim() ?? string.Empty,
                    ComboBox cb => cb.SelectedItem?.ToString() ?? string.Empty,
                    _ => string.Empty
                };
            }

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

            if (field.Kind == FieldKind.Byte && !byte.TryParse(raw, out _))
            {
                ShowFormError($"El campo \"{field.Label}\" debe ser un número entero entre 0 y 255.");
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
        CloseAllSuggestionPopups();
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

            CloseAllSuggestionPopups();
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

    private static void UpdateCartButtonState(Button cartBtn, Border badgeBorder, TextBlock badgeText, ProductoCatalogoItem catalogItem)
    {
        bool canAdd = catalogItem.Stock > 0 && catalogItem.Precio > 0;
        int qtyInCart = CartService.GetQuantity(catalogItem);

        cartBtn.Classes.Clear();
        if (!canAdd)
        {
            cartBtn.Classes.Add("cartCellBtnDisabled");
            badgeBorder.IsVisible = false;
            ToolTip.SetTip(cartBtn, catalogItem.Stock <= 0
                ? "Sin stock disponible"
                : "Sin precio válido para vender");
        }
        else if (qtyInCart > 0)
        {
            cartBtn.Classes.Add("cartCellBtnActive");
            badgeBorder.IsVisible = true;
            badgeText.Text = qtyInCart > 99 ? "99+" : qtyInCart.ToString();
            ToolTip.SetTip(cartBtn, $"En el carrito ({qtyInCart}). Clic para agregar otro.");
        }
        else
        {
            cartBtn.Classes.Add("cartCellBtn");
            badgeBorder.IsVisible = false;
            ToolTip.SetTip(cartBtn, "Agregar al carrito de ventas");
        }
    }

    private void ShowCartStatus(string message, bool isError)
    {
        ThemeService.BindResource(CartStatusBanner, Border.BackgroundProperty, isError ? "ErrorBannerBgBrush" : "SuccessBannerBgBrush");
        ThemeService.BindResource(CartStatusBanner, Border.BorderBrushProperty, isError ? "ErrorBorderBrush" : "AccentGreenTextBrush");
        ThemeService.BindResource(CartStatusBannerText, TextBlock.ForegroundProperty, isError ? "ErrorTextBrush" : "SuccessBannerTextBrush");
        CartStatusBannerText.Text = message;
        CartStatusBanner.IsVisible = true;
    }

    private void CloseCartStatusBanner_Click(object? sender, RoutedEventArgs e)
    {
        CartStatusBanner.IsVisible = false;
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
