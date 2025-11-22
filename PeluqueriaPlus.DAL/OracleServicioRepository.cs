using System;
using System.Collections.Generic;
using Oracle.ManagedDataAccess.Client;
using PeluqueriaPlus.Entities;

namespace PeluqueriaPlus.DAL
{
    public class OracleServicioRepository : IServicioRepository
    {
        public List<Servicio> GetAll()
        {
            var lista = new List<Servicio>();
            try
            {
                using (var conn = ConexionOracle.Instancia.ObtenerConexion())
                using (var cmd = new OracleCommand("SELECT * FROM SERVICIOS ORDER BY ID_SERVICIO", conn))
               
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new Servicio
                        {
                            IdServicio = Convert.ToInt32(reader["ID_SERVICIO"]),
                            Nombre = reader["NOMBRE"].ToString(),
                            Descripcion = reader["DESCRIPCION"] != DBNull.Value ? reader["DESCRIPCION"].ToString() : "",
                            Duracion = TimeSpan.FromMinutes(Convert.ToDouble(reader["DURACION_MINUTOS"])),
                            Precio = Convert.ToDecimal(reader["PRECIO"])
                        });
                    }
                }

            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener servicios: " + ex.Message, ex);
            }
            return lista;
        }

        public Servicio GetById(int id)
        {
            try
            {
                using (var conn = ConexionOracle.Instancia.ObtenerConexion())
                using (var cmd = new OracleCommand("SELECT * FROM SERVICIOS WHERE ID_SERVICIO = :id", conn))
                {
                    cmd.Parameters.Add(":id", OracleDbType.Int32).Value = id;
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Servicio
                            {
                                IdServicio = Convert.ToInt32(reader["ID_SERVICIO"]),
                                Nombre = reader["NOMBRE_SERVICIO"].ToString(),
                                Descripcion = reader["DESCRIPCION"] != DBNull.Value ? reader["DESCRIPCION"].ToString() : "",
                                Duracion = TimeSpan.FromMinutes(Convert.ToDouble(reader["DURACION_MINUTOS"])),
                                Precio = Convert.ToDecimal(reader["PRECIO"])
                            };
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener servicio: " + ex.Message, ex);
            }
            return null;
        }

        public void Add(Servicio servicio)
        {
            try
            {
                using (var conn = ConexionOracle.Instancia.ObtenerConexion())
                using (var cmd = new OracleCommand(@"
                    INSERT INTO SERVICIOS (NOMBRE_SERVICIO, DESCRIPCION, DURACION_MINUTOS, PRECIO, ESTADO)
                    VALUES (:nombre, :descripcion, :duracion, :precio, 'ACTIVO')", conn))
                {
                    cmd.Parameters.Add(":nombre", OracleDbType.Varchar2).Value = servicio.Nombre;
                    cmd.Parameters.Add(":descripcion", OracleDbType.Varchar2).Value = servicio.Descripcion ?? string.Empty;
                    cmd.Parameters.Add(":duracion", OracleDbType.Int32).Value = (int)servicio.Duracion.TotalMinutes;
                    cmd.Parameters.Add(":precio", OracleDbType.Decimal).Value = servicio.Precio;
                    
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al agregar servicio: " + ex.Message, ex);
            }
        }

        public void Update(Servicio servicio)
        {
            try
            {
                using (var conn = ConexionOracle.Instancia.ObtenerConexion())
                using (var cmd = new OracleCommand(@"
                    UPDATE SERVICIOS 
                    SET NOMBRE_SERVICIO = :nombre,
                        DESCRIPCION = :descripcion,
                        DURACION_MINUTOS = :duracion,
                        PRECIO = :precio
                    WHERE ID_SERVICIO = :id", conn))
                {
                    cmd.Parameters.Add(":nombre", OracleDbType.Varchar2).Value = servicio.Nombre;
                    cmd.Parameters.Add(":descripcion", OracleDbType.Varchar2).Value = servicio.Descripcion ?? string.Empty;
                    cmd.Parameters.Add(":duracion", OracleDbType.Int32).Value = (int)servicio.Duracion.TotalMinutes;
                    cmd.Parameters.Add(":precio", OracleDbType.Decimal).Value = servicio.Precio;
                    cmd.Parameters.Add(":id", OracleDbType.Int32).Value = servicio.IdServicio;
                    
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al actualizar servicio: " + ex.Message, ex);
            }
        }

        public void Delete(int id)
        {
            try
            {
                using (var conn = ConexionOracle.Instancia.ObtenerConexion())
                using (var cmd = new OracleCommand("DELETE FROM SERVICIOS WHERE ID_SERVICIO = :id", conn))
                {
                    cmd.Parameters.Add(":id", OracleDbType.Int32).Value = id;
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al eliminar servicio: " + ex.Message, ex);
            }
        }
    }
}
