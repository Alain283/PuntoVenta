using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Avalonia.Controls;
using PuntoVenta.Models;
using PuntoVenta.Services;
using PuntoVenta.Views.Components;

namespace PuntoVenta.Views.Modulos;

public partial class BujiasView : UserControl
{
    public BujiasView()
    {
        InitializeComponent();

        CrudView.Configure(new CrudConfig
        {
            Title = "Módulo: Bujías",
            Subtitle = "Tabla: bujias (código, marca, número, precio, stock, imagen)",
            AddButtonText = "+ Agregar Bujía",
            IconData = "M7 2v11h3v9l7-12h-4l4-8z",
            IconColor = "#FBBF24",
            IconBadgeBackground = "#422E1A",
            Columns = new List<CrudColumn>
            {
                new() { Header = "ID", FixedWidth = 50, ValueSelector = x => ((Bujia)x).Id.ToString() },
                new() { Header = "Código", AutoFit = true, MinWidth = 140, MaxWidth = 280, ValueSelector = x => ((Bujia)x).Codigo },
                new() { Header = "Marca", WidthStar = 1.3, ValueSelector = x => ((Bujia)x).Marca },
                new() { Header = "Número", WidthStar = 1.1, ValueSelector = x => ((Bujia)x).Numero },
                new() { Header = "Precio", FixedWidth = 100, ValueSelector = x => $"${((Bujia)x).Precio:N2}" },
                new() { Header = "Stock", FixedWidth = 70, ValueSelector = x => ((Bujia)x).Stock.ToString() },
                new() { Header = "Imagen", FixedWidth = 68, IsImage = true, ValueSelector = x => ((Bujia)x).Imagen },
                new() { Header = "Carrito", FixedWidth = 70, IsCart = true }
            },
            Fields = new List<CrudField>
            {
                new() { Key = "codigo", Label = "Código / SKU", Required = false, Getter = x => ((Bujia)x).Codigo },
                new() { Key = "marca", Label = "Marca", Getter = x => ((Bujia)x).Marca },
                new() { Key = "numero", Label = "Número", Getter = x => ((Bujia)x).Numero },
                new() { Key = "precio", Label = "Precio ($)", Kind = FieldKind.Decimal, Getter = x => ((Bujia)x).Precio.ToString("0.00", CultureInfo.InvariantCulture) },
                new() { Key = "stock", Label = "Stock (Existencias)", Kind = FieldKind.Integer, DefaultValue = "1", Getter = x => ((Bujia)x).Stock.ToString() },
                new() { Key = "imagen", Label = "Imagen (Opcional)", Kind = FieldKind.Image, Required = false, Getter = x => ((Bujia)x).Imagen }
            },
            LoadItems = () => InventarioRepository.GetBujias().Cast<object>().ToList(),
            SaveItem = (existing, values) =>
            {
                decimal precio = decimal.Parse(values["precio"], CultureInfo.InvariantCulture);
                int stock = int.Parse(values["stock"]);
                if (existing is Bujia item)
                {
                    item.Codigo = values["codigo"];
                    item.Marca = values["marca"];
                    item.Numero = values["numero"];
                    item.Precio = precio;
                    item.Stock = stock;
                    item.Imagen = ImageStorageService.CommitImage(item.Imagen, values["imagen"]);
                    InventarioRepository.UpdateBujia(item);
                }
                else
                {
                    InventarioRepository.AddBujia(new Bujia
                    {
                        Codigo = values["codigo"],
                        Marca = values["marca"],
                        Numero = values["numero"],
                        Precio = precio,
                        Stock = stock,
                        Imagen = ImageStorageService.CommitImage(null, values["imagen"])
                    });
                }
            },
            DeleteItem = x => InventarioRepository.DeleteBujia((Bujia)x),
            DescribeItem = x => $"la bujía {((Bujia)x).Marca} (#{((Bujia)x).Numero})",
            RequireAdminPasswordOnEdit = true,
            CanAdd = UserSession.IsAdmin,
            CanEdit = UserSession.IsAdmin,
            CanDelete = UserSession.IsAdmin,
            ReadOnlyNotice = UserSession.IsAdmin ? null : "Modo solo lectura (Vendedor): puedes consultar el inventario y vender, pero solo los administradores pueden agregar, editar o eliminar productos.",
            SkuSelector = x => ((Bujia)x).Codigo,
            StockSelector = x => ((Bujia)x).Stock,
            AddStockToExisting = (existing, addedStock) =>
            {
                var item = (Bujia)existing;
                item.Stock += addedStock;
                InventarioRepository.UpdateBujia(item);
            },
            ToCatalogItem = VentasRepository.ToCatalogoItem
        });
    }
}
