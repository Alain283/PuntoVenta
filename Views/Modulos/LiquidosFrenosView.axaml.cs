using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Avalonia.Controls;
using PuntoVenta.Models;
using PuntoVenta.Services;
using PuntoVenta.Views.Components;

namespace PuntoVenta.Views.Modulos;

public partial class LiquidosFrenosView : UserControl
{
    public LiquidosFrenosView()
    {
        InitializeComponent();

        CrudView.Configure(new CrudConfig
        {
            Title = "Módulo: Líquido para Frenos",
            Subtitle = "Tabla: liquidos_frenos (código, marca, contenido ml, precio, stock, imagen)",
            AddButtonText = "+ Agregar Líquido",
            IconData = "M9 3v2h1v4.27L5.1 18.08A2 2 0 0 0 6.85 21h10.3a2 2 0 0 0 1.75-2.92L14 9.27V5h1V3H9zm3 8.5l2.75 5h-5.5L12 11.5z",
            IconColor = "#F87171",
            IconBadgeBackground = "#451A1A",
            Columns = new List<CrudColumn>
            {
                new() { Header = "ID", FixedWidth = 50, ValueSelector = x => ((LiquidoFrenos)x).Id.ToString() },
                new() { Header = "Código", AutoFit = true, MinWidth = 140, MaxWidth = 280, ValueSelector = x => ((LiquidoFrenos)x).Codigo },
                new() { Header = "Marca", WidthStar = 1.4, ValueSelector = x => ((LiquidoFrenos)x).Marca },
                new() { Header = "Contenido", FixedWidth = 110, ValueSelector = x => $"{((LiquidoFrenos)x).ContenidoMl} ml" },
                new() { Header = "Precio", FixedWidth = 100, ValueSelector = x => $"${((LiquidoFrenos)x).Precio:N2}" },
                new() { Header = "Stock", FixedWidth = 70, ValueSelector = x => ((LiquidoFrenos)x).Stock.ToString() },
                new() { Header = "Imagen", FixedWidth = 68, IsImage = true, ValueSelector = x => ((LiquidoFrenos)x).Imagen },
                new() { Header = "Carrito", FixedWidth = 70, IsCart = true }
            },
            Fields = new List<CrudField>
            {
                new() { Key = "codigo", Label = "Código / SKU", Required = false, Getter = x => ((LiquidoFrenos)x).Codigo },
                new() { Key = "marca", Label = "Marca", Getter = x => ((LiquidoFrenos)x).Marca },
                new() { Key = "contenido", Label = "Contenido (ml)", Kind = FieldKind.Integer, Getter = x => ((LiquidoFrenos)x).ContenidoMl.ToString() },
                new() { Key = "precio", Label = "Precio ($)", Kind = FieldKind.Decimal, Getter = x => ((LiquidoFrenos)x).Precio.ToString("0.00", CultureInfo.InvariantCulture) },
                new() { Key = "stock", Label = "Stock (Existencias)", Kind = FieldKind.Integer, DefaultValue = "1", Getter = x => ((LiquidoFrenos)x).Stock.ToString() },
                new() { Key = "imagen", Label = "Imagen (Opcional)", Kind = FieldKind.Image, Required = false, Getter = x => ((LiquidoFrenos)x).Imagen }
            },
            LoadItems = () => InventarioRepository.GetLiquidosFrenos().Cast<object>().ToList(),
            SaveItem = (existing, values) =>
            {
                int contenidoMl = int.Parse(values["contenido"]);
                decimal precio = decimal.Parse(values["precio"], CultureInfo.InvariantCulture);
                int stock = int.Parse(values["stock"]);
                if (existing is LiquidoFrenos item)
                {
                    item.Codigo = values["codigo"];
                    item.Marca = values["marca"];
                    item.ContenidoMl = contenidoMl;
                    item.Precio = precio;
                    item.Stock = stock;
                    item.Imagen = ImageStorageService.CommitImage(item.Imagen, values["imagen"]);
                    InventarioRepository.UpdateLiquidoFrenos(item);
                }
                else
                {
                    InventarioRepository.AddLiquidoFrenos(new LiquidoFrenos
                    {
                        Codigo = values["codigo"],
                        Marca = values["marca"],
                        ContenidoMl = contenidoMl,
                        Precio = precio,
                        Stock = stock,
                        Imagen = ImageStorageService.CommitImage(null, values["imagen"])
                    });
                }
            },
            DeleteItem = x => InventarioRepository.DeleteLiquidoFrenos((LiquidoFrenos)x),
            DescribeItem = x => $"el líquido para frenos {((LiquidoFrenos)x).Marca} ({((LiquidoFrenos)x).ContenidoMl} ml)",
            RequireAdminPasswordOnEdit = true,
            CanAdd = UserSession.IsAdmin,
            CanEdit = UserSession.IsAdmin,
            CanDelete = UserSession.IsAdmin,
            ReadOnlyNotice = UserSession.IsAdmin ? null : "Modo solo lectura (Vendedor): puedes consultar el inventario y vender, pero solo los administradores pueden agregar, editar o eliminar productos.",
            SkuSelector = x => ((LiquidoFrenos)x).Codigo,
            StockSelector = x => ((LiquidoFrenos)x).Stock,
            AddStockToExisting = (existing, addedStock) =>
            {
                var item = (LiquidoFrenos)existing;
                item.Stock += addedStock;
                InventarioRepository.UpdateLiquidoFrenos(item);
            },
            ToCatalogItem = VentasRepository.ToCatalogoItem
        });
    }
}
