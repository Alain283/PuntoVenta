using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Avalonia.Controls;
using PuntoVenta.Models;
using PuntoVenta.Services;
using PuntoVenta.Views.Components;

namespace PuntoVenta.Views.Modulos;

public partial class BalerosView : UserControl
{
    public BalerosView()
    {
        InitializeComponent();

        CrudView.Configure(new CrudConfig
        {
            Title = "Módulo: Baleros",
            Subtitle = "Tabla: baleros (código, marca, número, precio, stock, imagen)",
            AddButtonText = "+ Agregar Balero",
            IconData = "M12 2a10 10 0 1 0 10 10A10 10 0 0 0 12 2zm0 3a7 7 0 1 1-7 7 7 7 0 0 1 7-7zm0 3a4 4 0 1 0 4 4 4 4 0 0 0-4-4zm0 2.5a1.5 1.5 0 1 1-1.5 1.5A1.5 1.5 0 0 1 12 10.5z",
            IconColor = "#34D399",
            IconBadgeBackground = "#1E3836",
            Columns = new List<CrudColumn>
            {
                new() { Header = "ID", FixedWidth = 50, ValueSelector = x => ((Balero)x).Id.ToString() },
                new() { Header = "Código", AutoFit = true, MinWidth = 140, MaxWidth = 280, ValueSelector = x => ((Balero)x).Codigo },
                new() { Header = "Marca", WidthStar = 1.3, ValueSelector = x => ((Balero)x).Marca },
                new() { Header = "Número", WidthStar = 1.0, ValueSelector = x => ((Balero)x).Numero.ToString() },
                new() { Header = "Precio", FixedWidth = 100, ValueSelector = x => $"${((Balero)x).Precio:N2}" },
                new() { Header = "Stock", FixedWidth = 70, ValueSelector = x => ((Balero)x).Stock.ToString() },
                new() { Header = "Imagen", FixedWidth = 68, IsImage = true, ValueSelector = x => ((Balero)x).Imagen },
                new() { Header = "Carrito", FixedWidth = 70, IsCart = true }
            },
            Fields = new List<CrudField>
            {
                new() { Key = "codigo", Label = "Código / SKU", Required = false, Getter = x => ((Balero)x).Codigo },
                new() { Key = "marca", Label = "Marca", Getter = x => ((Balero)x).Marca },
                new() { Key = "numero", Label = "Número", Kind = FieldKind.Integer, Getter = x => ((Balero)x).Numero.ToString() },
                new() { Key = "precio", Label = "Precio ($)", Kind = FieldKind.Decimal, Getter = x => ((Balero)x).Precio.ToString("0.00", CultureInfo.InvariantCulture) },
                new() { Key = "stock", Label = "Stock (Existencias)", Kind = FieldKind.Integer, DefaultValue = "1", Getter = x => ((Balero)x).Stock.ToString() },
                new() { Key = "imagen", Label = "Imagen (Opcional)", Kind = FieldKind.Image, Required = false, Getter = x => ((Balero)x).Imagen }
            },
            LoadItems = () => InventarioRepository.GetBaleros().Cast<object>().ToList(),
            SaveItem = (existing, values) =>
            {
                int numero = int.Parse(values["numero"]);
                decimal precio = decimal.Parse(values["precio"], CultureInfo.InvariantCulture);
                int stock = int.Parse(values["stock"]);
                if (existing is Balero item)
                {
                    item.Codigo = values["codigo"];
                    item.Marca = values["marca"];
                    item.Numero = numero;
                    item.Precio = precio;
                    item.Stock = stock;
                    item.Imagen = ImageStorageService.CommitImage(item.Imagen, values["imagen"]);
                    InventarioRepository.UpdateBalero(item);
                }
                else
                {
                    InventarioRepository.AddBalero(new Balero
                    {
                        Codigo = values["codigo"],
                        Marca = values["marca"],
                        Numero = numero,
                        Precio = precio,
                        Stock = stock,
                        Imagen = ImageStorageService.CommitImage(null, values["imagen"])
                    });
                }
            },
            DeleteItem = x => InventarioRepository.DeleteBalero((Balero)x),
            DescribeItem = x => $"el balero {((Balero)x).Marca} (#{((Balero)x).Numero})",
            RequireAdminPasswordOnEdit = true,
            CanAdd = UserSession.IsAdmin,
            CanEdit = UserSession.IsAdmin,
            CanDelete = UserSession.IsAdmin,
            ReadOnlyNotice = UserSession.IsAdmin ? null : "Modo solo lectura (Vendedor): puedes consultar el inventario y vender, pero solo los administradores pueden agregar, editar o eliminar productos.",
            SkuSelector = x => ((Balero)x).Codigo,
            StockSelector = x => ((Balero)x).Stock,
            AddStockToExisting = (existing, addedStock) =>
            {
                var item = (Balero)existing;
                item.Stock += addedStock;
                InventarioRepository.UpdateBalero(item);
            },
            ToCatalogItem = VentasRepository.ToCatalogoItem
        });
    }
}
