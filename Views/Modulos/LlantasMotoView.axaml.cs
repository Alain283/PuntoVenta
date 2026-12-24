using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Avalonia.Controls;
using PuntoVenta.Models;
using PuntoVenta.Services;
using PuntoVenta.Views.Components;

namespace PuntoVenta.Views.Modulos;

public partial class LlantasMotoView : UserControl
{
    public LlantasMotoView()
    {
        InitializeComponent();

        CrudView.Configure(new CrudConfig
        {
            Title = "Módulo: Llantas de Motocicleta",
            Subtitle = "Tabla: llantas_motocicleta (código, marca, tamaño, número de capas, modelo, precio, stock, imagen)",
            AddButtonText = "+ Agregar Llanta",
            IconData = "M19.44 9.03L15.41 5H11v2h3.59l2 2H5c-2.8 0-5 2.2-5 5s2.2 5 5 5c2.46 0 4.45-1.69 4.9-4h4.2c.45 2.31 2.44 4 4.9 4 2.8 0 5-2.2 5-5 0-2.5-1.84-4.57-4.24-4.93l-.32-.04zM5 17c-1.66 0-3-1.34-3-3s1.34-3 3-3 3 1.34 3 3-1.34 3-3 3zm14 0c-1.66 0-3-1.34-3-3s1.34-3 3-3 3 1.34 3 3-1.34 3-3 3z",
            IconColor = "#C084FC",
            IconBadgeBackground = "#2D1E44",
            Columns = new List<CrudColumn>
            {
                new() { Header = "ID", FixedWidth = 50, ValueSelector = x => ((LlantaMoto)x).Id.ToString() },
                new() { Header = "Código", AutoFit = true, MinWidth = 140, MaxWidth = 280, ValueSelector = x => ((LlantaMoto)x).Codigo },
                new() { Header = "Marca", WidthStar = 1.1, ValueSelector = x => ((LlantaMoto)x).Marca },
                new() { Header = "Tamaño", WidthStar = 1.0, ValueSelector = x => ((LlantaMoto)x).Tamano },
                new() { Header = "Capas", FixedWidth = 70, ValueSelector = x => ((LlantaMoto)x).NumeroCapas },
                new() { Header = "Modelo", WidthStar = 1.2, ValueSelector = x => ((LlantaMoto)x).Modelo },
                new() { Header = "Precio", FixedWidth = 100, ValueSelector = x => $"${((LlantaMoto)x).Precio:N2}" },
                new() { Header = "Stock", FixedWidth = 70, ValueSelector = x => ((LlantaMoto)x).Stock.ToString() },
                new() { Header = "Imagen", FixedWidth = 68, IsImage = true, ValueSelector = x => ((LlantaMoto)x).Imagen },
                new() { Header = "Carrito", FixedWidth = 70, IsCart = true }
            },
            Fields = new List<CrudField>
            {
                new() { Key = "codigo", Label = "Código / SKU", Required = false, Getter = x => ((LlantaMoto)x).Codigo },
                new() { Key = "marca", Label = "Marca", Getter = x => ((LlantaMoto)x).Marca },
                new() { Key = "tamano", Label = "Tamaño", Getter = x => ((LlantaMoto)x).Tamano },
                new() { Key = "capas", Label = "Número de Capas", Getter = x => ((LlantaMoto)x).NumeroCapas },
                new() { Key = "modelo", Label = "Modelo", Getter = x => ((LlantaMoto)x).Modelo },
                new() { Key = "precio", Label = "Precio ($)", Kind = FieldKind.Decimal, Getter = x => ((LlantaMoto)x).Precio.ToString("0.00", CultureInfo.InvariantCulture) },
                new() { Key = "stock", Label = "Stock (Existencias)", Kind = FieldKind.Integer, DefaultValue = "1", Getter = x => ((LlantaMoto)x).Stock.ToString() },
                new() { Key = "imagen", Label = "Imagen (Opcional)", Kind = FieldKind.Image, Required = false, Getter = x => ((LlantaMoto)x).Imagen }
            },
            LoadItems = () => InventarioRepository.GetLlantasMoto().Cast<object>().ToList(),
            SaveItem = (existing, values) =>
            {
                decimal precio = decimal.Parse(values["precio"], CultureInfo.InvariantCulture);
                int stock = int.Parse(values["stock"]);
                if (existing is LlantaMoto item)
                {
                    item.Codigo = values["codigo"];
                    item.Marca = values["marca"];
                    item.Tamano = values["tamano"];
                    item.NumeroCapas = values["capas"];
                    item.Modelo = values["modelo"];
                    item.Precio = precio;
                    item.Stock = stock;
                    item.Imagen = ImageStorageService.CommitImage(item.Imagen, values["imagen"]);
                    InventarioRepository.UpdateLlantaMoto(item);
                }
                else
                {
                    InventarioRepository.AddLlantaMoto(new LlantaMoto
                    {
                        Codigo = values["codigo"],
                        Marca = values["marca"],
                        Tamano = values["tamano"],
                        NumeroCapas = values["capas"],
                        Modelo = values["modelo"],
                        Precio = precio,
                        Stock = stock,
                        Imagen = ImageStorageService.CommitImage(null, values["imagen"])
                    });
                }
            },
            DeleteItem = x => InventarioRepository.DeleteLlantaMoto((LlantaMoto)x),
            DescribeItem = x => $"la llanta {((LlantaMoto)x).Marca} {((LlantaMoto)x).Modelo}",
            RequireAdminPasswordOnEdit = true,
            CanAdd = UserSession.IsAdmin,
            CanEdit = UserSession.IsAdmin,
            CanDelete = UserSession.IsAdmin,
            ReadOnlyNotice = UserSession.IsAdmin ? null : "Modo solo lectura (Vendedor): puedes consultar el inventario y vender, pero solo los administradores pueden agregar, editar o eliminar productos.",
            SkuSelector = x => ((LlantaMoto)x).Codigo,
            StockSelector = x => ((LlantaMoto)x).Stock,
            AddStockToExisting = (existing, addedStock) =>
            {
                var item = (LlantaMoto)existing;
                item.Stock += addedStock;
                InventarioRepository.UpdateLlantaMoto(item);
            },
            ToCatalogItem = VentasRepository.ToCatalogoItem
        });
    }
}
