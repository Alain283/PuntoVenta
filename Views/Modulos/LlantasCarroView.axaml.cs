using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Avalonia.Controls;
using PuntoVenta.Models;
using PuntoVenta.Services;
using PuntoVenta.Views.Components;

namespace PuntoVenta.Views.Modulos;

public partial class LlantasCarroView : UserControl
{
    public LlantasCarroView()
    {
        InitializeComponent();

        CrudView.Configure(new CrudConfig
        {
            Title = "Módulo: Llantas de Carro",
            Subtitle = "Tabla: llantas_carro (código, marca, tamaño, capacidad máxima, psi, precio, stock, imagen)",
            AddButtonText = "+ Agregar Llanta",
            IconData = "M18.92 6.01C18.72 5.42 18.16 5 17.5 5h-11c-.66 0-1.21.42-1.42 1.01L3 12v8c0 .55.45 1 1 1h1c.55 0 1-.45 1-1v-1h12v1c0 .55.45 1 1 1h1c.55 0 1-.45 1-1v-8l-2.08-5.99zM6.85 7h10.29l1.04 3H5.81l1.04-3zM19 17H5v-4.66l.12-.34h13.77l.11.34V17z",
            IconColor = "#60A5FA",
            IconBadgeBackground = "#1E2A44",
            Columns = new List<CrudColumn>
            {
                new() { Header = "ID", FixedWidth = 50, ValueSelector = x => ((LlantaCarro)x).Id.ToString() },
                new() { Header = "Código", AutoFit = true, MinWidth = 140, MaxWidth = 280, ValueSelector = x => ((LlantaCarro)x).Codigo },
                new() { Header = "Marca", WidthStar = 1.1, ValueSelector = x => ((LlantaCarro)x).Marca },
                new() { Header = "Tamaño", WidthStar = 1.1, ValueSelector = x => ((LlantaCarro)x).Tamano },
                new() { Header = "Capacidad Máx.", WidthStar = 1.0, ValueSelector = x => ((LlantaCarro)x).CapacidadMaxima },
                new() { Header = "PSI", FixedWidth = 60, ValueSelector = x => ((LlantaCarro)x).Psi.ToString() },
                new() { Header = "Precio", FixedWidth = 100, ValueSelector = x => $"${((LlantaCarro)x).Precio:N2}" },
                new() { Header = "Stock", FixedWidth = 70, ValueSelector = x => ((LlantaCarro)x).Stock.ToString() },
                new() { Header = "Imagen", FixedWidth = 68, IsImage = true, ValueSelector = x => ((LlantaCarro)x).Imagen },
                new() { Header = "Carrito", FixedWidth = 70, IsCart = true }
            },
            Fields = new List<CrudField>
            {
                new() { Key = "codigo", Label = "Código / SKU", Required = false, Getter = x => ((LlantaCarro)x).Codigo },
                new() { Key = "marca", Label = "Marca", Getter = x => ((LlantaCarro)x).Marca },
                new() { Key = "tamano", Label = "Tamaño", Getter = x => ((LlantaCarro)x).Tamano },
                new() { Key = "capacidad", Label = "Capacidad Máxima", Getter = x => ((LlantaCarro)x).CapacidadMaxima },
                new() { Key = "psi", Label = "PSI", Kind = FieldKind.Integer, Getter = x => ((LlantaCarro)x).Psi.ToString() },
                new() { Key = "precio", Label = "Precio ($)", Kind = FieldKind.Decimal, Getter = x => ((LlantaCarro)x).Precio.ToString("0.00", CultureInfo.InvariantCulture) },
                new() { Key = "stock", Label = "Stock (Existencias)", Kind = FieldKind.Integer, DefaultValue = "1", Getter = x => ((LlantaCarro)x).Stock.ToString() },
                new() { Key = "imagen", Label = "Imagen (Opcional)", Kind = FieldKind.Image, Required = false, Getter = x => ((LlantaCarro)x).Imagen }
            },
            LoadItems = () => InventarioRepository.GetLlantasCarro().Cast<object>().ToList(),
            SaveItem = (existing, values) =>
            {
                decimal precio = decimal.Parse(values["precio"], CultureInfo.InvariantCulture);
                int stock = int.Parse(values["stock"]);
                if (existing is LlantaCarro item)
                {
                    item.Codigo = values["codigo"];
                    item.Marca = values["marca"];
                    item.Tamano = values["tamano"];
                    item.CapacidadMaxima = values["capacidad"];
                    item.Psi = int.Parse(values["psi"]);
                    item.Precio = precio;
                    item.Stock = stock;
                    item.Imagen = ImageStorageService.CommitImage(item.Imagen, values["imagen"]);
                    InventarioRepository.UpdateLlantaCarro(item);
                }
                else
                {
                    InventarioRepository.AddLlantaCarro(new LlantaCarro
                    {
                        Codigo = values["codigo"],
                        Marca = values["marca"],
                        Tamano = values["tamano"],
                        CapacidadMaxima = values["capacidad"],
                        Psi = int.Parse(values["psi"]),
                        Precio = precio,
                        Stock = stock,
                        Imagen = ImageStorageService.CommitImage(null, values["imagen"])
                    });
                }
            },
            DeleteItem = x => InventarioRepository.DeleteLlantaCarro((LlantaCarro)x),
            DescribeItem = x => $"la llanta {((LlantaCarro)x).Marca} ({((LlantaCarro)x).Tamano})",
            RequireAdminPasswordOnEdit = true,
            CanAdd = UserSession.IsAdmin,
            CanEdit = UserSession.IsAdmin,
            CanDelete = UserSession.IsAdmin,
            ReadOnlyNotice = UserSession.IsAdmin ? null : "Modo solo lectura (Vendedor): puedes consultar el inventario y vender, pero solo los administradores pueden agregar, editar o eliminar productos.",
            SkuSelector = x => ((LlantaCarro)x).Codigo,
            StockSelector = x => ((LlantaCarro)x).Stock,
            AddStockToExisting = (existing, addedStock) =>
            {
                var item = (LlantaCarro)existing;
                item.Stock += addedStock;
                InventarioRepository.UpdateLlantaCarro(item);
            },
            ToCatalogItem = VentasRepository.ToCatalogoItem
        });
    }
}
