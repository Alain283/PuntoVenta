using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Avalonia.Controls;
using PuntoVenta.Models;
using PuntoVenta.Services;
using PuntoVenta.Views.Components;

namespace PuntoVenta.Views.Modulos;

public partial class CadenasView : UserControl
{
    public CadenasView()
    {
        InitializeComponent();

        CrudView.Configure(new CrudConfig
        {
            Title = "Módulo: Cadenas",
            Subtitle = "Tabla: cadenas (código, marca, número, dientes, precio, stock, imagen)",
            AddButtonText = "+ Agregar Cadena",
            IconData = "M3.9 12c0-1.71 1.39-3.1 3.1-3.1h4V7H7c-2.76 0-5 2.24-5 5s2.24 5 5 5h4v-1.9H7c-1.71 0-3.1-1.39-3.1-3.1zM8 13h8v-2H8v2zm9-6h-4v1.9h4c1.71 0 3.1 1.39 3.1 3.1s-1.39 3.1-3.1 3.1h-4V17h4c2.76 0 5-2.24 5-5s-2.24-5-5-5z",
            IconColor = "#60A5FA",
            IconBadgeBackground = "#1E2A44",
            Columns = new List<CrudColumn>
            {
                new() { Header = "ID", FixedWidth = 50, ValueSelector = x => ((Cadena)x).Id.ToString() },
                new() { Header = "Código", AutoFit = true, MinWidth = 140, MaxWidth = 280, ValueSelector = x => ((Cadena)x).Codigo },
                new() { Header = "Marca", WidthStar = 1.2, ValueSelector = x => ((Cadena)x).Marca },
                new() { Header = "Número", WidthStar = 1.0, ValueSelector = x => ((Cadena)x).Numero },
                new() { Header = "Dientes", WidthStar = 1.0, ValueSelector = x => ((Cadena)x).Dientes },
                new() { Header = "Precio", FixedWidth = 100, ValueSelector = x => $"${((Cadena)x).Precio:N2}" },
                new() { Header = "Stock", FixedWidth = 70, ValueSelector = x => ((Cadena)x).Stock.ToString() },
                new() { Header = "Imagen", FixedWidth = 68, IsImage = true, ValueSelector = x => ((Cadena)x).Imagen },
                new() { Header = "Carrito", FixedWidth = 70, IsCart = true }
            },
            Fields = new List<CrudField>
            {
                new() { Key = "codigo", Label = "Código / SKU", Required = false, Getter = x => ((Cadena)x).Codigo },
                new() { Key = "marca", Label = "Marca", Getter = x => ((Cadena)x).Marca },
                new() { Key = "numero", Label = "Número", Getter = x => ((Cadena)x).Numero },
                new() { Key = "dientes", Label = "Dientes", Getter = x => ((Cadena)x).Dientes },
                new() { Key = "precio", Label = "Precio ($)", Kind = FieldKind.Decimal, Getter = x => ((Cadena)x).Precio.ToString("0.00", CultureInfo.InvariantCulture) },
                new() { Key = "stock", Label = "Stock (Existencias)", Kind = FieldKind.Integer, DefaultValue = "1", Getter = x => ((Cadena)x).Stock.ToString() },
                new() { Key = "imagen", Label = "Imagen (Opcional)", Kind = FieldKind.Image, Required = false, Getter = x => ((Cadena)x).Imagen }
            },
            LoadItems = () => InventarioRepository.GetCadenas().Cast<object>().ToList(),
            SaveItem = (existing, values) =>
            {
                decimal precio = decimal.Parse(values["precio"], CultureInfo.InvariantCulture);
                int stock = int.Parse(values["stock"]);
                if (existing is Cadena item)
                {
                    item.Codigo = values["codigo"];
                    item.Marca = values["marca"];
                    item.Numero = values["numero"];
                    item.Dientes = values["dientes"];
                    item.Precio = precio;
                    item.Stock = stock;
                    item.Imagen = ImageStorageService.CommitImage(item.Imagen, values["imagen"]);
                    InventarioRepository.UpdateCadena(item);
                }
                else
                {
                    InventarioRepository.AddCadena(new Cadena
                    {
                        Codigo = values["codigo"],
                        Marca = values["marca"],
                        Numero = values["numero"],
                        Dientes = values["dientes"],
                        Precio = precio,
                        Stock = stock,
                        Imagen = ImageStorageService.CommitImage(null, values["imagen"])
                    });
                }
            },
            DeleteItem = x => InventarioRepository.DeleteCadena((Cadena)x),
            DescribeItem = x => $"la cadena {((Cadena)x).Marca} (#{((Cadena)x).Numero})",
            RequireAdminPasswordOnEdit = true,
            CanAdd = UserSession.IsAdmin,
            CanEdit = UserSession.IsAdmin,
            CanDelete = UserSession.IsAdmin,
            ReadOnlyNotice = UserSession.IsAdmin ? null : "Modo solo lectura (Vendedor): puedes consultar el inventario y vender, pero solo los administradores pueden agregar, editar o eliminar productos.",
            SkuSelector = x => ((Cadena)x).Codigo,
            StockSelector = x => ((Cadena)x).Stock,
            AddStockToExisting = (existing, addedStock) =>
            {
                var item = (Cadena)existing;
                item.Stock += addedStock;
                InventarioRepository.UpdateCadena(item);
            },
            ToCatalogItem = VentasRepository.ToCatalogoItem
        });
    }
}
