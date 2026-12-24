using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Avalonia.Controls;
using PuntoVenta.Models;
using PuntoVenta.Services;
using PuntoVenta.Views.Components;

namespace PuntoVenta.Views.Modulos;

public partial class CamarasCarroView : UserControl
{
    public CamarasCarroView()
    {
        InitializeComponent();

        CrudView.Configure(new CrudConfig
        {
            Title = "Módulo: Cámaras de Carro",
            Subtitle = "Tabla: camaras_carro (código, marca, rin, precio, stock, imagen)",
            AddButtonText = "+ Agregar Cámara",
            IconData = "M12 2C6.48 2 2 6.48 2 12s4.48 10 10 10 10-4.48 10-10S17.52 2 12 2zm0 16c-3.31 0-6-2.69-6-6s2.69-6 6-6 6 2.69 6 6-2.69 6-6 6zm0-8c-1.1 0-2 .9-2 2s.9 2 2 2 2-.9 2-2-.9-2-2-2z",
            IconColor = "#FBBF24",
            IconBadgeBackground = "#422E1A",
            Columns = new List<CrudColumn>
            {
                new() { Header = "ID", FixedWidth = 50, ValueSelector = x => ((CamaraCarro)x).Id.ToString() },
                new() { Header = "Código", AutoFit = true, MinWidth = 140, MaxWidth = 280, ValueSelector = x => ((CamaraCarro)x).Codigo },
                new() { Header = "Marca", WidthStar = 1.2, ValueSelector = x => ((CamaraCarro)x).Marca },
                new() { Header = "Rin", WidthStar = 1.2, ValueSelector = x => ((CamaraCarro)x).Rin },
                new() { Header = "Precio", FixedWidth = 100, ValueSelector = x => $"${((CamaraCarro)x).Precio:N2}" },
                new() { Header = "Stock", FixedWidth = 70, ValueSelector = x => ((CamaraCarro)x).Stock.ToString() },
                new() { Header = "Imagen", FixedWidth = 68, IsImage = true, ValueSelector = x => ((CamaraCarro)x).Imagen },
                new() { Header = "Carrito", FixedWidth = 70, IsCart = true }
            },
            Fields = new List<CrudField>
            {
                new() { Key = "codigo", Label = "Código / SKU", Required = false, Getter = x => ((CamaraCarro)x).Codigo },
                new() { Key = "marca", Label = "Marca", Getter = x => ((CamaraCarro)x).Marca },
                new() { Key = "rin", Label = "Rin", Getter = x => ((CamaraCarro)x).Rin },
                new() { Key = "precio", Label = "Precio ($)", Kind = FieldKind.Decimal, Getter = x => ((CamaraCarro)x).Precio.ToString("0.00", CultureInfo.InvariantCulture) },
                new() { Key = "stock", Label = "Stock (Existencias)", Kind = FieldKind.Integer, DefaultValue = "1", Getter = x => ((CamaraCarro)x).Stock.ToString() },
                new() { Key = "imagen", Label = "Imagen (Opcional)", Kind = FieldKind.Image, Required = false, Getter = x => ((CamaraCarro)x).Imagen }
            },
            LoadItems = () => InventarioRepository.GetCamarasCarro().Cast<object>().ToList(),
            SaveItem = (existing, values) =>
            {
                decimal precio = decimal.Parse(values["precio"], CultureInfo.InvariantCulture);
                int stock = int.Parse(values["stock"]);
                if (existing is CamaraCarro item)
                {
                    item.Codigo = values["codigo"];
                    item.Marca = values["marca"];
                    item.Rin = values["rin"];
                    item.Precio = precio;
                    item.Stock = stock;
                    item.Imagen = ImageStorageService.CommitImage(item.Imagen, values["imagen"]);
                    InventarioRepository.UpdateCamaraCarro(item);
                }
                else
                {
                    InventarioRepository.AddCamaraCarro(new CamaraCarro
                    {
                        Codigo = values["codigo"],
                        Marca = values["marca"],
                        Rin = values["rin"],
                        Precio = precio,
                        Stock = stock,
                        Imagen = ImageStorageService.CommitImage(null, values["imagen"])
                    });
                }
            },
            DeleteItem = x => InventarioRepository.DeleteCamaraCarro((CamaraCarro)x),
            DescribeItem = x => $"la cámara {((CamaraCarro)x).Marca} ({((CamaraCarro)x).Rin})",
            RequireAdminPasswordOnEdit = true,
            CanAdd = UserSession.IsAdmin,
            CanEdit = UserSession.IsAdmin,
            CanDelete = UserSession.IsAdmin,
            ReadOnlyNotice = UserSession.IsAdmin ? null : "Modo solo lectura (Vendedor): puedes consultar el inventario y vender, pero solo los administradores pueden agregar, editar o eliminar productos.",
            SkuSelector = x => ((CamaraCarro)x).Codigo,
            StockSelector = x => ((CamaraCarro)x).Stock,
            AddStockToExisting = (existing, addedStock) =>
            {
                var item = (CamaraCarro)existing;
                item.Stock += addedStock;
                InventarioRepository.UpdateCamaraCarro(item);
            },
            ToCatalogItem = VentasRepository.ToCatalogoItem
        });
    }
}
