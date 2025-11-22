using System;
using System.Collections.Generic;
using System.Data;
using Oracle.ManagedDataAccess.Client;
using PeluqueriaPlus.Entities;

namespace PeluqueriaPlus.DAL
{
    public class OracleUsuarioRepository : IUsuarioRepository
    {
        private readonly string connectionString;

        public OracleUsuarioRepository(string connectionString)
        {
            this.connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
        }

        public (bool exito, string mensaje, int idUsuario) RegistrarUsuario(Usuario usuario)
        {
            try
            {
                using (var conexion = new OracleConnection(connectionString))
                {
                    conexion.Open();

                    using (var comando = new OracleCommand("SP_REGISTRAR_USUARIO", conexion))
                    {
                        comando.CommandType = CommandType.StoredProcedure;

                        // Parámetros de entrada
                        comando.Parameters.Add("p_nombre", OracleDbType.Varchar2).Value = usuario.Nombre;
                        comando.Parameters.Add("p_apellido", OracleDbType.Varchar2).Value = usuario.Apellido;
                        comando.Parameters.Add("p_correo", OracleDbType.Varchar2).Value = usuario.Correo;
                        comando.Parameters.Add("p_telefono", OracleDbType.Varchar2).Value = usuario.Telefono ?? (object)DBNull.Value;
                        comando.Parameters.Add("p_usuario", OracleDbType.Varchar2).Value = usuario.NombreUsuario;
                        comando.Parameters.Add("p_password", OracleDbType.Varchar2).Value = usuario.Password;
                        comando.Parameters.Add("p_rol", OracleDbType.Varchar2).Value = usuario.Rol ?? "Usuario";

                        // Parámetros de salida
                        var paramResultado = comando.Parameters.Add("p_resultado", OracleDbType.Varchar2, 500);
                        paramResultado.Direction = ParameterDirection.Output;

                        var paramIdUsuario = comando.Parameters.Add("p_id_usuario", OracleDbType.Int32);
                        paramIdUsuario.Direction = ParameterDirection.Output;

                        comando.ExecuteNonQuery();

                        string resultado = paramResultado.Value.ToString();
                        int idUsuario = Convert.ToInt32(paramIdUsuario.Value.ToString());

                        if (resultado.StartsWith("OK"))
                        {
                            return (true, resultado.Replace("OK:", ""), idUsuario);
                        }
                        else
                        {
                            return (false, resultado.Replace("ERROR:", ""), -1);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return (false, $"Error al registrar usuario: {ex.Message}", -1);
            }
        }

        public (bool exito, string mensaje, Usuario usuario) ValidarLogin(string nombreUsuario, string password)
        {
            try
            {
                using (var conexion = new OracleConnection(connectionString))
                {
                    conexion.Open();

                    using (var comando = new OracleCommand("SP_VALIDAR_LOGIN", conexion))
                    {
                        comando.CommandType = CommandType.StoredProcedure;

                        // Parámetros de entrada
                        comando.Parameters.Add("p_usuario", OracleDbType.Varchar2).Value = nombreUsuario;
                        comando.Parameters.Add("p_password", OracleDbType.Varchar2).Value = password;

                        // Parámetros de salida
                        var paramResultado = comando.Parameters.Add("p_resultado", OracleDbType.Varchar2, 500);
                        paramResultado.Direction = ParameterDirection.Output;

                        var paramIdUsuario = comando.Parameters.Add("p_id_usuario", OracleDbType.Int32);
                        paramIdUsuario.Direction = ParameterDirection.Output;

                        var paramNombre = comando.Parameters.Add("p_nombre", OracleDbType.Varchar2, 200);
                        paramNombre.Direction = ParameterDirection.Output;

                        var paramRol = comando.Parameters.Add("p_rol", OracleDbType.Varchar2, 50);
                        paramRol.Direction = ParameterDirection.Output;

                        comando.ExecuteNonQuery();

                        string resultado = paramResultado.Value.ToString();

                        if (resultado.StartsWith("OK"))
                        {
                            int idUsuario = Convert.ToInt32(paramIdUsuario.Value.ToString());
                            string nombreCompleto = paramNombre.Value.ToString();
                            string rol = paramRol.Value.ToString();

                            // Obtener el usuario completo
                            var usuario = ObtenerPorId(idUsuario);

                            return (true, resultado.Replace("OK:", ""), usuario);
                        }
                        else
                        {
                            return (false, resultado.Replace("ERROR:", ""), null);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return (false, $"Error al validar login: {ex.Message}", null);
            }
        }

        public Usuario ObtenerPorId(int idUsuario)
        {
            try
            {
                using (var conexion = new OracleConnection(connectionString))
                {
                    conexion.Open();

                    string query = @"SELECT ID_USUARIO, NOMBRE, APELLIDO, CORREO, TELEFONO, 
                                   USUARIO, PASSWORD, ROL, ESTADO, FECHA_REGISTRO, 
                                   ULTIMO_ACCESO, INTENTOS_FALLIDOS, BLOQUEADO
                                   FROM USUARIOS 
                                   WHERE ID_USUARIO = :idUsuario";

                    using (var comando = new OracleCommand(query, conexion))
                    {
                        comando.Parameters.Add(":idUsuario", OracleDbType.Int32).Value = idUsuario;

                        using (var reader = comando.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return MapearUsuario(reader);
                            }
                        }
                    }
                }

                return null;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener usuario por ID: {ex.Message}", ex);
            }
        }

        public Usuario ObtenerPorNombreUsuario(string nombreUsuario)
        {
            try
            {
                using (var conexion = new OracleConnection(connectionString))
                {
                    conexion.Open();

                    string query = @"SELECT ID_USUARIO, NOMBRE, APELLIDO, CORREO, TELEFONO, 
                                   USUARIO, PASSWORD, ROL, ESTADO, FECHA_REGISTRO, 
                                   ULTIMO_ACCESO, INTENTOS_FALLIDOS, BLOQUEADO
                                   FROM USUARIOS 
                                   WHERE USUARIO = :nombreUsuario";

                    using (var comando = new OracleCommand(query, conexion))
                    {
                        comando.Parameters.Add(":nombreUsuario", OracleDbType.Varchar2).Value = nombreUsuario;

                        using (var reader = comando.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return MapearUsuario(reader);
                            }
                        }
                    }
                }

                return null;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener usuario por nombre: {ex.Message}", ex);
            }
        }

        public Usuario ObtenerPorCorreo(string correo)
        {
            try
            {
                using (var conexion = new OracleConnection(connectionString))
                {
                    conexion.Open();

                    string query = @"SELECT ID_USUARIO, NOMBRE, APELLIDO, CORREO, TELEFONO, 
                                   USUARIO, PASSWORD, ROL, ESTADO, FECHA_REGISTRO, 
                                   ULTIMO_ACCESO, INTENTOS_FALLIDOS, BLOQUEADO
                                   FROM USUARIOS 
                                   WHERE CORREO = :correo";

                    using (var comando = new OracleCommand(query, conexion))
                    {
                        comando.Parameters.Add(":correo", OracleDbType.Varchar2).Value = correo;

                        using (var reader = comando.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return MapearUsuario(reader);
                            }
                        }
                    }
                }

                return null;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener usuario por correo: {ex.Message}", ex);
            }
        }

        public List<Usuario> ObtenerTodos()
        {
            var usuarios = new List<Usuario>();

            try
            {
                using (var conexion = new OracleConnection(connectionString))
                {
                    conexion.Open();

                    string query = @"SELECT ID_USUARIO, NOMBRE, APELLIDO, CORREO, TELEFONO, 
                                   USUARIO, PASSWORD, ROL, ESTADO, FECHA_REGISTRO, 
                                   ULTIMO_ACCESO, INTENTOS_FALLIDOS, BLOQUEADO
                                   FROM USUARIOS 
                                   ORDER BY NOMBRE, APELLIDO";

                    using (var comando = new OracleCommand(query, conexion))
                    {
                        using (var reader = comando.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                usuarios.Add(MapearUsuario(reader));
                            }
                        }
                    }
                }

                return usuarios;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error al obtener usuarios: {ex.Message}", ex);
            }
        }

        public (bool exito, string mensaje) Actualizar(Usuario usuario)
        {
            try
            {
                using (var conexion = new OracleConnection(connectionString))
                {
                    conexion.Open();

                    string query = @"UPDATE USUARIOS SET 
                                   NOMBRE = :nombre,
                                   APELLIDO = :apellido,
                                   CORREO = :correo,
                                   TELEFONO = :telefono,
                                   ROL = :rol,
                                   ESTADO = :estado
                                   WHERE ID_USUARIO = :idUsuario";

                    using (var comando = new OracleCommand(query, conexion))
                    {
                        comando.Parameters.Add(":nombre", OracleDbType.Varchar2).Value = usuario.Nombre;
                        comando.Parameters.Add(":apellido", OracleDbType.Varchar2).Value = usuario.Apellido;
                        comando.Parameters.Add(":correo", OracleDbType.Varchar2).Value = usuario.Correo;
                        comando.Parameters.Add(":telefono", OracleDbType.Varchar2).Value = usuario.Telefono ?? (object)DBNull.Value;
                        comando.Parameters.Add(":rol", OracleDbType.Varchar2).Value = usuario.Rol;
                        comando.Parameters.Add(":estado", OracleDbType.Char).Value = usuario.Estado ? "1" : "0";
                        comando.Parameters.Add(":idUsuario", OracleDbType.Int32).Value = usuario.IdUsuario;

                        int filasAfectadas = comando.ExecuteNonQuery();

                        if (filasAfectadas > 0)
                        {
                            return (true, "Usuario actualizado exitosamente");
                        }
                        else
                        {
                            return (false, "No se encontró el usuario");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return (false, $"Error al actualizar usuario: {ex.Message}");
            }
        }

        public (bool exito, string mensaje) CambiarPassword(int idUsuario, string passwordActual, string passwordNueva)
        {
            try
            {
                using (var conexion = new OracleConnection(connectionString))
                {
                    conexion.Open();

                    using (var comando = new OracleCommand("SP_CAMBIAR_PASSWORD", conexion))
                    {
                        comando.CommandType = CommandType.StoredProcedure;

                        comando.Parameters.Add("p_id_usuario", OracleDbType.Int32).Value = idUsuario;
                        comando.Parameters.Add("p_password_actual", OracleDbType.Varchar2).Value = passwordActual;
                        comando.Parameters.Add("p_password_nueva", OracleDbType.Varchar2).Value = passwordNueva;

                        var paramResultado = comando.Parameters.Add("p_resultado", OracleDbType.Varchar2, 500);
                        paramResultado.Direction = ParameterDirection.Output;

                        comando.ExecuteNonQuery();

                        string resultado = paramResultado.Value.ToString();

                        if (resultado.StartsWith("OK"))
                        {
                            return (true, resultado.Replace("OK:", ""));
                        }
                        else
                        {
                            return (false, resultado.Replace("ERROR:", ""));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return (false, $"Error al cambiar contraseña: {ex.Message}");
            }
        }

        public (bool exito, string mensaje) DesbloquearUsuario(int idUsuario)
        {
            try
            {
                using (var conexion = new OracleConnection(connectionString))
                {
                    conexion.Open();

                    using (var comando = new OracleCommand("SP_DESBLOQUEAR_USUARIO", conexion))
                    {
                        comando.CommandType = CommandType.StoredProcedure;

                        comando.Parameters.Add("p_id_usuario", OracleDbType.Int32).Value = idUsuario;

                        var paramResultado = comando.Parameters.Add("p_resultado", OracleDbType.Varchar2, 500);
                        paramResultado.Direction = ParameterDirection.Output;

                        comando.ExecuteNonQuery();

                        string resultado = paramResultado.Value.ToString();

                        if (resultado.StartsWith("OK"))
                        {
                            return (true, resultado.Replace("OK:", ""));
                        }
                        else
                        {
                            return (false, resultado.Replace("ERROR:", ""));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return (false, $"Error al desbloquear usuario: {ex.Message}");
            }
        }

        public (bool exito, string mensaje) CambiarEstado(int idUsuario, bool nuevoEstado)
        {
            try
            {
                using (var conexion = new OracleConnection(connectionString))
                {
                    conexion.Open();

                    string query = "UPDATE USUARIOS SET ESTADO = :estado WHERE ID_USUARIO = :idUsuario";

                    using (var comando = new OracleCommand(query, conexion))
                    {
                        comando.Parameters.Add(":estado", OracleDbType.Char).Value = nuevoEstado ? "1" : "0";
                        comando.Parameters.Add(":idUsuario", OracleDbType.Int32).Value = idUsuario;

                        int filasAfectadas = comando.ExecuteNonQuery();

                        if (filasAfectadas > 0)
                        {
                            return (true, "Estado actualizado exitosamente");
                        }
                        else
                        {
                            return (false, "No se encontró el usuario");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return (false, $"Error al cambiar estado: {ex.Message}");
            }
        }

        public (bool exito, string mensaje) Eliminar(int idUsuario)
        {
            return CambiarEstado(idUsuario, false);
        }

        public bool ExisteCorreo(string correo)
        {
            try
            {
                using (var conexion = new OracleConnection(connectionString))
                {
                    conexion.Open();

                    string query = "SELECT COUNT(*) FROM USUARIOS WHERE CORREO = :correo";

                    using (var comando = new OracleCommand(query, conexion))
                    {
                        comando.Parameters.Add(":correo", OracleDbType.Varchar2).Value = correo;
                        int count = Convert.ToInt32(comando.ExecuteScalar());
                        return count > 0;
                    }
                }
            }
            catch
            {
                return false;
            }
        }

        public bool ExisteNombreUsuario(string nombreUsuario)
        {
            try
            {
                using (var conexion = new OracleConnection(connectionString))
                {
                    conexion.Open();

                    string query = "SELECT COUNT(*) FROM USUARIOS WHERE USUARIO = :usuario";

                    using (var comando = new OracleCommand(query, conexion))
                    {
                        comando.Parameters.Add(":usuario", OracleDbType.Varchar2).Value = nombreUsuario;
                        int count = Convert.ToInt32(comando.ExecuteScalar());
                        return count > 0;
                    }
                }
            }
            catch
            {
                return false;
            }
        }

        private Usuario MapearUsuario(IDataReader reader)
        {
            return new Usuario
            {
                IdUsuario = Convert.ToInt32(reader["ID_USUARIO"]),
                Nombre = reader["NOMBRE"].ToString(),
                Apellido = reader["APELLIDO"].ToString(),
                Correo = reader["CORREO"].ToString(),
                Telefono = reader["TELEFONO"] != DBNull.Value ? reader["TELEFONO"].ToString() : null,
                NombreUsuario = reader["USUARIO"].ToString(),
                Password = reader["PASSWORD"].ToString(),
                Rol = reader["ROL"].ToString(),
                Estado = reader["ESTADO"].ToString() == "1",
                FechaRegistro = Convert.ToDateTime(reader["FECHA_REGISTRO"]),
                UltimoAcceso = reader["ULTIMO_ACCESO"] != DBNull.Value ? Convert.ToDateTime(reader["ULTIMO_ACCESO"]) : (DateTime?)null,
                IntentosFallidos = Convert.ToInt32(reader["INTENTOS_FALLIDOS"]),
                Bloqueado = reader["BLOQUEADO"].ToString() == "1"
            };
        }
    }
}