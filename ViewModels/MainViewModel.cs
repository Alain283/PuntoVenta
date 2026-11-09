using CommunityToolkit.Mvvm.ComponentModel;
using PuntoVenta.Services;

namespace PuntoVenta.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty] public partial string Greeting { get; set; } = "Welcome to Avalonia!";
}