using System;
using System.IO;
using Avalonia.Media.Imaging;

namespace PuntoVenta.Services;

public static class ImageStorageService
{
    public static string ImagesDirectory { get; } = Path.Combine(DataBaseConnection.DatabaseDirectory, "imagenes");

    public static string? ResolvePath(string? storedValue)
    {
        if (string.IsNullOrWhiteSpace(storedValue))
            return null;

        if (Path.IsPathRooted(storedValue))
            return storedValue;

        return Path.Combine(ImagesDirectory, storedValue);
    }

    public static bool HasImage(string? storedValue)
    {
        string? path = ResolvePath(storedValue);
        return !string.IsNullOrEmpty(path) && File.Exists(path);
    }

    public static bool IsManagedPath(string? fullPath)
    {
        if (string.IsNullOrWhiteSpace(fullPath))
            return false;

        try
        {
            string normalizedDir = Path.GetFullPath(ImagesDirectory).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
                                   + Path.DirectorySeparatorChar;
            string normalizedFile = Path.GetFullPath(fullPath);
            return normalizedFile.StartsWith(normalizedDir, StringComparison.OrdinalIgnoreCase);
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// Guarda o actualiza la imagen seleccionada en el directorio administrado de la aplicación.
    /// Si <paramref name="formValue"/> está vacío, elimina la imagen anterior administrada.
    /// Si <paramref name="formValue"/> es una ruta externa existente, la copia y retorna el nuevo nombre interno.
    /// </summary>
    public static string CommitImage(string? currentStored, string? formValue)
    {
        string trimmedNew = formValue?.Trim() ?? string.Empty;
        string trimmedCurrent = currentStored?.Trim() ?? string.Empty;

        if (string.IsNullOrEmpty(trimmedNew))
        {
            TryDeleteManagedImage(trimmedCurrent);
            return string.Empty;
        }

        if (string.Equals(trimmedNew, trimmedCurrent, StringComparison.Ordinal))
        {
            return trimmedCurrent;
        }

        // Si el valor es un archivo externo existente, se copia al almacén interno.
        if (File.Exists(trimmedNew) && !IsManagedPath(trimmedNew))
        {
            Directory.CreateDirectory(ImagesDirectory);
            string ext = Path.GetExtension(trimmedNew);
            if (string.IsNullOrWhiteSpace(ext))
                ext = ".png";

            string newFileName = $"{Guid.NewGuid():N}{ext.ToLowerInvariant()}";
            string destPath = Path.Combine(ImagesDirectory, newFileName);
            File.Copy(trimmedNew, destPath, overwrite: true);

            if (!string.IsNullOrEmpty(trimmedCurrent))
                TryDeleteManagedImage(trimmedCurrent);

            return newFileName;
        }

        return trimmedNew;
    }

    public static void TryDeleteManagedImage(string? storedValue)
    {
        if (string.IsNullOrWhiteSpace(storedValue))
            return;

        try
        {
            string? resolved = ResolvePath(storedValue);
            if (resolved != null && IsManagedPath(resolved) && File.Exists(resolved))
            {
                File.Delete(resolved);
            }
        }
        catch
        {
            // Evitar interrumpir operaciones CRUD por errores de limpieza en disco.
        }
    }

    public static Bitmap? TryLoadBitmap(string? storedValue)
    {
        string? resolved = ResolvePath(storedValue);
        if (string.IsNullOrEmpty(resolved) || !File.Exists(resolved))
            return null;

        try
        {
            using var stream = new FileStream(resolved, FileMode.Open, FileAccess.Read, FileShare.Read);
            return new Bitmap(stream);
        }
        catch
        {
            return null;
        }
    }

    public static string GetDisplayName(string? storedValue)
    {
        if (string.IsNullOrWhiteSpace(storedValue))
            return "Sin imagen";

        return Path.GetFileName(storedValue);
    }
}
