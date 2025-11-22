using System;
using Oracle.ManagedDataAccess.Client;

namespace PeluqueriaPlus.DAL
{
    public class ConexionOracle
    {
        private static ConexionOracle _instancia;
        private readonly string _connectionString;

        private ConexionOracle()
        {
            // Configuración basada en tu captura de pantalla
            _connectionString = "Data Source=(DESCRIPTION=" +
                               "(ADDRESS=(PROTOCOL=TCP)(HOST=localhost)(PORT=1521))" +
                               "(CONNECT_DATA=(SERVICE_NAME=XEPDB1)));" +
                               "User Id=admin;Password=oracle;";
        }

        public static ConexionOracle Instancia
        {
            get
            {
                if (_instancia == null)
                    _instancia = new ConexionOracle();
                return _instancia;
            }
        }

        // ✅ CORREGIDO: Ahora retorna la cadena de conexión
        public static string ObtenerCadenaConexion()
        {
            return Instancia._connectionString;
        }

        public OracleConnection ObtenerConexion()
        {
            try
            {
                var conexion = new OracleConnection(_connectionString);
                conexion.Open();
                return conexion;
            }
            catch (Exception ex)
            {
                throw new Exception("Error al conectar con Oracle: " + ex.Message, ex);
            }
        }

        public bool ProbarConexion()
        {
            try
            {
                using (var conn = ObtenerConexion())
                {
                    return conn.State == System.Data.ConnectionState.Open;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}