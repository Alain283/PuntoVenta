using Avalonia.Controls;
using Avalonia.Interactivity;
using PuntoVenta.Services;

namespace PuntoVenta.Views;

public partial class MainWindow : Window
{
    readonly string[] _tablaExistente = Tablas.Obtener();
    
    public MainWindow()
    {
        InitializeComponent();
    }
    
    private void Button_OnClick(object? sender, RoutedEventArgs e)
    {
        Tabla1.Text = _tablaExistente[0];
        Tabla2.Text = _tablaExistente[1];
        Tabla3.Text = _tablaExistente[2];
    }
}