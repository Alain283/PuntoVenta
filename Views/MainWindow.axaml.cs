using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using PuntoVenta.Services;

namespace PuntoVenta.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }
    
    private void Button_OnClick(object? sender, RoutedEventArgs e)
    {
        if (Password.Text == Authenticate.Access())
        {
            Block.Text = "Contraseña correcta";
        }
        else if (Password.Text == null)
        {
            Block.Text = "No se acepta valores nulos";
        }
        else
        {
            Block.Text = "Contraseña incorrecta";
            Password.Text = null;
        }
    }
}