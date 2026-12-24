using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Avalonia.Controls;
using PuntoVenta.Models;
using PuntoVenta.Services;
using PuntoVenta.Views.Components;

namespace PuntoVenta.Views.Modulos;

public partial class LlantasBiciView : UserControl
{
    public LlantasBiciView()
    {
        InitializeComponent();

        CrudView.Configure(new CrudConfig
        {
            Title = "Módulo: Llantas de Bicicleta",
            Subtitle = "Tabla: llantas_bicicleta (código, marca, tipo circular/cuadrado, medida, precio, stock, imagen)",
            AddButtonText = "+ Agregar Llanta",
            IconData = "M15.5 5.5c1.1 0 2-.9 2-2s-.9-2-2-2-2 .9-2 2 .9 2 2 2zM5 12c-2.8 0-5 2.2-5 5s2.2 5 5 5 5-2.2 5-5-2.2-5-5-5zm0 8.5c-1.9 0-3.5-1.6-3.5-3.5s1.6-3.5 3.5-3.5 3.5 1.6 3.5 3.5-1.6 3.5-3.5 3.5zm7.8-10l-1.4-2.4c-.4-.7-1.1-1.1-1.9-1.1H5v2h4.1l1.8 3-2.3 3.8C8.1 14.5 7.1 14 6 14v2c1.1 0 2 .9 2 2s-.9 2-2 2v2c2.2 0 4-1.8 4-4 0-.4-.1-.7-.2-1l2.4-4h2.9l-1.9 4.3c-.3.6-.1 1.4.4 1.8l3.1 2.3c.3.2.7.3 1.1.3s.8-.1 1.1-.3l3.5-2.6-1.2-1.6-2.9 2.2-2.3-1.7 2.2-4.9c.3-.7.1-1.5-.5-1.9l-3.3-2.5h-1.5zM19 12c-2.8 0-5 2.2-5 5s2.2 5 5 5 5-2.2 5-5-2.2-5-5-5zm0 8.5c-1.9 0-3.5-1.6-3.5-3.5s1.6-3.5 3.5-3.5 3.5 1.6 3.5 3.5-1.6 3.5-3.5 3.5z",
            IconColor = "#34D399",
            IconBadgeBackground = "#1E3836",
            Columns = new List<CrudColumn>
            {
                new() { Header = "ID", FixedWidth = 50, ValueSelector = x => ((LlantaBici)x).Id.ToString() },
                new() { Header = "Código", AutoFit = true, MinWidth = 140, MaxWidth = 280, ValueSelector = x => ((LlantaBici)x).Codigo },
                new() { Header = "Marca", WidthStar = 1.2, ValueSelector = x => ((LlantaBici)x).Marca },
                new() { Header = "Tipo", WidthStar = 1.0, ValueSelector = x => ((LlantaBici)x).Tipo },
                new() { Header = "Medida", WidthStar = 1.1, ValueSelector = x => ((LlantaBici)x).Medida },
                new() { Header = "Precio", FixedWidth = 100, ValueSelector = x => $"${((LlantaBici)x).Precio:N2}" },
                new() { Header = "Stock", FixedWidth = 70, ValueSelector = x => ((LlantaBici)x).Stock.ToString() },
                new() { Header = "Imagen", FixedWidth = 68, IsImage = true, ValueSelector = x => ((LlantaBici)x).Imagen },
                new() { Header = "Carrito", FixedWidth = 70, IsCart = true }
            },
            Fields = new List<CrudField>
            {
                new() { Key = "codigo", Label = "Código / SKU", Required = false, Getter = x => ((LlantaBici)x).Codigo },
                new() { Key = "marca", Label = "Marca", Getter = x => ((LlantaBici)x).Marca },
                new()
                {
                    Key = "tipo",
                    Label = "Tipo",
                    Kind = FieldKind.Choice,
                    Choices = new[] { "Circular", "Cuadrado" },
                    Getter = x => ((LlantaBici)x).Tipo
                },
                new() { Key = "medida", Label = "Medida", Getter = x => ((LlantaBici)x).Medida },
                new() { Key = "precio", Label = "Precio ($)", Kind = FieldKind.Decimal, Getter = x => ((LlantaBici)x).Precio.ToString("0.00", CultureInfo.InvariantCulture) },
                new() { Key = "stock", Label = "Stock (Existencias)", Kind = FieldKind.Integer, DefaultValue = "1", Getter = x => ((LlantaBici)x).Stock.ToString() },
                new() { Key = "imagen", Label = "Imagen (Opcional)", Kind = FieldKind.Image, Required = false, Getter = x => ((LlantaBici)x).Imagen }
            },
            LoadItems = () => InventarioRepository.GetLlantasBici().Cast<object>().ToList(),
            SaveItem = (existing, values) =>
            {
                decimal precio = decimal.Parse(values["precio"], CultureInfo.InvariantCulture);
                int stock = int.Parse(values["stock"]);
                if (existing is LlantaBici item)
                {
                    item.Codigo = values["codigo"];
                    item.Marca = values["marca"];
                    item.Tipo = values["tipo"];
                    item.Medida = values["medida"];
                    item.Precio = precio;
                    item.Stock = stock;
                    item.Imagen = ImageStorageService.CommitImage(item.Imagen, values["imagen"]);
                    InventarioRepository.UpdateLlantaBici(item);
                }
                else
                {
                    InventarioRepository.AddLlantaBici(new LlantaBici
                    {
                        Codigo = values["codigo"],
                        Marca = values["marca"],
                        Tipo = values["tipo"],
                        Medida = values["medida"],
                        Precio = precio,
                        Stock = stock,
                        Imagen = ImageStorageService.CommitImage(null, values["imagen"])
                    });
                }
            },
            DeleteItem = x => InventarioRepository.DeleteLlantaBici((LlantaBici)x),
            DescribeItem = x => $"la llanta {((LlantaBici)x).Marca} ({((LlantaBici)x).Medida})",
            RequireAdminPasswordOnEdit = true,
            CanAdd = UserSession.IsAdmin,
            CanEdit = UserSession.IsAdmin,
            CanDelete = UserSession.IsAdmin,
            ReadOnlyNotice = UserSession.IsAdmin ? null : "Modo solo lectura (Vendedor): puedes consultar el inventario y vender, pero solo los administradores pueden agregar, editar o eliminar productos.",
            SkuSelector = x => ((LlantaBici)x).Codigo,
            StockSelector = x => ((LlantaBici)x).Stock,
            AddStockToExisting = (existing, addedStock) =>
            {
                var item = (LlantaBici)existing;
                item.Stock += addedStock;
                InventarioRepository.UpdateLlantaBici(item);
            },
            ToCatalogItem = VentasRepository.ToCatalogoItem
        });
    }
}
