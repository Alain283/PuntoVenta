using System.Collections.ObjectModel;
using PuntoVenta.Services;

namespace PuntoVenta.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    public ObservableCollection<string> Elementos { get; set; } = new();

    public MainViewModel()
    {
        ButtonsTables();
    }
    private void ButtonsTables()
    {
        foreach (var item in Tablas.Obtener())
        {
            Elementos.Add(item);
        }
    }
}