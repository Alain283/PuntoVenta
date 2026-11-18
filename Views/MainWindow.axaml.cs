using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Input;
using Avalonia.Interactivity;
using PuntoVenta.Services;

namespace PuntoVenta.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void IniciarSesion()
    {
        string? inputPassword = Password.Text;

        // 1. Validar cuando no se ingrese ningún dato o solo espacios
        if (string.IsNullOrWhiteSpace(inputPassword))
        {
            Block.Text = "No se aceptan valores vacíos. Ingresa tu contraseña.";
            ErrorContainer.IsVisible = true;
            return;
        }

        // 2. Validar con la base de datos
        if (inputPassword == Authenticate.Access())
        {
            ErrorContainer.IsVisible = false;
            var menuWindow = new MenuWindow();

            // Transferir la ventana principal para que al cerrar MenuWindow el proceso termine correctamente
            if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
                desktop.MainWindow = menuWindow;
            }

            menuWindow.Show();
            this.Close();
        }
        else
        {
            // 3. Contraseña incorrecta
            Block.Text = "Contraseña incorrecta";
            ErrorContainer.IsVisible = true;
            Password.Text = null;
        }
    }

    private void Button_OnClick(object? sender, RoutedEventArgs e)
    {
        IniciarSesion();
    }

    private void Password_OnKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            IniciarSesion();
        }
    }
}
