using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Avalonia.Controls;
using PuntoVenta.Models;
using PuntoVenta.Services;
using PuntoVenta.Views.Components;

namespace PuntoVenta.Views.Modulos;

public partial class CamarasMotoView : UserControl
{
    public CamarasMotoView()
    {
        InitializeComponent();

        CrudView.Configure(new CrudConfig
        {
            Title = "Módulo: Cámaras de Motocicleta",
            Subtitle = "Tabla: camaras_motocicleta (marca, tamaño, precio)",
            AddButtonText = "+ Agregar Cámara",
            IconData = "M12 2C6.48 2 2 6.48 2 12s4.48 10 10 10 10-4.48 10-10S17.52 2 12 2zm0 16c-3.31 0-6-2.69-6-6s2.69-6 6-6 6 2.69 6 6-2.69 6-6 6zm0-8c-1.1 0-2 .9-2 2s.9 2 2 2 2-.9 2-2-.9-2-2-2z",
            IconColor = "#FBBF24",
            IconBadgeBackground = "#422E1A",
            Columns = new List<CrudColumn>
            {
                new() { Header = "ID", FixedWidth = 60, ValueSelector = x => ((CamaraMoto)x).Id.ToString() },
                new() { Header = "Marca", WidthStar = 1.2, ValueSelector = x => ((CamaraMoto)x).Marca },
                new() { Header = "Tamaño", WidthStar = 1.2, ValueSelector = x => ((CamaraMoto)x).Tamano },
                new() { Header = "Precio", FixedWidth = 110, ValueSelector = x => $"${((CamaraMoto)x).Precio:N2}" }
            },
            Fields = new List<CrudField>
            {
                new() { Key = "marca", Label = "Marca", Getter = x => ((CamaraMoto)x).Marca },
                new() { Key = "tamano", Label = "Tamaño", Getter = x => ((CamaraMoto)x).Tamano },
                new() { Key = "precio", Label = "Precio ($)", Kind = FieldKind.Decimal, Getter = x => ((CamaraMoto)x).Precio.ToString("0.00", CultureInfo.InvariantCulture) }
            },
            LoadItems = () => InventarioRepository.GetCamarasMoto().Cast<object>().ToList(),
            SaveItem = (existing, values) =>
            {
                decimal precio = decimal.Parse(values["precio"], CultureInfo.InvariantCulture);
                if (existing is CamaraMoto item)
                {
                    item.Marca = values["marca"];
                    item.Tamano = values["tamano"];
                    item.Precio = precio;
                    InventarioRepository.UpdateCamaraMoto(item);
                }
                else
                {
                    InventarioRepository.AddCamaraMoto(new CamaraMoto
                    {
                        Marca = values["marca"],
                        Tamano = values["tamano"],
                        Precio = precio
                    });
                }
            },
            DeleteItem = x => InventarioRepository.DeleteCamaraMoto((CamaraMoto)x),
            DescribeItem = x => $"la cámara {((CamaraMoto)x).Marca} ({((CamaraMoto)x).Tamano})"
        });
    }
}
