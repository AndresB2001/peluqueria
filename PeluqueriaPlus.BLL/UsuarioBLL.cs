using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using PeluqueriaPlus.DAL;
using PeluqueriaPlus.Entities;  // ✅ IMPORTANTE: Usar solo Entities.Usuario

namespace PeluqueriaPlus.BLL
{
    // ⚠️ IMPORTANTE: Esta clase NO debe llamarse Usuario
    // Solo debe usar la clase Usuario de Entities
    public class UsuarioBLL
    {
        private readonly IUsuarioRepository _repositorio;

        public UsuarioBLL(IUsuarioRepository repositorio)
        {
            _repositorio = repositorio ?? throw new ArgumentNullException(nameof(repositorio));
        }

        /// <summary>
        /// Registra un nuevo usuario con validaciones de negocio
        /// </summary>
        public (bool exito, string mensaje, int idUsuario) RegistrarUsuario(Usuario usuario)
        {
            // Validaciones de negocio
            var validacion = ValidarDatosUsuario(usuario);
            if (!validacion.esValido)
            {
                return (false, validacion.mensaje, -1);
            }

            // Validar que el correo no exista
            if (_repositorio.ExisteCorreo(usuario.Correo))
            {
                return (false, "El correo electrónico ya está registrado", -1);
            }

            // Validar que el nombre de usuario no exista
            if (_repositorio.ExisteNombreUsuario(usuario.NombreUsuario))
            {
                return (false, "El nombre de usuario ya está en uso", -1);
            }

            // Validar fortaleza de contraseña
            var validacionPassword = ValidarFortalezaPassword(usuario.Password);
            if (!validacionPassword.esValido)
            {
                return (false, validacionPassword.mensaje, -1);
            }

            // Registrar usuario
            return _repositorio.RegistrarUsuario(usuario);
        }

        /// <summary>
        /// Valida las credenciales de login
        /// </summary>
        public (bool exito, string mensaje, Usuario usuario) ValidarLogin(string nombreUsuario, string password)
        {
            // Validaciones básicas
            if (string.IsNullOrWhiteSpace(nombreUsuario))
            {
                return (false, "Debe ingresar un nombre de usuario", null);
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                return (false, "Debe ingresar una contraseña", null);
            }

            // Validar credenciales en la base de datos
            return _repositorio.ValidarLogin(nombreUsuario, password);
        }

        /// <summary>
        /// Obtiene un usuario por su ID
        /// </summary>
        public Usuario ObtenerUsuarioPorId(int idUsuario)
        {
            if (idUsuario <= 0)
                return null;

            return _repositorio.ObtenerPorId(idUsuario);
        }

        /// <summary>
        /// Obtiene todos los usuarios
        /// </summary>
        public List<Usuario> ObtenerTodosLosUsuarios()
        {
            return _repositorio.ObtenerTodos();
        }

        /// <summary>
        /// Actualiza la información de un usuario
        /// </summary>
        public (bool exito, string mensaje) ActualizarUsuario(Usuario usuario)
        {
            // Validar datos
            var validacion = ValidarDatosUsuario(usuario, esActualizacion: true);
            if (!validacion.esValido)
            {
                return (false, validacion.mensaje);
            }

            return _repositorio.Actualizar(usuario);
        }

        /// <summary>
        /// Cambia la contraseña de un usuario
        /// </summary>
        public (bool exito, string mensaje) CambiarPassword(int idUsuario, string passwordActual, string passwordNueva, string confirmacionPassword)
        {
            // Validar que las contraseñas no estén vacías
            if (string.IsNullOrWhiteSpace(passwordActual))
            {
                return (false, "Debe ingresar la contraseña actual");
            }

            if (string.IsNullOrWhiteSpace(passwordNueva))
            {
                return (false, "Debe ingresar la nueva contraseña");
            }

            // Validar que las contraseñas coincidan
            if (passwordNueva != confirmacionPassword)
            {
                return (false, "Las contraseñas no coinciden");
            }

            // Validar fortaleza de la nueva contraseña
            var validacion = ValidarFortalezaPassword(passwordNueva);
            if (!validacion.esValido)
            {
                return (false, validacion.mensaje);
            }

            return _repositorio.CambiarPassword(idUsuario, passwordActual, passwordNueva);
        }

