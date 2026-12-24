using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Avalonia.Controls;
using PuntoVenta.Models;
using PuntoVenta.Services;
using PuntoVenta.Views.Components;

namespace PuntoVenta.Views.Modulos;

public partial class AceitesMotoView : UserControl
{
    public AceitesMotoView()
    {
        InitializeComponent();

        CrudView.Configure(new CrudConfig
        {
            Title = "Módulo: Aceites para Moto",
            Subtitle = "Tabla: aceites_motocicleta (código, marca, contenido ml, tiempos, precio, stock, imagen)",
            AddButtonText = "+ Agregar Aceite",
            IconData = "M12 2.69l5.66 5.66a8 8 0 1 1-11.31 0z",
            IconColor = "#FBBF24",
            IconBadgeBackground = "#422E1A",
            Columns = new List<CrudColumn>
            {
                new() { Header = "ID", FixedWidth = 50, ValueSelector = x => ((AceiteMoto)x).Id.ToString() },
                new() { Header = "Código", AutoFit = true, MinWidth = 140, MaxWidth = 280, ValueSelector = x => ((AceiteMoto)x).Codigo },
                new() { Header = "Marca", WidthStar = 1.3, ValueSelector = x => ((AceiteMoto)x).Marca },
                new() { Header = "Contenido", FixedWidth = 110, ValueSelector = x => $"{((AceiteMoto)x).ContenidoMl} ml" },
                new() { Header = "Tiempos", FixedWidth = 90, ValueSelector = x => $"{((AceiteMoto)x).Tiempos}T" },
                new() { Header = "Precio", FixedWidth = 100, ValueSelector = x => $"${((AceiteMoto)x).Precio:N2}" },
                new() { Header = "Stock", FixedWidth = 70, ValueSelector = x => ((AceiteMoto)x).Stock.ToString() },
                new() { Header = "Imagen", FixedWidth = 68, IsImage = true, ValueSelector = x => ((AceiteMoto)x).Imagen },
                new() { Header = "Carrito", FixedWidth = 70, IsCart = true }
            },
            Fields = new List<CrudField>
            {
                new() { Key = "codigo", Label = "Código / SKU", Required = false, Getter = x => ((AceiteMoto)x).Codigo },
                new() { Key = "marca", Label = "Marca", Getter = x => ((AceiteMoto)x).Marca },
                new() { Key = "contenido", Label = "Contenido (ml)", Kind = FieldKind.Integer, Getter = x => ((AceiteMoto)x).ContenidoMl.ToString() },
                new() { Key = "tiempos", Label = "Tiempos", Kind = FieldKind.Byte, Getter = x => ((AceiteMoto)x).Tiempos.ToString() },
                new() { Key = "precio", Label = "Precio ($)", Kind = FieldKind.Decimal, Getter = x => ((AceiteMoto)x).Precio.ToString("0.00", CultureInfo.InvariantCulture) },
                new() { Key = "stock", Label = "Stock (Existencias)", Kind = FieldKind.Integer, DefaultValue = "1", Getter = x => ((AceiteMoto)x).Stock.ToString() },
                new() { Key = "imagen", Label = "Imagen (Opcional)", Kind = FieldKind.Image, Required = false, Getter = x => ((AceiteMoto)x).Imagen }
            },
            LoadItems = () => InventarioRepository.GetAceitesMoto().Cast<object>().ToList(),
            SaveItem = (existing, values) =>
            {
                int contenidoMl = int.Parse(values["contenido"]);
                byte tiempos = byte.Parse(values["tiempos"]);
                decimal precio = decimal.Parse(values["precio"], CultureInfo.InvariantCulture);
                int stock = int.Parse(values["stock"]);
                if (existing is AceiteMoto item)
                {
                    item.Codigo = values["codigo"];
                    item.Marca = values["marca"];
                    item.ContenidoMl = contenidoMl;
                    item.Tiempos = tiempos;
                    item.Precio = precio;
                    item.Stock = stock;
                    item.Imagen = ImageStorageService.CommitImage(item.Imagen, values["imagen"]);
                    InventarioRepository.UpdateAceiteMoto(item);
                }
                else
                {
                    InventarioRepository.AddAceiteMoto(new AceiteMoto
                    {
                        Codigo = values["codigo"],
                        Marca = values["marca"],
                        ContenidoMl = contenidoMl,
                        Tiempos = tiempos,
                        Precio = precio,
                        Stock = stock,
                        Imagen = ImageStorageService.CommitImage(null, values["imagen"])
                    });
                }
            },
            DeleteItem = x => InventarioRepository.DeleteAceiteMoto((AceiteMoto)x),
            DescribeItem = x => $"el aceite {((AceiteMoto)x).Marca} ({((AceiteMoto)x).ContenidoMl} ml)",
            RequireAdminPasswordOnEdit = true,
            CanAdd = UserSession.IsAdmin,
            CanEdit = UserSession.IsAdmin,
            CanDelete = UserSession.IsAdmin,
            ReadOnlyNotice = UserSession.IsAdmin ? null : "Modo solo lectura (Vendedor): puedes consultar el inventario y vender, pero solo los administradores pueden agregar, editar o eliminar productos.",
            SkuSelector = x => ((AceiteMoto)x).Codigo,
            StockSelector = x => ((AceiteMoto)x).Stock,
            AddStockToExisting = (existing, addedStock) =>
            {
                var item = (AceiteMoto)existing;
                item.Stock += addedStock;
                InventarioRepository.UpdateAceiteMoto(item);
            },
            ToCatalogItem = VentasRepository.ToCatalogoItem
        });
    }
}
