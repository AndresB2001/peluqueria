using System;

namespace PeluqueriaPlus.Entities
{
    public class Usuario
    {
        public int IdUsuario { get; set; }
        public string Nombre { get; set; }
        public string Apellido { get; set; }
        public string Correo { get; set; }
        public string Telefono { get; set; }
        public string NombreUsuario { get; set; }
        public string Password { get; set; }
        public string Rol { get; set; }
        public bool Estado { get; set; } = true;
        public DateTime FechaRegistro { get; set; } = DateTime.Now;
        public DateTime? UltimoAcceso { get; set; }
        public int IntentosFallidos { get; set; } = 0;
        public bool Bloqueado { get; set; } = false;

        public string NombreCompleto => $"{Nombre} {Apellido}";

        public bool ValidarCredenciales(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                return false;
            return Password == password;
        }

        public bool Autenticarse(string nombreUsuario, string password)
        {
            if (string.IsNullOrWhiteSpace(nombreUsuario) || string.IsNullOrWhiteSpace(password))
                return false;
            if (Bloqueado || !Estado)
                return false;
            if (NombreUsuario != nombreUsuario)
                return false;
            return ValidarCredenciales(password);
        }

        public bool PuedeIniciarSesion()
        {
            return Estado && !Bloqueado;
        }

        public override string ToString()
        {
            return $"{NombreUsuario} - {NombreCompleto} ({Rol})";
        }
    }
}