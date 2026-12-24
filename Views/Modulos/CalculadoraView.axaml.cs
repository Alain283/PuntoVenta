using System;
using System.Collections.Generic;
using System.Globalization;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Threading;
using PuntoVenta.Services;

namespace PuntoVenta.Views.Modulos;

public partial class CalculadoraView : UserControl
{
    private sealed record HistoryEntry(string Expression, string Result);

    private const int MaxHistory = 16;
    private static readonly List<HistoryEntry> _sessionHistory = new();

    private string _currentInput = "0";
    private decimal? _storedValue;
    private string? _pendingOperator;
    private string _pendingExpression = string.Empty;
    private bool _resetOnNextDigit;
    private bool _hasError;
    private bool _isHistoryOpen;

    public CalculadoraView()
    {
        InitializeComponent();

        AddHandler(KeyDownEvent, OnPreviewKeyDown, RoutingStrategies.Tunnel);
        AddHandler(TextInputEvent, OnPreviewTextInput, RoutingStrategies.Tunnel);

        AttachedToVisualTree += (_, _) => FocusCalculator();
        RenderHistory();
        UpdateDisplay();
    }

    public void FocusCalculator()
    {
        Dispatcher.UIThread.Post(() => Focus());
    }

    private void SetHistoryOpen(bool open)
    {
        _isHistoryOpen = open;
        HistoryPanel.IsVisible = open;
        KeypadPanel.IsVisible = !open;
        if (open)
            HistoryToggleBtn.Classes.Add("active");
        else
            HistoryToggleBtn.Classes.Remove("active");
    }

    private void ToggleHistory_Click(object? sender, RoutedEventArgs e)
    {
        SetHistoryOpen(!_isHistoryOpen);
        FocusCalculator();
    }

    public static void ClearSessionHistory()
    {
        _sessionHistory.Clear();
    }

    private void UpdateDisplay()
    {
        DisplayText.Text = _currentInput;
        ExpressionText.Text = _pendingExpression;
    }

    private static string FormatOperatorSymbol(string op) => op switch
    {
        "/" => "÷",
        "*" => "×",
        "-" => "−",
        "+" => "+",
        _ => op
    };

    private static string FormatNumber(decimal value)
    {
        return value.ToString("0.##########", CultureInfo.InvariantCulture);
    }

    private void AppendDigit(string digit)
    {
        if (_hasError)
        {
            ClearAllState();
        }

        if (_resetOnNextDigit || _currentInput == "0")
        {
            _currentInput = digit;
            _resetOnNextDigit = false;
        }
        else if (_currentInput.Length < 18)
        {
            _currentInput += digit;
        }

        UpdateDisplay();
    }

    private void AppendDecimal()
    {
        if (_hasError)
        {
            ClearAllState();
        }

        if (_resetOnNextDigit)
        {
            _currentInput = "0.";
            _resetOnNextDigit = false;
        }
        else if (!_currentInput.Contains('.'))
        {
            _currentInput += ".";
        }

        UpdateDisplay();
    }

    private void ApplyOperator(string op)
    {
        if (_hasError)
        {
            ClearAllState();
        }

        if (!decimal.TryParse(_currentInput, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal currentVal))
            return;

        string opSymbol = FormatOperatorSymbol(op);

        if (_storedValue.HasValue && !string.IsNullOrEmpty(_pendingOperator))
        {
            if (_resetOnNextDigit)
            {
                // El usuario cambió el operador antes de ingresar otro número
                int lastSpace = _pendingExpression.LastIndexOf(' ');
                _pendingExpression = lastSpace >= 0
                    ? $"{_pendingExpression[..lastSpace]} {opSymbol}"
                    : $"{FormatNumber(_storedValue.Value)} {opSymbol}";
            }
            else
            {
                if (!EvaluatePending(currentVal, recordHistory: false))
                    return;
                _pendingExpression = $"{_pendingExpression} {FormatNumber(currentVal)} {opSymbol}";
            }
        }
        else
        {
            _storedValue = currentVal;
            _pendingExpression = $"{FormatNumber(currentVal)} {opSymbol}";
        }

        _pendingOperator = op;
        _resetOnNextDigit = true;
        UpdateDisplay();
    }

