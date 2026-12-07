using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Layout;
using Avalonia.Media;
using PuntoVenta.Services;

namespace PuntoVenta.Views.Components;

public partial class ThemeSwitch : UserControl
{
    private const string MoonIcon = "M21 12.79A9 9 0 1 1 11.21 3 7 7 0 0 0 21 12.79z";
    private const string SunIcon = "M12 7c-2.76 0-5 2.24-5 5s2.24 5 5 5 5-2.24 5-5-2.24-5-5-5zM2 13h2c.55 0 1-.45 1-1s-.45-1-1-1H2c-.55 0-1 .45-1 1s.45 1 1 1zm18 0h2c.55 0 1-.45 1-1s-.45-1-1-1h-2c-.55 0-1 .45-1 1s.45 1 1 1zM11 2v2c0 .55.45 1 1 1s1-.45 1-1V2c0-.55-.45-1-1-1s-1 .45-1 1zm0 18v2c0 .55.45 1 1 1s1-.45 1-1v-2c0-.55-.45-1-1-1s-1 .45-1 1zM5.99 4.58a.996.996 0 0 0-1.41 0 .996.996 0 0 0 0 1.41l1.06 1.06c.39.39 1.03.39 1.41 0s.39-1.03 0-1.41L5.99 4.58zm12.37 12.37a.996.996 0 0 0-1.41 0 .996.996 0 0 0 0 1.41l1.06 1.06c.39.39 1.03.39 1.41 0a.996.996 0 0 0 0-1.41l-1.06-1.06zm1.06-10.96a.996.996 0 0 0 0-1.41.996.996 0 0 0-1.41 0l-1.06 1.06c-.39.39-.39 1.03 0 1.41s1.03.39 1.41 0l1.06-1.06zM7.05 18.36a.996.996 0 0 0 0-1.41.996.996 0 0 0-1.41 0l-1.06 1.06c-.39.39-.39 1.03 0 1.41s1.03.39 1.41 0l1.06-1.06z";

    public ThemeSwitch()
    {
        InitializeComponent();
        AttachedToVisualTree += OnAttached;
        DetachedFromVisualTree += OnDetached;
        SyncState(ThemeService.IsLightMode);
    }

    private void OnAttached(object? sender, Avalonia.VisualTreeAttachmentEventArgs e)
    {
        ThemeService.ThemeChanged += SyncState;
        SyncState(ThemeService.IsLightMode);
    }

    private void OnDetached(object? sender, Avalonia.VisualTreeAttachmentEventArgs e)
    {
        ThemeService.ThemeChanged -= SyncState;
    }

    private void SwitchButton_Click(object? sender, RoutedEventArgs e)
    {
        ThemeService.Toggle();
    }

    private void SyncState(bool isLight)
    {
        if (TrackBorder == null || ThumbCircle == null || ThemeIcon == null || ThemeLabel == null)
            return;

        if (isLight)
        {
            TrackBorder.Background = Brush.Parse("#2563EB");
            ThumbCircle.HorizontalAlignment = HorizontalAlignment.Right;
            ThemeIcon.Data = Geometry.Parse(SunIcon);
            ThemeIcon.Foreground = Brush.Parse("#F59E0B");
            ThemeLabel.Text = "Modo Blanco";
            ToolTip.SetTip(SwitchButton, "Volver al modo oscuro");
        }
        else
        {
            TrackBorder.Background = Brush.Parse("#334155");
            ThumbCircle.HorizontalAlignment = HorizontalAlignment.Left;
            ThemeIcon.Data = Geometry.Parse(MoonIcon);
            ThemeIcon.Foreground = Brush.Parse("#60A5FA");
            ThemeLabel.Text = "Modo Blanco";
            ToolTip.SetTip(SwitchButton, "Activar modo blanco");
        }
    }
}
