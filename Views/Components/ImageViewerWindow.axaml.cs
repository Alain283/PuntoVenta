using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media.Imaging;
using PuntoVenta.Services;

namespace PuntoVenta.Views.Components;

public partial class ImageViewerWindow : Window
{
    private Bitmap? _bitmap;

    public ImageViewerWindow()
    {
        InitializeComponent();
        KeyDown += OnKeyDown;
        Closed += (_, _) =>
        {
            PreviewImage.Source = null;
            _bitmap?.Dispose();
            _bitmap = null;
        };
    }

    public ImageViewerWindow(string itemTitle, string? storedImageValue) : this()
    {
        Title = $"Imagen — {itemTitle}";
        TitleText.Text = itemTitle;

        if (string.IsNullOrWhiteSpace(storedImageValue))
        {
            SubtitleText.Text = "Sin archivo de imagen";
            EmptyStateText.Text = "Este producto no tiene una imagen asignada.\nPuedes agregar una al editar el producto.";
            EmptyStatePanel.IsVisible = true;
            return;
        }

        _bitmap = ImageStorageService.TryLoadBitmap(storedImageValue);
        if (_bitmap != null)
        {
            PreviewImage.Source = _bitmap;
            PreviewImage.IsVisible = true;
            SubtitleText.Text = ImageStorageService.GetDisplayName(storedImageValue);
        }
        else
        {
            SubtitleText.Text = ImageStorageService.GetDisplayName(storedImageValue);
            EmptyStateText.Text = "No se pudo cargar la imagen.\nEs posible que el archivo haya sido movido o eliminado.";
            EmptyStatePanel.IsVisible = true;
        }
    }

    private void OnKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.Escape)
        {
            Close();
            e.Handled = true;
        }
    }

    private void CloseButton_Click(object? sender, RoutedEventArgs e) => Close();
}