    private void EvaluateEquals()
    {
        if (_hasError)
        {
            ClearAllState();
            UpdateDisplay();
            return;
        }

        if (!_storedValue.HasValue || string.IsNullOrEmpty(_pendingOperator))
            return;

        if (!decimal.TryParse(_currentInput, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal currentVal))
            return;

        string fullExpression = $"{_pendingExpression} {FormatNumber(currentVal)}".Trim();

        if (EvaluatePending(currentVal, recordHistory: false))
        {
            AddToHistory(fullExpression, _currentInput);
            _pendingOperator = null;
            _storedValue = null;
            _pendingExpression = string.Empty;
            _resetOnNextDigit = true;
            UpdateDisplay();
        }
    }

    private bool EvaluatePending(decimal rightOperand, bool recordHistory)
    {
        if (!_storedValue.HasValue || string.IsNullOrEmpty(_pendingOperator))
            return false;

        decimal left = _storedValue.Value;
        decimal result;

        try
        {
            result = _pendingOperator switch
            {
                "+" => left + rightOperand,
                "-" => left - rightOperand,
                "*" => left * rightOperand,
                "/" => rightOperand == 0
                    ? throw new DivideByZeroException()
                    : left / rightOperand,
                _ => rightOperand
            };
        }
        catch (DivideByZeroException)
        {
            _currentInput = "Error: ÷ entre 0";
            _storedValue = null;
            _pendingOperator = null;
            _pendingExpression = string.Empty;
            _resetOnNextDigit = true;
            _hasError = true;
            UpdateDisplay();
            return false;
        }
        catch (OverflowException)
        {
            _currentInput = "Error: Desbordamiento";
            _storedValue = null;
            _pendingOperator = null;
            _pendingExpression = string.Empty;
            _resetOnNextDigit = true;
            _hasError = true;
            UpdateDisplay();
            return false;
        }

        string formattedResult = FormatNumber(result);
        if (recordHistory)
        {
            string expr = $"{FormatNumber(left)} {FormatOperatorSymbol(_pendingOperator)} {FormatNumber(rightOperand)}";
            AddToHistory(expr, formattedResult);
        }

        _storedValue = result;
        _currentInput = formattedResult;
        return true;
    }

    private void AddToHistory(string expression, string result)
    {
        _sessionHistory.Insert(0, new HistoryEntry(expression, result));
        if (_sessionHistory.Count > MaxHistory)
        {
            _sessionHistory.RemoveRange(MaxHistory, _sessionHistory.Count - MaxHistory);
        }
        RenderHistory();
    }

    private void RenderHistory()
    {
        HistoryContainer.Children.Clear();
        HistoryCountText.Text = $"{_sessionHistory.Count} / {MaxHistory} operaciones";
        HistoryToggleText.Text = $"Historial ({_sessionHistory.Count})";
        EmptyHistoryText.IsVisible = _sessionHistory.Count == 0;

        foreach (var entry in _sessionHistory)
        {
            var exprText = new TextBlock
            {
                Text = entry.Expression,
                FontSize = 12.5,
                FontWeight = FontWeight.SemiBold,
                TextTrimming = TextTrimming.CharacterEllipsis
            };
            ThemeService.BindResource(exprText, TextBlock.ForegroundProperty, "TextMutedBrush");

            var resText = new TextBlock
            {
                Text = $"= {entry.Result}",
                FontSize = 16,
                FontWeight = FontWeight.Bold,
                HorizontalAlignment = HorizontalAlignment.Right
            };
            ThemeService.BindResource(resText, TextBlock.ForegroundProperty, "TextPrimaryBrush");

            var stack = new StackPanel { Spacing = 2 };
            stack.Children.Add(exprText);
            stack.Children.Add(resText);

            var itemBtn = new Button
            {
                BorderThickness = new Thickness(1),
                CornerRadius = new CornerRadius(8),
                Padding = new Thickness(12, 8),
                HorizontalAlignment = HorizontalAlignment.Stretch,
                HorizontalContentAlignment = HorizontalAlignment.Stretch,
                Cursor = new Cursor(StandardCursorType.Hand),
                Content = stack
            };
            ThemeService.BindResource(itemBtn, Button.BackgroundProperty, "InputBgBrush");
            ThemeService.BindResource(itemBtn, Button.BorderBrushProperty, "BorderBrushSubtle");

            string resultCopy = entry.Result;
            itemBtn.Click += (_, _) =>
            {
                _hasError = false;
                _currentInput = resultCopy;
                _resetOnNextDigit = true;
                UpdateDisplay();
                SetHistoryOpen(false);
                FocusCalculator();
            };

            HistoryContainer.Children.Add(itemBtn);
        }
    }

