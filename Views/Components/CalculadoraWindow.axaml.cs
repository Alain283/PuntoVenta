using System;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace PuntoVenta.Views.Components;

public partial class CalculadoraWindow : Window
{
    private bool _allowClose;

    public event Action<bool>? VisibilityStateChanged;

    public CalculadoraWindow()
    {
        InitializeComponent();
        AddHandler(KeyDownEvent, OnWindowKeyDown, RoutingStrategies.Tunnel);
    }

    public void ShowFloating(Window owner)
    {
        if (Owner == null)
            Show(owner);
        else
            Show();

        Activate();
        CalcView.FocusCalculator();
        VisibilityStateChanged?.Invoke(true);
    }

    public void HideFloating()
    {
        Hide();
        VisibilityStateChanged?.Invoke(false);
    }

    public void ForceClose()
    {
        _allowClose = true;
        Close();
    }

    protected override void OnClosing(WindowClosingEventArgs e)
    {
        if (!_allowClose)
        {
            e.Cancel = true;
            HideFloating();
            return;
        }

        base.OnClosing(e);
    }

    private void OnWindowKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyModifiers.HasFlag(KeyModifiers.Control) &&
            !e.KeyModifiers.HasFlag(KeyModifiers.Alt) &&
            !e.KeyModifiers.HasFlag(KeyModifiers.Meta) &&
            (e.Key == Key.D2 || e.Key == Key.NumPad2))
        {
            HideFloating();
            e.Handled = true;
        }
    }
}
