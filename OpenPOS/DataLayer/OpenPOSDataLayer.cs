using System;
using System.Data;
using System.Data.Common;
using System.Collections.Generic;
using DAL;
using OpenPOS.Logging;

namespace OpenPOS.DataLayer
{
    /// <summary>
    /// Wrapper que conecta OpenPOS con la capa DAL de gmolina75.
    /// Provee métodos estandarizados para todas las operaciones de base de datos.
    /// Soporta múltiples proveedores: SQL Server, MySQL, PostgreSQL, Oracle, SQLite, ODBC, OLE DB.
    /// </summary>
    public static class OpenPOSDataLayer
    {
        private static readonly DataAccess _dal = new DataAccess();
        private static readonly string _component = "OpenPOSDataLayer";

        /// <summary>
        /// Configura la conexión a la base de datos usando DAL de gmolina75
        /// </summary>
        /// <param name="connectionString">Cadena de conexión SQL Server</param>
        /// <param name="provider">Proveedor ADO.NET (por defecto: SQLClient)</param>
        /// <returns>True si la conexión es exitosa</returns>
        public static bool ConfigurarConexion(string connectionString, EnumProviders provider = EnumProviders.SQLClient)
        {
            try
            {
                _dal.Provider = provider;
                _dal.SetConnectionString(connectionString);
                return _dal.TestConnection(ref _dummyMsg);
            }
            catch (Exception ex)
            {
                _lastError = ex.Message;
                Logger.Error(new Exception($"ConfigurarConexion falló para proveedor {provider}", ex),
                    $"[{_component}] Error al configurar conexión");
                return false;
            }
        }

        /// <summary>
        /// Configura la conexión para un proveedor específico
        /// </summary>
        public static bool ConfigurarConexionMySQL(string connectionString) =>
            ConfigurarConexion(connectionString, EnumProviders.MySqlClient);

        /// <summary>
        /// Configura la conexión para PostgreSQL
        /// </summary>
        public static bool ConfigurarConexionPostgreSQL(string connectionString) =>
            ConfigurarConexion(connectionString, EnumProviders.Npgsql);

        /// <summary>
        /// Configura la conexión para Oracle
        /// </summary>
        public static bool ConfigurarConexionOracle(string connectionString) =>
            ConfigurarConexion(connectionString, EnumProviders.OracleClient);

        /// <summary>
        /// Configura la conexión para SQLite
        /// </summary>
        public static bool ConfigurarConexionSQLite(string connectionString) =>
            ConfigurarConexion(connectionString, EnumProviders.SQLLITE);

        /// <summary>
        /// Configura la conexión para ODBC
        /// </summary>
        public static bool ConfigurarConexionODBC(string connectionString) =>
            ConfigurarConexion(connectionString, EnumProviders.ODBC);

        /// <summary>
        /// Configura la conexión para OLE DB
        /// </summary>
        public static bool ConfigurarConexionOLEDB(string connectionString) =>
            ConfigurarConexion(connectionString, EnumProviders.OLEDB);

        /// <summary>
        /// Ejecuta una consulta y retorna un DataSet
        /// </summary>
        public static DataSet EjecutarConsulta(string sql, params ParamStruct[] parameters)
        {
            try
            {
                return _dal.ExecDataSet(sql, CommandType.Text, parameters);
            }
            catch (Exception ex)
            {
                _lastError = ex.Message;
                return null;
            }
        }

        /// <summary>
        /// Ejecuta un comando SQL y retorna el número de filas afectadas
        /// </summary>
        public static int EjecutarComando(string sql, params ParamStruct[] parameters)
        {
            try
            {
                return _dal.ExecNonQuery(sql, CommandType.Text, parameters);
            }
            catch (Exception ex)
            {
                _lastError = ex.Message;
                return -1;
            }
        }

        /// <summary>
        /// Ejecuta una consulta y retorna un valor escalar
        /// </summary>
        public static object EjecutarEscalares(string sql, params ParamStruct[] parameters)
        {
            try
            {
                return _dal.ExecScalar(sql, CommandType.Text, parameters);
            }
            catch (Exception ex)
            {
                _lastError = ex.Message;
                return null;
            }
        }

        /// <summary>
        /// Version async de EjecutarConsulta
        /// </summary>
        public static async System.Threading.Tasks.Task<DataSet> EjecutarConsultaAsync(string sql, params ParamStruct[] parameters)
        {
            try
            {
                return await _dal.ExecDataSetAsync(sql, CommandType.Text, parameters);
            }
            catch (Exception ex)
            {
                _lastError = ex.Message;
                return null;
            }
        }

        /// <summary>
        /// Crea un parámetro para consultas parametrizadas
        /// </summary>
        public static ParamStruct CrearParametro(string nombre, DbType tipo, object valor)
        {
            return new ParamStruct
            {
                ParamName = nombre,
                DataType = tipo,
                value = valor,
                direction = ParameterDirection.Input
            };
        }

        /// <summary>
        /// Obtiene el último error de conexión
        /// </summary>
        public static string ObtenerUltimoError()
        {
            return _lastError;
        }

        // Campos privados
        private static string _lastError = "";
        private static string _dummyMsg = "";

        /// <summary>
        /// Inicia una transacción
        /// </summary>
        public static void IniciarTransaccion(IsolationLevel nivel = IsolationLevel.ReadCommitted)
        {
            _dal.BeginTrans(nivel);
        }

        /// <summary>
        /// Confirma una transacción
        /// </summary>
        public static void ConfirmarTransaccion(bool cerrarConexion = true)
        {
            _dal.CommitTrans(cerrarConexion);
        }

        /// <summary>
        /// Revierte una transacción
        /// </summary>
        public static void RechazarTransaccion()
        {
            _dal.AbortTrans();
        }

        /// <summary>
        /// Verifica si la instancia está en transacción
        /// </summary>
        public static bool EstaEnTransaccion() => _dal.IsInTransaction();

        /// <summary>
        /// Obtiene el proveedor actualmente configurado
        /// </summary>
        public static EnumProviders ObtenerProveedorActual() => _dal.Provider;

        /// <summary>
        /// Verifica la conexión sin ejecutar comandos
        /// </summary>
        public static bool VerificarConexion()
        {
            try
            {
                return _dal.TestConnection(ref _dummyMsg);
            }
            catch (Exception ex)
            {
                _lastError = ex.Message;
                return false;
            }
        }
    }
}
