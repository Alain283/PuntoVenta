using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Input;
using Avalonia.Interactivity;
using PuntoVenta.Services;

namespace PuntoVenta.Views;

public partial class MainWindow : Window
{
    private bool _isPasswordVisible;

    public MainWindow()
    {
        InitializeComponent();
        LoadUsers();
    }

    private void LoadUsers()
    {
        var usuarios = InventarioRepository.GetUsuarios()
            .Select(u => u.NombreUsuario)
            .ToList();

        UserComboBox.ItemsSource = usuarios;
        if (usuarios.Count > 0)
        {
            UserComboBox.SelectedIndex = 0;
        }
    }

    private void IniciarSesion()
    {
        string? selectedUser = UserComboBox.SelectedItem as string;
        if (string.IsNullOrWhiteSpace(selectedUser))
        {
            Block.Text = "Selecciona un usuario para iniciar sesión.";
            ErrorContainer.IsVisible = true;
            return;
        }

        string? inputPassword = Password.Text;

        // 1. Validar cuando no se ingrese ningún dato o solo espacios
        if (string.IsNullOrWhiteSpace(inputPassword))
        {
            Block.Text = "No se aceptan valores vacíos. Ingresa tu contraseña.";
            ErrorContainer.IsVisible = true;
            return;
        }

        // 2. Validar usuario y contraseña con la base de datos
        var authenticatedUser = Authenticate.AuthenticateUser(selectedUser, inputPassword);
        if (authenticatedUser != null)
        {
            UserSession.SetCurrentUser(authenticatedUser);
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
            Block.Text = $"Contraseña incorrecta para \"{selectedUser}\".";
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

    private void TogglePassword_OnClick(object? sender, RoutedEventArgs e)
    {
        _isPasswordVisible = !_isPasswordVisible;

        string? currentText = Password.Text;
        int caret = Password.CaretIndex;

        Password.PasswordChar = _isPasswordVisible ? '\0' : '•';
        Password.RevealPassword = _isPasswordVisible;

        // Forzar regeneración del TextLayout interno de Avalonia al ocultar o mostrar
        if (!string.IsNullOrEmpty(currentText))
        {
            Password.Text = string.Empty;
            Password.Text = currentText;
            Password.CaretIndex = caret;
        }

        EyeOpenIcon.IsVisible = !_isPasswordVisible;
        EyeOffIcon.IsVisible = _isPasswordVisible;
        ToolTip.SetTip(TogglePasswordBtn, _isPasswordVisible ? "Ocultar contraseña" : "Mostrar contraseña");
        Password.Focus();
    }
}