        /// <summary>
        /// Desbloquea un usuario
        /// </summary>
        public (bool exito, string mensaje) DesbloquearUsuario(int idUsuario)
        {
            return _repositorio.DesbloquearUsuario(idUsuario);
        }

        /// <summary>
        /// Activa o desactiva un usuario
        /// </summary>
        public (bool exito, string mensaje) CambiarEstadoUsuario(int idUsuario, bool nuevoEstado)
        {
            return _repositorio.CambiarEstado(idUsuario, nuevoEstado);
        }

        /// <summary>
        /// Elimina (desactiva) un usuario
        /// </summary>
        public (bool exito, string mensaje) EliminarUsuario(int idUsuario)
        {
            return _repositorio.Eliminar(idUsuario);
        }

        #region Validaciones Privadas

        private (bool esValido, string mensaje) ValidarDatosUsuario(Usuario usuario, bool esActualizacion = false)
        {
            if (usuario == null)
            {
                return (false, "Los datos del usuario son requeridos");
            }

            if (string.IsNullOrWhiteSpace(usuario.Nombre))
            {
                return (false, "El nombre es requerido");
            }

            if (usuario.Nombre.Length < 2 || usuario.Nombre.Length > 100)
            {
                return (false, "El nombre debe tener entre 2 y 100 caracteres");
            }

            if (string.IsNullOrWhiteSpace(usuario.Apellido))
            {
                return (false, "El apellido es requerido");
            }

            if (usuario.Apellido.Length < 2 || usuario.Apellido.Length > 100)
            {
                return (false, "El apellido debe tener entre 2 y 100 caracteres");
            }

            if (string.IsNullOrWhiteSpace(usuario.Correo))
            {
                return (false, "El correo electrónico es requerido");
            }

            if (!ValidarFormatoCorreo(usuario.Correo))
            {
                return (false, "El formato del correo electrónico no es válido");
            }

            if (!esActualizacion)
            {
                if (string.IsNullOrWhiteSpace(usuario.NombreUsuario))
                {
                    return (false, "El nombre de usuario es requerido");
                }

                if (usuario.NombreUsuario.Length < 4 || usuario.NombreUsuario.Length > 50)
                {
                    return (false, "El nombre de usuario debe tener entre 4 y 50 caracteres");
                }

                if (string.IsNullOrWhiteSpace(usuario.Password))
                {
                    return (false, "La contraseña es requerida");
                }
            }

            if (!string.IsNullOrWhiteSpace(usuario.Telefono))
            {
                if (usuario.Telefono.Length < 7 || usuario.Telefono.Length > 20)
                {
                    return (false, "El teléfono debe tener entre 7 y 20 caracteres");
                }
            }

            return (true, string.Empty);
        }

        private (bool esValido, string mensaje) ValidarFortalezaPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
            {
                return (false, "La contraseña es requerida");
            }

            if (password.Length < 6)
            {
                return (false, "La contraseña debe tener al menos 6 caracteres");
            }

            if (password.Length > 255)
            {
                return (false, "La contraseña no puede exceder 255 caracteres");
            }

            return (true, string.Empty);
        }

        private bool ValidarFormatoCorreo(string correo)
        {
            if (string.IsNullOrWhiteSpace(correo))
                return false;

            try
            {
                // Expresión regular para validar correo electrónico
                string patron = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
                return Regex.IsMatch(correo, patron, RegexOptions.IgnoreCase);
            }
            catch
            {
                return false;
            }
        }

        #endregion
    }
}
