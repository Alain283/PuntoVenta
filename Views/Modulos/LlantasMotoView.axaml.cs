using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Avalonia.Controls;
using PuntoVenta.Models;
using PuntoVenta.Services;
using PuntoVenta.Views.Components;

namespace PuntoVenta.Views.Modulos;

public partial class LlantasMotoView : UserControl
{
    public LlantasMotoView()
    {
        InitializeComponent();

        CrudView.Configure(new CrudConfig
        {
            Title = "Módulo: Llantas de Motocicleta",
            Subtitle = "Tabla: llantas_motocicleta (marca, tamaño, número de capas, modelo, precio)",
            AddButtonText = "+ Agregar Llanta",
            IconData = "M19.44 9.03L15.41 5H11v2h3.59l2 2H5c-2.8 0-5 2.2-5 5s2.2 5 5 5c2.46 0 4.45-1.69 4.9-4h4.2c.45 2.31 2.44 4 4.9 4 2.8 0 5-2.2 5-5 0-2.5-1.84-4.57-4.24-4.93l-.32-.04zM5 17c-1.66 0-3-1.34-3-3s1.34-3 3-3 3 1.34 3 3-1.34 3-3 3zm14 0c-1.66 0-3-1.34-3-3s1.34-3 3-3 3 1.34 3 3-1.34 3-3 3z",
            IconColor = "#C084FC",
            IconBadgeBackground = "#2D1E44",
            Columns = new List<CrudColumn>
            {
                new() { Header = "ID", FixedWidth = 60, ValueSelector = x => ((LlantaMoto)x).Id.ToString() },
                new() { Header = "Marca", WidthStar = 1.2, ValueSelector = x => ((LlantaMoto)x).Marca },
                new() { Header = "Tamaño", WidthStar = 1.1, ValueSelector = x => ((LlantaMoto)x).Tamano },
                new() { Header = "Capas", FixedWidth = 80, ValueSelector = x => ((LlantaMoto)x).NumeroCapas },
                new() { Header = "Modelo", WidthStar = 1.3, ValueSelector = x => ((LlantaMoto)x).Modelo },
                new() { Header = "Precio", FixedWidth = 110, ValueSelector = x => $"${((LlantaMoto)x).Precio:N2}" }
            },
            Fields = new List<CrudField>
            {
                new() { Key = "marca", Label = "Marca", Getter = x => ((LlantaMoto)x).Marca },
                new() { Key = "tamano", Label = "Tamaño", Getter = x => ((LlantaMoto)x).Tamano },
                new() { Key = "capas", Label = "Número de Capas", Getter = x => ((LlantaMoto)x).NumeroCapas },
                new() { Key = "modelo", Label = "Modelo", Getter = x => ((LlantaMoto)x).Modelo },
                new() { Key = "precio", Label = "Precio ($)", Kind = FieldKind.Decimal, Getter = x => ((LlantaMoto)x).Precio.ToString("0.00", CultureInfo.InvariantCulture) }
            },
            LoadItems = () => InventarioRepository.GetLlantasMoto().Cast<object>().ToList(),
            SaveItem = (existing, values) =>
            {
                decimal precio = decimal.Parse(values["precio"], CultureInfo.InvariantCulture);
                if (existing is LlantaMoto item)
                {
                    item.Marca = values["marca"];
                    item.Tamano = values["tamano"];
                    item.NumeroCapas = values["capas"];
                    item.Modelo = values["modelo"];
                    item.Precio = precio;
                    InventarioRepository.UpdateLlantaMoto(item);
                }
                else
                {
                    InventarioRepository.AddLlantaMoto(new LlantaMoto
                    {
                        Marca = values["marca"],
                        Tamano = values["tamano"],
                        NumeroCapas = values["capas"],
                        Modelo = values["modelo"],
                        Precio = precio
                    });
                }
            },
            DeleteItem = x => InventarioRepository.DeleteLlantaMoto((LlantaMoto)x),
            DescribeItem = x => $"la llanta {((LlantaMoto)x).Marca} {((LlantaMoto)x).Modelo}"
        });
    }
}
