using System.Collections.Generic;
using System.Linq;
using Avalonia.Controls;
using PuntoVenta.Models;
using PuntoVenta.Services;
using PuntoVenta.Views.Components;

namespace PuntoVenta.Views.Modulos;

public partial class UsuariosView : UserControl
{
    public UsuariosView()
    {
        InitializeComponent();

        CrudView.Configure(new CrudConfig
        {
            Title = "Módulo: Gestión de Usuarios",
            Subtitle = "Tabla: Usuarios (nombre_usuario, contraseña, rol: Admin / Vendedor)",
            AddButtonText = "+ Agregar Usuario",
            IconData = "M16 11c1.66 0 2.99-1.34 2.99-3S17.66 5 16 5c-1.66 0-3 1.34-3 3s1.34 3 3 3zm-8 0c1.66 0 2.99-1.34 2.99-3S9.66 5 8 5C6.34 5 5 6.34 5 8s1.34 3 3 3zm0 2c-2.33 0-7 1.17-7 3.5V19h14v-2.5c0-2.33-4.67-3.5-7-3.5zm8 0c-.29 0-.62.02-.97.05 1.16.84 1.97 1.97 1.97 3.45V19h6v-2.5c0-2.33-4.67-3.5-7-3.5z",
            IconColor = "#60A5FA",
            IconBadgeBackground = "#162338",
            Columns = new List<CrudColumn>
            {
                new() { Header = "ID", FixedWidth = 60, ValueSelector = x => ((Usuario)x).Id.ToString() },
                new() { Header = "Usuario", WidthStar = 1.2, ValueSelector = x => ((Usuario)x).NombreUsuario },
                new() { Header = "Contraseña", WidthStar = 1.0, ValueSelector = x => ((Usuario)x).Contrasena },
                new() { Header = "Rol", FixedWidth = 110, ValueSelector = x => ((Usuario)x).Rol }
            },
            Fields = new List<CrudField>
            {
                new() { Key = "nombre", Label = "Nombre de Usuario", EnableSuggestions = false, Getter = x => ((Usuario)x).NombreUsuario },
                new() { Key = "contrasena", Label = "Contraseña", EnableSuggestions = false, Getter = x => ((Usuario)x).Contrasena },
                new()
                {
                    Key = "rol",
                    Label = "Rol",
                    Kind = FieldKind.Choice,
                    Choices = new[] { "Admin", "Vendedor" },
                    Getter = x => ((Usuario)x).Rol
                }
            },
            LoadItems = () => InventarioRepository.GetUsuarios().Cast<object>().ToList(),
            SaveItem = (existing, values) =>
            {
                if (existing is Usuario item)
                {
                    item.NombreUsuario = values["nombre"];
                    item.Contrasena = values["contrasena"];
                    item.Rol = values["rol"];
                    InventarioRepository.UpdateUsuario(item);
                }
                else
                {
                    InventarioRepository.AddUsuario(new Usuario
                    {
                        NombreUsuario = values["nombre"],
                        Contrasena = values["contrasena"],
                        Rol = values["rol"]
                    });
                }
            },
            DeleteItem = x => InventarioRepository.DeleteUsuario((Usuario)x),
            DescribeItem = x => $"al usuario {((Usuario)x).NombreUsuario}",
            CanAdd = UserSession.IsAdmin,
            CanEdit = UserSession.IsAdmin,
            CanDelete = UserSession.IsAdmin,
            ReadOnlyNotice = UserSession.IsAdmin ? null : "Modo solo lectura (Vendedor): no tienes permisos para agregar, editar o eliminar usuarios."
        });
    }
}
