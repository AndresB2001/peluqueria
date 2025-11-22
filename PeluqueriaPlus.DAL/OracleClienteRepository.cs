using System;
using System.Collections.Generic;
using Oracle.ManagedDataAccess.Client;
using PeluqueriaPlus.Entities;

namespace PeluqueriaPlus.DAL
{
    public class OracleClienteRepository : IClienteRepository
    {
        public List<Cliente> GetAll()
        {
            var lista = new List<Cliente>();
            try
            {
                using (var conn = ConexionOracle.Instancia.ObtenerConexion())
                using (var cmd = new OracleCommand("select U.ID_USUARIO, U.nombre || ' ' || u.apellido as NOMBRECOMPLETO from clientes C left join usuarios U on U.id_usuario = C.id_usuario", conn))

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new Cliente
                        {
                            IdUsuario = Convert.ToInt32(reader["ID_USUARIO"]),
                            NombreUsuario = reader["NOMBRECOMPLETO"].ToString()
                        });
                    }
                }

            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener clientes: " + ex.Message, ex);
            }
            return lista;
        }

        public Cliente GetById(int id)
        {
            try
            {
                using (var conn = ConexionOracle.Instancia.ObtenerConexion())
                using (var cmd = new OracleCommand("SELECT * FROM CLIENTES WHERE ID_CLIENTE = :id", conn))
                {
                    cmd.Parameters.Add(":id", OracleDbType.Int32).Value = id;
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Cliente
                            {
                                IdUsuario = Convert.ToInt32(reader["ID_CLIENTE"]),
                                Nombre = reader["NOMBRES"].ToString(),
                                Apellido = reader["APELLIDOS"].ToString(),
                                Correo = reader["EMAIL"] != DBNull.Value ? reader["EMAIL"].ToString() : "",
                                Telefono = reader["TELEFONO"] != DBNull.Value ? reader["TELEFONO"].ToString() : "",
                                SaldoPendiente = 0
                            };
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al obtener cliente: " + ex.Message, ex);
            }
            return null;
        }

        public void Add(Cliente cliente)
        {
            try
            {
                using (var conn = ConexionOracle.Instancia.ObtenerConexion())
                using (var cmd = new OracleCommand(@"
                    INSERT INTO CLIENTES (NOMBRES, APELLIDOS, EMAIL, TELEFONO, ESTADO)
                    VALUES (:nombres, :apellidos, :email, :telefono, 'ACTIVO')", conn))
                {
                    cmd.Parameters.Add(":nombres", OracleDbType.Varchar2).Value = cliente.Nombre;
                    cmd.Parameters.Add(":apellidos", OracleDbType.Varchar2).Value = cliente.Apellido;
                    cmd.Parameters.Add(":email", OracleDbType.Varchar2).Value = cliente.Correo ?? "";
                    cmd.Parameters.Add(":telefono", OracleDbType.Varchar2).Value = cliente.Telefono ?? "";
                    
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al agregar cliente: " + ex.Message, ex);
            }
        }

        public void Update(Cliente cliente)
        {
            try
            {
                using (var conn = ConexionOracle.Instancia.ObtenerConexion())
                using (var cmd = new OracleCommand(@"
                    UPDATE CLIENTES 
                    SET NOMBRES = :nombres,
                        APELLIDOS = :apellidos,
                        EMAIL = :email,
                        TELEFONO = :telefono
                    WHERE ID_CLIENTE = :id", conn))
                {
                    cmd.Parameters.Add(":nombres", OracleDbType.Varchar2).Value = cliente.Nombre;
                    cmd.Parameters.Add(":apellidos", OracleDbType.Varchar2).Value = cliente.Apellido;
                    cmd.Parameters.Add(":email", OracleDbType.Varchar2).Value = cliente.Correo ?? "";
                    cmd.Parameters.Add(":telefono", OracleDbType.Varchar2).Value = cliente.Telefono ?? "";
                    cmd.Parameters.Add(":id", OracleDbType.Int32).Value = cliente.IdUsuario;
                    
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al actualizar cliente: " + ex.Message, ex);
            }
        }

        public void Delete(int id)
        {
            try
            {
                using (var conn = ConexionOracle.Instancia.ObtenerConexion())
                using (var cmd = new OracleCommand("DELETE FROM CLIENTES WHERE ID_CLIENTE = :id", conn))
                {
                    cmd.Parameters.Add(":id", OracleDbType.Int32).Value = id;
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error al eliminar cliente: " + ex.Message, ex);
            }
        }
    }
}
