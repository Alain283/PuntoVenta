using CommunityToolkit.Mvvm.ComponentModel;

namespace PuntoVenta.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty] public partial string Greeting { get; set; } = "Welcome to Avalonia!";
}