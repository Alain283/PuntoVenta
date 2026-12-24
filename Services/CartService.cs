using System;
using System.Collections.Generic;
using System.Linq;
using PuntoVenta.Models;

namespace PuntoVenta.Services;

public static class CartService
{
    private static readonly List<CarritoItem> _items = new();

    public static event Action? CartChanged;

    public static IReadOnlyList<CarritoItem> Items => _items;

    public static int TotalQuantity => _items.Sum(i => i.Cantidad);

    public static int GetQuantity(ProductoCatalogoItem producto)
    {
        var existing = FindItem(producto.TablaOrigen, producto.RegistroId);
        return existing?.Cantidad ?? 0;
    }

    public static bool TryAdd(ProductoCatalogoItem producto, out string errorMessage)
    {
        errorMessage = string.Empty;

        if (producto.Precio <= 0)
        {
            errorMessage = $"'{producto.Descripcion}' no tiene un precio válido para vender.";
            return false;
        }

        if (producto.Stock <= 0)
        {
            errorMessage = $"'{producto.Descripcion}' no tiene stock disponible.";
            return false;
        }

        var existing = FindItem(producto.TablaOrigen, producto.RegistroId);
        if (existing != null)
        {
            existing.Producto = producto;
            if (existing.Cantidad >= producto.Stock)
            {
                errorMessage = $"Stock máximo alcanzado para {producto.Descripcion} ({producto.Stock} disponibles).";
                return false;
            }
            existing.Cantidad++;
        }
        else
        {
            _items.Add(new CarritoItem
            {
                Producto = producto,
                Cantidad = 1
            });
        }

        CartChanged?.Invoke();
        return true;
    }

    public static bool Increment(CarritoItem item, out string errorMessage)
    {
        errorMessage = string.Empty;
        if (item.Cantidad >= item.Producto.Stock)
        {
            errorMessage = $"Stock máximo disponible: {item.Producto.Stock}";
            return false;
        }

        item.Cantidad++;
        CartChanged?.Invoke();
        return true;
    }

    public static void DecrementOrRemove(CarritoItem item)
    {
        if (item.Cantidad > 1)
            item.Cantidad--;
        else
            _items.Remove(item);

        CartChanged?.Invoke();
    }

    public static void Remove(CarritoItem item)
    {
        if (_items.Remove(item))
        {
            CartChanged?.Invoke();
        }
    }

    public static void Clear()
    {
        if (_items.Count == 0) return;
        _items.Clear();
        CartChanged?.Invoke();
    }

    public static void SyncWithCatalog(IEnumerable<ProductoCatalogoItem> catalog)
    {
        if (_items.Count == 0) return;

        var byKey = catalog.ToDictionary(p => (p.TablaOrigen, p.RegistroId));
        bool changed = false;

        for (int i = _items.Count - 1; i >= 0; i--)
        {
            var cartItem = _items[i];
            if (!byKey.TryGetValue((cartItem.Producto.TablaOrigen, cartItem.Producto.RegistroId), out var fresh) ||
                fresh.Stock <= 0 ||
                fresh.Precio <= 0)
            {
                _items.RemoveAt(i);
                changed = true;
                continue;
            }

            if (cartItem.Producto.Precio != fresh.Precio ||
                cartItem.Producto.Stock != fresh.Stock ||
                cartItem.Producto.Descripcion != fresh.Descripcion ||
                cartItem.Producto.Codigo != fresh.Codigo ||
                cartItem.Producto.Detalle != fresh.Detalle)
            {
                cartItem.Producto = fresh;
                changed = true;
            }

            if (cartItem.Cantidad > fresh.Stock)
            {
                cartItem.Cantidad = fresh.Stock;
                changed = true;
            }
        }

        if (changed)
        {
            CartChanged?.Invoke();
        }
    }

    private static CarritoItem? FindItem(string tablaOrigen, int registroId) =>
        _items.FirstOrDefault(c =>
            c.Producto.TablaOrigen == tablaOrigen &&
            c.Producto.RegistroId == registroId);
}
