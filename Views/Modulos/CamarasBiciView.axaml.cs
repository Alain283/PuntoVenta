using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Avalonia.Controls;
using PuntoVenta.Models;
using PuntoVenta.Services;
using PuntoVenta.Views.Components;

namespace PuntoVenta.Views.Modulos;

public partial class CamarasBiciView : UserControl
{
    public CamarasBiciView()
    {
        InitializeComponent();

        CrudView.Configure(new CrudConfig
        {
            Title = "Módulo: Cámaras de Bicicleta",
            Subtitle = "Tabla: camaras_bicicleta (código, marca, tamaño, precio, stock, imagen)",
            AddButtonText = "+ Agregar Cámara",
            IconData = "M12 2C6.48 2 2 6.48 2 12s4.48 10 10 10 10-4.48 10-10S17.52 2 12 2zm0 16c-3.31 0-6-2.69-6-6s2.69-6 6-6 6 2.69 6 6-2.69 6-6 6zm0-8c-1.1 0-2 .9-2 2s.9 2 2 2 2-.9 2-2-.9-2-2-2z",
            IconColor = "#FBBF24",
            IconBadgeBackground = "#422E1A",
            Columns = new List<CrudColumn>
            {
                new() { Header = "ID", FixedWidth = 50, ValueSelector = x => ((CamaraBici)x).Id.ToString() },
                new() { Header = "Código", AutoFit = true, MinWidth = 140, MaxWidth = 280, ValueSelector = x => ((CamaraBici)x).Codigo },
                new() { Header = "Marca", WidthStar = 1.2, ValueSelector = x => ((CamaraBici)x).Marca },
                new() { Header = "Tamaño", WidthStar = 1.2, ValueSelector = x => ((CamaraBici)x).Tamano },
                new() { Header = "Precio", FixedWidth = 100, ValueSelector = x => $"${((CamaraBici)x).Precio:N2}" },
                new() { Header = "Stock", FixedWidth = 70, ValueSelector = x => ((CamaraBici)x).Stock.ToString() },
                new() { Header = "Imagen", FixedWidth = 68, IsImage = true, ValueSelector = x => ((CamaraBici)x).Imagen },
                new() { Header = "Carrito", FixedWidth = 70, IsCart = true }
            },
            Fields = new List<CrudField>
            {
                new() { Key = "codigo", Label = "Código / SKU", Required = false, Getter = x => ((CamaraBici)x).Codigo },
                new() { Key = "marca", Label = "Marca", Getter = x => ((CamaraBici)x).Marca },
                new() { Key = "tamano", Label = "Tamaño", Getter = x => ((CamaraBici)x).Tamano },
                new() { Key = "precio", Label = "Precio ($)", Kind = FieldKind.Decimal, Getter = x => ((CamaraBici)x).Precio.ToString("0.00", CultureInfo.InvariantCulture) },
                new() { Key = "stock", Label = "Stock (Existencias)", Kind = FieldKind.Integer, DefaultValue = "1", Getter = x => ((CamaraBici)x).Stock.ToString() },
                new() { Key = "imagen", Label = "Imagen (Opcional)", Kind = FieldKind.Image, Required = false, Getter = x => ((CamaraBici)x).Imagen }
            },
            LoadItems = () => InventarioRepository.GetCamarasBici().Cast<object>().ToList(),
            SaveItem = (existing, values) =>
            {
                decimal precio = decimal.Parse(values["precio"], CultureInfo.InvariantCulture);
                int stock = int.Parse(values["stock"]);
                if (existing is CamaraBici item)
                {
                    item.Codigo = values["codigo"];
                    item.Marca = values["marca"];
                    item.Tamano = values["tamano"];
                    item.Precio = precio;
                    item.Stock = stock;
                    item.Imagen = ImageStorageService.CommitImage(item.Imagen, values["imagen"]);
                    InventarioRepository.UpdateCamaraBici(item);
                }
                else
                {
                    InventarioRepository.AddCamaraBici(new CamaraBici
                    {
                        Codigo = values["codigo"],
                        Marca = values["marca"],
                        Tamano = values["tamano"],
                        Precio = precio,
                        Stock = stock,
                        Imagen = ImageStorageService.CommitImage(null, values["imagen"])
                    });
                }
            },
            DeleteItem = x => InventarioRepository.DeleteCamaraBici((CamaraBici)x),
            DescribeItem = x => $"la cámara {((CamaraBici)x).Marca} ({((CamaraBici)x).Tamano})",
            RequireAdminPasswordOnEdit = true,
            CanAdd = UserSession.IsAdmin,
            CanEdit = UserSession.IsAdmin,
            CanDelete = UserSession.IsAdmin,
            ReadOnlyNotice = UserSession.IsAdmin ? null : "Modo solo lectura (Vendedor): puedes consultar el inventario y vender, pero solo los administradores pueden agregar, editar o eliminar productos.",
            SkuSelector = x => ((CamaraBici)x).Codigo,
            StockSelector = x => ((CamaraBici)x).Stock,
            AddStockToExisting = (existing, addedStock) =>
            {
                var item = (CamaraBici)existing;
                item.Stock += addedStock;
                InventarioRepository.UpdateCamaraBici(item);
            },
            ToCatalogItem = VentasRepository.ToCatalogoItem
        });
    }
}
