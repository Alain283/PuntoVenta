using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Avalonia.Controls;
using PuntoVenta.Models;
using PuntoVenta.Services;
using PuntoVenta.Views.Components;

namespace PuntoVenta.Views.Modulos;

public partial class LubricantesMultipropositoView : UserControl
{
    public LubricantesMultipropositoView()
    {
        InitializeComponent();

        CrudView.Configure(new CrudConfig
        {
            Title = "Módulo: Lubricante Multipropósito",
            Subtitle = "Tabla: lubricantes_multiproposito (código, nombre, contenido ml, precio, stock, imagen)",
            AddButtonText = "+ Agregar Lubricante",
            IconData = "M7 2h6v2H7V2zm1 3h4l1 2h3a1 1 0 0 1 1 1v12a2 2 0 0 1-2 2H6a2 2 0 0 1-2-2V8a1 1 0 0 1 1-1h2l1-2zm-1 5v9h8v-9H7z",
            IconColor = "#34D399",
            IconBadgeBackground = "#14332B",
            Columns = new List<CrudColumn>
            {
                new() { Header = "ID", FixedWidth = 50, ValueSelector = x => ((LubricanteMultiproposito)x).Id.ToString() },
                new() { Header = "Código", AutoFit = true, MinWidth = 140, MaxWidth = 280, ValueSelector = x => ((LubricanteMultiproposito)x).Codigo },
                new() { Header = "Nombre", WidthStar = 1.4, ValueSelector = x => ((LubricanteMultiproposito)x).Nombre },
                new() { Header = "Contenido", FixedWidth = 110, ValueSelector = x => $"{((LubricanteMultiproposito)x).ContenidoMl} ml" },
                new() { Header = "Precio", FixedWidth = 100, ValueSelector = x => $"${((LubricanteMultiproposito)x).Precio:N2}" },
                new() { Header = "Stock", FixedWidth = 70, ValueSelector = x => ((LubricanteMultiproposito)x).Stock.ToString() },
                new() { Header = "Imagen", FixedWidth = 68, IsImage = true, ValueSelector = x => ((LubricanteMultiproposito)x).Imagen },
                new() { Header = "Carrito", FixedWidth = 70, IsCart = true }
            },
            Fields = new List<CrudField>
            {
                new() { Key = "codigo", Label = "Código / SKU", Required = false, Getter = x => ((LubricanteMultiproposito)x).Codigo },
                new() { Key = "nombre", Label = "Nombre", Getter = x => ((LubricanteMultiproposito)x).Nombre },
                new() { Key = "contenido", Label = "Contenido (ml)", Kind = FieldKind.Integer, Getter = x => ((LubricanteMultiproposito)x).ContenidoMl.ToString() },
                new() { Key = "precio", Label = "Precio ($)", Kind = FieldKind.Decimal, Getter = x => ((LubricanteMultiproposito)x).Precio.ToString("0.00", CultureInfo.InvariantCulture) },
                new() { Key = "stock", Label = "Stock (Existencias)", Kind = FieldKind.Integer, DefaultValue = "1", Getter = x => ((LubricanteMultiproposito)x).Stock.ToString() },
                new() { Key = "imagen", Label = "Imagen (Opcional)", Kind = FieldKind.Image, Required = false, Getter = x => ((LubricanteMultiproposito)x).Imagen }
            },
            LoadItems = () => InventarioRepository.GetLubricantesMultiproposito().Cast<object>().ToList(),
            SaveItem = (existing, values) =>
            {
                int contenidoMl = int.Parse(values["contenido"]);
                decimal precio = decimal.Parse(values["precio"], CultureInfo.InvariantCulture);
                int stock = int.Parse(values["stock"]);
                if (existing is LubricanteMultiproposito item)
                {
                    item.Codigo = values["codigo"];
                    item.Nombre = values["nombre"];
                    item.ContenidoMl = contenidoMl;
                    item.Precio = precio;
                    item.Stock = stock;
                    item.Imagen = ImageStorageService.CommitImage(item.Imagen, values["imagen"]);
                    InventarioRepository.UpdateLubricanteMultiproposito(item);
                }
                else
                {
                    InventarioRepository.AddLubricanteMultiproposito(new LubricanteMultiproposito
                    {
                        Codigo = values["codigo"],
                        Nombre = values["nombre"],
                        ContenidoMl = contenidoMl,
                        Precio = precio,
                        Stock = stock,
                        Imagen = ImageStorageService.CommitImage(null, values["imagen"])
                    });
                }
            },
            DeleteItem = x => InventarioRepository.DeleteLubricanteMultiproposito((LubricanteMultiproposito)x),
            DescribeItem = x => $"el lubricante {((LubricanteMultiproposito)x).Nombre} ({((LubricanteMultiproposito)x).ContenidoMl} ml)",
            RequireAdminPasswordOnEdit = true,
            CanAdd = UserSession.IsAdmin,
            CanEdit = UserSession.IsAdmin,
            CanDelete = UserSession.IsAdmin,
            ReadOnlyNotice = UserSession.IsAdmin ? null : "Modo solo lectura (Vendedor): puedes consultar el inventario y vender, pero solo los administradores pueden agregar, editar o eliminar productos.",
            SkuSelector = x => ((LubricanteMultiproposito)x).Codigo,
            StockSelector = x => ((LubricanteMultiproposito)x).Stock,
            AddStockToExisting = (existing, addedStock) =>
            {
                var item = (LubricanteMultiproposito)existing;
                item.Stock += addedStock;
                InventarioRepository.UpdateLubricanteMultiproposito(item);
            },
            ToCatalogItem = VentasRepository.ToCatalogoItem
        });
    }
}
