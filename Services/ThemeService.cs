using System;
using Avalonia;
using Avalonia.Media;
using Avalonia.Styling;

namespace PuntoVenta.Services;

public static class ThemeService
{
    public static bool IsLightMode =>
        Application.Current?.RequestedThemeVariant == ThemeVariant.Light;

    public static event Action<bool>? ThemeChanged;

    public static void SetLightMode(bool isLight)
    {
        if (Application.Current == null) return;

        var target = isLight ? ThemeVariant.Light : ThemeVariant.Dark;
        if (Application.Current.RequestedThemeVariant != target)
        {
            Application.Current.RequestedThemeVariant = target;
        }
        ThemeChanged?.Invoke(isLight);
    }

    public static void Toggle() => SetLightMode(!IsLightMode);

    public static object? ResolveResource(string resourceKey)
    {
        if (Application.Current == null) return null;
        var variant = IsLightMode ? ThemeVariant.Light : ThemeVariant.Dark;

        if (Application.Current.Resources.TryGetResource(resourceKey, variant, out var value))
        {
            return value;
        }

        if (Application.Current.TryGetResource(resourceKey, variant, out var fallback))
        {
            return fallback;
        }

        return null;
    }

    public static void BindResource(AvaloniaObject target, AvaloniaProperty property, string resourceKey)
    {
        ApplyResource(target, property, resourceKey);

        var weakTarget = new WeakReference<AvaloniaObject>(target);
        Action<bool>? handler = null;
        handler = _ =>
        {
            if (weakTarget.TryGetTarget(out var aliveTarget))
            {
                ApplyResource(aliveTarget, property, resourceKey);
            }
            else if (handler != null)
            {
                ThemeChanged -= handler;
            }
        };

        ThemeChanged += handler;
    }

    private static void ApplyResource(AvaloniaObject target, AvaloniaProperty property, string resourceKey)
    {
        var value = ResolveResource(resourceKey);
        if (value != null)
        {
            target.SetValue(property, value);
        }
    }
}