    private void ClearAllState()
    {
        _currentInput = "0";
        _storedValue = null;
        _pendingOperator = null;
        _pendingExpression = string.Empty;
        _resetOnNextDigit = false;
        _hasError = false;
    }

    private void Backspace()
    {
        if (_hasError || _resetOnNextDigit)
        {
            ClearAllState();
            UpdateDisplay();
            return;
        }

        if (_currentInput.Length <= 1 || (_currentInput.Length == 2 && _currentInput.StartsWith('-')))
        {
            _currentInput = "0";
        }
        else
        {
            _currentInput = _currentInput[..^1];
        }

        UpdateDisplay();
    }

    private void ToggleSign()
    {
        if (_hasError || _currentInput == "0")
            return;

        _currentInput = _currentInput.StartsWith('-')
            ? _currentInput[1..]
            : "-" + _currentInput;
        UpdateDisplay();
    }

    // ==================== EVENTOS DE BOTONES ====================
    private void Digit_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: string d })
        {
            AppendDigit(d);
            Focus();
        }
    }

    private void Operator_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is Button { Tag: string op })
        {
            ApplyOperator(op);
            Focus();
        }
    }

    private void Decimal_Click(object? sender, RoutedEventArgs e)
    {
        AppendDecimal();
        Focus();
    }

    private void Equals_Click(object? sender, RoutedEventArgs e)
    {
        EvaluateEquals();
        Focus();
    }

    private void ClearAll_Click(object? sender, RoutedEventArgs e)
    {
        ClearAllState();
        UpdateDisplay();
        Focus();
    }

    private void ClearEntry_Click(object? sender, RoutedEventArgs e)
    {
        if (_hasError)
        {
            ClearAllState();
        }
        else
        {
            _currentInput = "0";
            _resetOnNextDigit = false;
        }
        UpdateDisplay();
        Focus();
    }

    private void Backspace_Click(object? sender, RoutedEventArgs e)
    {
        Backspace();
        Focus();
    }

    private void ToggleSign_Click(object? sender, RoutedEventArgs e)
    {
        ToggleSign();
        Focus();
    }

    private void ClearHistory_Click(object? sender, RoutedEventArgs e)
    {
        _sessionHistory.Clear();
        RenderHistory();
        Focus();
    }

    // ==================== ENTRADA POR TECLADO ====================
    private void OnPreviewTextInput(object? sender, TextInputEventArgs e)
    {
        if (string.IsNullOrEmpty(e.Text))
            return;

        foreach (char ch in e.Text)
        {
            if (ch is >= '0' and <= '9')
            {
                AppendDigit(ch.ToString());
                e.Handled = true;
            }
            else if (ch is '+' or '-' or '*' or '/')
            {
                ApplyOperator(ch.ToString());
                e.Handled = true;
            }
            else if (ch is '.' or ',')
            {
                AppendDecimal();
                e.Handled = true;
            }
            else if (ch == '=')
            {
                EvaluateEquals();
                e.Handled = true;
            }
        }
    }

    private void OnPreviewKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyModifiers.HasFlag(KeyModifiers.Control) ||
            e.KeyModifiers.HasFlag(KeyModifiers.Alt) ||
            e.KeyModifiers.HasFlag(KeyModifiers.Meta))
        {
            return;
        }

        switch (e.Key)
        {
            case Key.Enter:
                EvaluateEquals();
                e.Handled = true;
                break;
            case Key.Back:
                Backspace();
                e.Handled = true;
                break;
            case Key.Escape:
            case Key.Delete:
                ClearAllState();
                UpdateDisplay();
                e.Handled = true;
                break;
            case Key.Add:
                ApplyOperator("+");
                e.Handled = true;
                break;
            case Key.Subtract:
                ApplyOperator("-");
                e.Handled = true;
                break;
            case Key.Multiply:
                ApplyOperator("*");
                e.Handled = true;
                break;
            case Key.Divide:
                ApplyOperator("/");
                e.Handled = true;
                break;
            case Key.Decimal:
                AppendDecimal();
                e.Handled = true;
                break;
            case Key.NumPad0:
            case Key.NumPad1:
            case Key.NumPad2:
            case Key.NumPad3:
            case Key.NumPad4:
            case Key.NumPad5:
            case Key.NumPad6:
            case Key.NumPad7:
            case Key.NumPad8:
            case Key.NumPad9:
                AppendDigit(((int)(e.Key - Key.NumPad0)).ToString());
                e.Handled = true;
                break;
        }
    }
}
