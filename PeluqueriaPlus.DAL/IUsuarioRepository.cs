using System.Collections.Generic;
using PeluqueriaPlus.Entities;

namespace PeluqueriaPlus.DAL
{
    public interface IUsuarioRepository
    {
        /// <summary>
        /// Registra un nuevo usuario en el sistema
        /// </summary>
        (bool exito, string mensaje, int idUsuario) RegistrarUsuario(Usuario usuario);

        /// <summary>
        /// Valida las credenciales de un usuario
        /// </summary>
        (bool exito, string mensaje, Usuario usuario) ValidarLogin(string nombreUsuario, string password);

        /// <summary>
        /// Obtiene un usuario por su ID
        /// </summary>
        Usuario ObtenerPorId(int idUsuario);

        /// <summary>
        /// Obtiene un usuario por su nombre de usuario
        /// </summary>
        Usuario ObtenerPorNombreUsuario(string nombreUsuario);

        /// <summary>
        /// Obtiene un usuario por su correo electrónico
        /// </summary>
        Usuario ObtenerPorCorreo(string correo);

        /// <summary>
        /// Obtiene todos los usuarios del sistema
        /// </summary>
        List<Usuario> ObtenerTodos();

        /// <summary>
        /// Actualiza la información de un usuario
        /// </summary>
        (bool exito, string mensaje) Actualizar(Usuario usuario);

        /// <summary>
        /// Cambia la contraseña de un usuario
        /// </summary>
        (bool exito, string mensaje) CambiarPassword(int idUsuario, string passwordActual, string passwordNueva);

        /// <summary>
        /// Desbloquea un usuario bloqueado
        /// </summary>
        (bool exito, string mensaje) DesbloquearUsuario(int idUsuario);

        /// <summary>
        /// Activa o desactiva un usuario
        /// </summary>
        (bool exito, string mensaje) CambiarEstado(int idUsuario, bool nuevoEstado);

        /// <summary>
        /// Elimina un usuario (soft delete)
        /// </summary>
        (bool exito, string mensaje) Eliminar(int idUsuario);

        /// <summary>
        /// Verifica si existe un correo en la base de datos
        /// </summary>
        bool ExisteCorreo(string correo);

        /// <summary>
        /// Verifica si existe un nombre de usuario en la base de datos
        /// </summary>
        bool ExisteNombreUsuario(string nombreUsuario);
    }
}