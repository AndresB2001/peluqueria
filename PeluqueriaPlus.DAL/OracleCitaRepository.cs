using Oracle.ManagedDataAccess.Client;
using PeluqueriaPlus.Entities;
using PeluqueriaPlus.Entities.PeluqueriaPlus.Entities;
using System;
using System.Collections.Generic;

namespace PeluqueriaPlus.DAL
{
    public class OracleCitaRepository : ICitaRepository
    {
        public List<Cita> GetAll()
        {
            var lista = new List<Cita>();
            try
            {
                using (var conn = ConexionOracle.Instancia.ObtenerConexion())
                using (var cmd = new OracleCommand(@"
                    SELECT c.ID_CITA, c.FECHA, c.HORA, c.OBSERVACIONES,
                           c.ID_CLIENTE, cl.NOMBRES as CLIENTE_NOMBRES, cl.APELLIDOS as CLIENTE_APELLIDOS,
                           c.ID_SERVICIO, s.NOMBRE as SERVICIO_NOMBRE
                    FROM CITAS c
                    LEFT JOIN CLIENTES cl ON c.ID_CLIENTE = cl.ID_CLIENTE
                    LEFT JOIN SERVICIOS s ON c.ID_SERVICIO = s.ID_SERVICIO
                    ORDER BY c.FECHA DESC, c.HORA DESC", conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var cita = new Cita
                        {
                            IdCita = Convert.ToInt32(reader["ID_CITA"]),
                            Fecha = Convert.ToDateTime(reader["FECHA"]),
                            Hora = TimeSpan.Parse(reader["HORA"].ToString()),
                            Observaciones = reader["OBSERVACIONES"] != DBNull.Value ? reader["OBSERVACIONES"].ToString() : string.Empty
                        };

                        // Cargar cliente
                        if (reader["ID_CLIENTE"] != DBNull.Value)
                        {
                            cita.Cliente = new Cliente
                            {
                                IdUsuario = Convert.ToInt32(reader["ID_CLIENTE"]),
                                Nombre = reader["CLIENTE_NOMBRES"] != DBNull.Value ? reader["CLIENTE_NOMBRES"].ToString() : "",
                                Apellido = reader["CLIENTE_APELLIDOS"] != DBNull.Value ? reader["CLIENTE_APELLIDOS"].ToString() : ""
                            };
                        }

                        // Cargar servicio
                        if (reader["ID_SERVICIO"] != DBNull.Value)
                        {
                            cita.Servicio = new Servicio
                            {
                                IdServicio = Convert.ToInt32(reader["ID_SERVICIO"]),
                                Nombre = reader["SERVICIO_NOMBRE"] != DBNull.Value ? reader["SERVICIO_NOMBRE"].ToString() : ""
                            };
                        }

                        lista.Add(cita);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener citas: " + ex.Message, ex);
            }
            return lista;
        }

        public Cita GetById(int id)
        {
            try
            {
                using (var conn = ConexionOracle.Instancia.ObtenerConexion())
                using (var cmd = new OracleCommand(@"
                    SELECT c.ID_CITA, c.FECHA, c.HORA, c.OBSERVACIONES,
                           c.ID_CLIENTE, cl.NOMBRES as CLIENTE_NOMBRES, cl.APELLIDOS as CLIENTE_APELLIDOS,
                           c.ID_SERVICIO, s.NOMBRE as SERVICIO_NOMBRE
                    FROM CITAS c
                    LEFT JOIN CLIENTES cl ON c.ID_CLIENTE = cl.ID_CLIENTE
                    LEFT JOIN SERVICIOS s ON c.ID_SERVICIO = s.ID_SERVICIO
                    WHERE c.ID_CITA = :id", conn))
                {
                    cmd.Parameters.Add(":id", OracleDbType.Int32).Value = id;
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            var cita = new Cita
                            {
                                IdCita = Convert.ToInt32(reader["ID_CITA"]),
                                Fecha = Convert.ToDateTime(reader["FECHA"]),
                                Hora = TimeSpan.Parse(reader["HORA"].ToString()),
                                Observaciones = reader["OBSERVACIONES"] != DBNull.Value ? reader["OBSERVACIONES"].ToString() : string.Empty
                            };

                            if (reader["ID_CLIENTE"] != DBNull.Value)
                            {
                                cita.Cliente = new Cliente
                                {
                                    IdUsuario = Convert.ToInt32(reader["ID_CLIENTE"]),
                                    Nombre = reader["CLIENTE_NOMBRES"] != DBNull.Value ? reader["CLIENTE_NOMBRES"].ToString() : "",
                                    Apellido = reader["CLIENTE_APELLIDOS"] != DBNull.Value ? reader["CLIENTE_APELLIDOS"].ToString() : ""
                                };
                            }

                            if (reader["ID_SERVICIO"] != DBNull.Value)
                            {
                                cita.Servicio = new Servicio
                                {
                                    IdServicio = Convert.ToInt32(reader["ID_SERVICIO"]),
                                    Nombre = reader["SERVICIO_NOMBRE"] != DBNull.Value ? reader["SERVICIO_NOMBRE"].ToString() : ""
                                };
                            }

                            return cita;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener cita: " + ex.Message, ex);
            }
            return null;
        }

        public void Add(Cita cita)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("=== OracleCitaRepository.Add - INICIO ===");
                System.Diagnostics.Debug.WriteLine($"Cliente ID: {cita.Cliente?.IdUsuario}");
                System.Diagnostics.Debug.WriteLine($"Servicio ID: {cita.Servicio?.IdServicio}");
                System.Diagnostics.Debug.WriteLine($"Fecha: {cita.Fecha}");
                System.Diagnostics.Debug.WriteLine($"Hora: {cita.Hora}");

                using (var conn = ConexionOracle.Instancia.ObtenerConexion())
                {
                    System.Diagnostics.Debug.WriteLine($"Conexion estado: {conn.State}");

                    using (var cmd = new OracleCommand(@"
                INSERT INTO CITAS (ID_CITA, ID_CLIENTE, ID_SERVICIO, FECHA, HORA, ESTADO, OBSERVACIONES, FECHA_CREACION)
                VALUES (SEQ_CITAS.NEXTVAL, :idCliente, :idServicio, :fecha, :hora, :estado, :observaciones, SYSDATE)
                RETURNING ID_CITA INTO :newId", conn))
                    {
                        cmd.Parameters.Add(":idCliente", OracleDbType.Int32).Value =
                            cita.Cliente?.IdUsuario ?? (object)DBNull.Value;

                        cmd.Parameters.Add(":idServicio", OracleDbType.Int32).Value =
                            cita.Servicio?.IdServicio ?? (object)DBNull.Value;

                        cmd.Parameters.Add(":fecha", OracleDbType.Date).Value = cita.Fecha;

                        string horaFormateada = cita.Hora.ToString(@"hh\:mm");
                        System.Diagnostics.Debug.WriteLine($"Hora formateada: '{horaFormateada}'");
                        cmd.Parameters.Add(":hora", OracleDbType.Varchar2).Value = horaFormateada;

                        cmd.Parameters.Add(":estado", OracleDbType.Varchar2).Value =
                            string.IsNullOrEmpty(cita.Estado) ? "Pendiente" : cita.Estado;

                        cmd.Parameters.Add(":observaciones", OracleDbType.Varchar2).Value =
                            string.IsNullOrWhiteSpace(cita.Observaciones) ? (object)DBNull.Value : cita.Observaciones;

                        var newIdParam = new OracleParameter(":newId", OracleDbType.Int32)
                        {
                            Direction = System.Data.ParameterDirection.Output
                        };
                        cmd.Parameters.Add(newIdParam);

                        System.Diagnostics.Debug.WriteLine("Ejecutando comando...");
                        int rowsAffected = cmd.ExecuteNonQuery();
                        System.Diagnostics.Debug.WriteLine($"Filas afectadas: {rowsAffected}");

                        if (newIdParam.Value != null && newIdParam.Value != DBNull.Value)
                        {
                            cita.IdCita = Convert.ToInt32(newIdParam.Value);
                            System.Diagnostics.Debug.WriteLine($"ID generado: {cita.IdCita}");
                        }

                        System.Diagnostics.Debug.WriteLine("=== GUARDADO EXITOSO ===");
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ERROR: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"StackTrace: {ex.StackTrace}");
                if (ex.InnerException != null)
                {
                    System.Diagnostics.Debug.WriteLine($"Inner Exception: {ex.InnerException.Message}");
                }
                throw new Exception("Error al agregar cita: " + ex.Message, ex);
            }
        }

        public void Update(Cita cita)
        {
            try
            {
                using (var conn = ConexionOracle.Instancia.ObtenerConexion())
                using (var cmd = new OracleCommand(@"
            UPDATE CITAS 
            SET ID_CLIENTE = :idCliente,
                ID_SERVICIO = :idServicio,
                FECHA = :fecha,
                HORA = :hora,
                ESTADO = :estado,
                OBSERVACIONES = :observaciones
            WHERE ID_CITA = :id", conn))
                {
                    cmd.Parameters.Add(":idCliente", OracleDbType.Int32).Value =
                        cita.Cliente?.IdUsuario ?? (object)DBNull.Value;

                    cmd.Parameters.Add(":idServicio", OracleDbType.Int32).Value =
                        cita.Servicio?.IdServicio ?? (object)DBNull.Value;

                    cmd.Parameters.Add(":fecha", OracleDbType.Date).Value = cita.Fecha;

                    // Formato HH:MI (5 caracteres)
                    cmd.Parameters.Add(":hora", OracleDbType.Varchar2).Value =
                        cita.Hora.ToString(@"hh\:mm");

                    cmd.Parameters.Add(":estado", OracleDbType.Varchar2).Value =
                        cita.Estado ?? "Pendiente";

                    cmd.Parameters.Add(":observaciones", OracleDbType.Varchar2).Value =
                        string.IsNullOrWhiteSpace(cita.Observaciones) ? (object)DBNull.Value : cita.Observaciones;

                    cmd.Parameters.Add(":id", OracleDbType.Int32).Value = cita.IdCita;

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected == 0)
                    {
                        throw new Exception($"No se encontro la cita con ID {cita.IdCita}");
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al actualizar cita: " + ex.Message, ex);
            }
        }


        public void Delete(int id)
        {
            try
            {
                using (var conn = ConexionOracle.Instancia.ObtenerConexion())
                using (var cmd = new OracleCommand("DELETE FROM CITAS WHERE ID_CITA = :id", conn))
                {
                    cmd.Parameters.Add(":id", OracleDbType.Int32).Value = id;
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected == 0)
                    {
                        throw new Exception($"No se encontró la cita con ID {id}");
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al eliminar cita: " + ex.Message, ex);
            }
        }
    }
}