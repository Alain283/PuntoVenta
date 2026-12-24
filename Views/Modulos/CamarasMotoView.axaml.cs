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
            Subtitle = "Tabla: camaras_motocicleta (código, marca, tamaño, precio, stock, imagen)",
            AddButtonText = "+ Agregar Cámara",
            IconData = "M12 2C6.48 2 2 6.48 2 12s4.48 10 10 10 10-4.48 10-10S17.52 2 12 2zm0 16c-3.31 0-6-2.69-6-6s2.69-6 6-6 6 2.69 6 6-2.69 6-6 6zm0-8c-1.1 0-2 .9-2 2s.9 2 2 2 2-.9 2-2-.9-2-2-2z",
            IconColor = "#FBBF24",
            IconBadgeBackground = "#422E1A",
            Columns = new List<CrudColumn>
            {
                new() { Header = "ID", FixedWidth = 50, ValueSelector = x => ((CamaraMoto)x).Id.ToString() },
                new() { Header = "Código", AutoFit = true, MinWidth = 140, MaxWidth = 280, ValueSelector = x => ((CamaraMoto)x).Codigo },
                new() { Header = "Marca", WidthStar = 1.2, ValueSelector = x => ((CamaraMoto)x).Marca },
                new() { Header = "Tamaño", WidthStar = 1.2, ValueSelector = x => ((CamaraMoto)x).Tamano },
                new() { Header = "Precio", FixedWidth = 100, ValueSelector = x => $"${((CamaraMoto)x).Precio:N2}" },
                new() { Header = "Stock", FixedWidth = 70, ValueSelector = x => ((CamaraMoto)x).Stock.ToString() },
                new() { Header = "Imagen", FixedWidth = 68, IsImage = true, ValueSelector = x => ((CamaraMoto)x).Imagen },
                new() { Header = "Carrito", FixedWidth = 70, IsCart = true }
            },
            Fields = new List<CrudField>
            {
                new() { Key = "codigo", Label = "Código / SKU", Required = false, Getter = x => ((CamaraMoto)x).Codigo },
                new() { Key = "marca", Label = "Marca", Getter = x => ((CamaraMoto)x).Marca },
                new() { Key = "tamano", Label = "Tamaño", Getter = x => ((CamaraMoto)x).Tamano },
                new() { Key = "precio", Label = "Precio ($)", Kind = FieldKind.Decimal, Getter = x => ((CamaraMoto)x).Precio.ToString("0.00", CultureInfo.InvariantCulture) },
                new() { Key = "stock", Label = "Stock (Existencias)", Kind = FieldKind.Integer, DefaultValue = "1", Getter = x => ((CamaraMoto)x).Stock.ToString() },
                new() { Key = "imagen", Label = "Imagen (Opcional)", Kind = FieldKind.Image, Required = false, Getter = x => ((CamaraMoto)x).Imagen }
            },
            LoadItems = () => InventarioRepository.GetCamarasMoto().Cast<object>().ToList(),
            SaveItem = (existing, values) =>
            {
                decimal precio = decimal.Parse(values["precio"], CultureInfo.InvariantCulture);
                int stock = int.Parse(values["stock"]);
                if (existing is CamaraMoto item)
                {
                    item.Codigo = values["codigo"];
                    item.Marca = values["marca"];
                    item.Tamano = values["tamano"];
                    item.Precio = precio;
                    item.Stock = stock;
                    item.Imagen = ImageStorageService.CommitImage(item.Imagen, values["imagen"]);
                    InventarioRepository.UpdateCamaraMoto(item);
                }
                else
                {
                    InventarioRepository.AddCamaraMoto(new CamaraMoto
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
            DeleteItem = x => InventarioRepository.DeleteCamaraMoto((CamaraMoto)x),
            DescribeItem = x => $"la cámara {((CamaraMoto)x).Marca} ({((CamaraMoto)x).Tamano})",
            RequireAdminPasswordOnEdit = true,
            CanAdd = UserSession.IsAdmin,
            CanEdit = UserSession.IsAdmin,
            CanDelete = UserSession.IsAdmin,
            ReadOnlyNotice = UserSession.IsAdmin ? null : "Modo solo lectura (Vendedor): puedes consultar el inventario y vender, pero solo los administradores pueden agregar, editar o eliminar productos.",
            SkuSelector = x => ((CamaraMoto)x).Codigo,
            StockSelector = x => ((CamaraMoto)x).Stock,
            AddStockToExisting = (existing, addedStock) =>
            {
                var item = (CamaraMoto)existing;
                item.Stock += addedStock;
                InventarioRepository.UpdateCamaraMoto(item);
            },
            ToCatalogItem = VentasRepository.ToCatalogoItem
        });
    }
}
