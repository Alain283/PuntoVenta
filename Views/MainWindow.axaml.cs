using Avalonia.Controls;
using Avalonia.Interactivity;
using System.Diagnostics;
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
        string[] tablaExistente = Tablas.Obtener();
        Tab.Text =  tablaExistente[1];
    }
}