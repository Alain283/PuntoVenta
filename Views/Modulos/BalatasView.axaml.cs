using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Avalonia.Controls;
using PuntoVenta.Models;
using PuntoVenta.Services;
using PuntoVenta.Views.Components;

namespace PuntoVenta.Views.Modulos;

public partial class BalatasView : UserControl
{
    public BalatasView()
    {
        InitializeComponent();

        CrudView.Configure(new CrudConfig
        {
            Title = "Módulo: Balatas",
            Subtitle = "Tabla: balatas (código, marca, número, modelo, tipo, precio, stock, imagen)",
            AddButtonText = "+ Agregar Balata",
            IconData = "M12 2a10 10 0 1 0 10 10A10 10 0 0 0 12 2zm0 16a6 6 0 1 1 6-6 6 6 0 0 1-6 6zm5.5-10.5l-2 2A4 4 0 0 1 16 12a4 4 0 0 1-.5 1.9l2 2A7 7 0 0 0 19 12a7 7 0 0 0-1.5-4.5z",
            IconColor = "#C084FC",
            IconBadgeBackground = "#2D1E44",
            Columns = new List<CrudColumn>
            {
                new() { Header = "ID", FixedWidth = 50, ValueSelector = x => ((Balata)x).Id.ToString() },
                new() { Header = "Código", AutoFit = true, MinWidth = 140, MaxWidth = 280, ValueSelector = x => ((Balata)x).Codigo },
                new() { Header = "Marca", WidthStar = 1.2, ValueSelector = x => ((Balata)x).Marca },
                new() { Header = "Número", WidthStar = 1.0, ValueSelector = x => ((Balata)x).Numero },
                new() { Header = "Modelo", WidthStar = 1.1, ValueSelector = x => ((Balata)x).Modelo },
                new() { Header = "Tipo", WidthStar = 0.9, ValueSelector = x => ((Balata)x).Tipo },
                new() { Header = "Precio", FixedWidth = 100, ValueSelector = x => $"${((Balata)x).Precio:N2}" },
                new() { Header = "Stock", FixedWidth = 70, ValueSelector = x => ((Balata)x).Stock.ToString() },
                new() { Header = "Imagen", FixedWidth = 68, IsImage = true, ValueSelector = x => ((Balata)x).Imagen },
                new() { Header = "Carrito", FixedWidth = 70, IsCart = true }
            },
            Fields = new List<CrudField>
            {
                new() { Key = "codigo", Label = "Código / SKU", Required = false, Getter = x => ((Balata)x).Codigo },
                new() { Key = "marca", Label = "Marca", Getter = x => ((Balata)x).Marca },
                new() { Key = "numero", Label = "Número", Getter = x => ((Balata)x).Numero },
                new() { Key = "modelo", Label = "Modelo", Required = false, Getter = x => ((Balata)x).Modelo },
                new()
                {
                    Key = "tipo",
                    Label = "Tipo",
                    Kind = FieldKind.Choice,
                    Choices = new[] { "Liso", "Cruzado", "Codo" },
                    Getter = x => ((Balata)x).Tipo
                },
                new() { Key = "precio", Label = "Precio ($)", Kind = FieldKind.Decimal, Getter = x => ((Balata)x).Precio.ToString("0.00", CultureInfo.InvariantCulture) },
                new() { Key = "stock", Label = "Stock (Existencias)", Kind = FieldKind.Integer, DefaultValue = "1", Getter = x => ((Balata)x).Stock.ToString() },
                new() { Key = "imagen", Label = "Imagen (Opcional)", Kind = FieldKind.Image, Required = false, Getter = x => ((Balata)x).Imagen }
            },
            LoadItems = () => InventarioRepository.GetBalatas().Cast<object>().ToList(),
            SaveItem = (existing, values) =>
            {
                decimal precio = decimal.Parse(values["precio"], CultureInfo.InvariantCulture);
                int stock = int.Parse(values["stock"]);
                if (existing is Balata item)
                {
                    item.Codigo = values["codigo"];
                    item.Marca = values["marca"];
                    item.Numero = values["numero"];
                    item.Modelo = values["modelo"];
                    item.Tipo = values["tipo"];
                    item.Precio = precio;
                    item.Stock = stock;
                    item.Imagen = ImageStorageService.CommitImage(item.Imagen, values["imagen"]);
                    InventarioRepository.UpdateBalata(item);
                }
                else
                {
                    InventarioRepository.AddBalata(new Balata
                    {
                        Codigo = values["codigo"],
                        Marca = values["marca"],
                        Numero = values["numero"],
                        Modelo = values["modelo"],
                        Tipo = values["tipo"],
                        Precio = precio,
                        Stock = stock,
                        Imagen = ImageStorageService.CommitImage(null, values["imagen"])
                    });
                }
            },
            DeleteItem = x => InventarioRepository.DeleteBalata((Balata)x),
            DescribeItem = x => $"la balata {((Balata)x).Marca} (#{((Balata)x).Numero})",
            RequireAdminPasswordOnEdit = true,
            CanAdd = UserSession.IsAdmin,
            CanEdit = UserSession.IsAdmin,
            CanDelete = UserSession.IsAdmin,
            ReadOnlyNotice = UserSession.IsAdmin ? null : "Modo solo lectura (Vendedor): puedes consultar el inventario y vender, pero solo los administradores pueden agregar, editar o eliminar productos.",
            SkuSelector = x => ((Balata)x).Codigo,
            StockSelector = x => ((Balata)x).Stock,
            AddStockToExisting = (existing, addedStock) =>
            {
                var item = (Balata)existing;
                item.Stock += addedStock;
                InventarioRepository.UpdateBalata(item);
            },
            ToCatalogItem = VentasRepository.ToCatalogoItem
        });
    }
}
