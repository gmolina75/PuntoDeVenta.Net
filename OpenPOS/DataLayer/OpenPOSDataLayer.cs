using System;
using System.Data;
using System.Data.Common;
using System.Collections.Generic;
using DAL;

namespace OpenPOS.DataLayer
{
    /// <summary>
    /// Wrapper que conecta OpenPOS con la capa DAL de gmolina75.
    /// Provee métodos estandarizados para todas las operaciones de base de datos.
    /// </summary>
    public static class OpenPOSDataLayer
    {
        private static readonly DataAccess _dal = new DataAccess();

        /// <summary>
        /// Configura la conexión a la base de datos usando DAL de gmolina75
        /// </summary>
        /// <param name="connectionString">Cadena de conexión SQL Server</param>
        /// <returns>True si la conexión es exitosa</returns>
        public static bool ConfigurarConexion(string connectionString)
        {
            try
            {
                // Configurar el provider según la cadena de conexión
                _dal.SetConnectionString(connectionString);
                return _dal.TestConnection(ref _dummyMsg);
            }
            catch (Exception ex)
            {
                _lastError = ex.Message;
                return false;
            }
        }

        /// <summary>
        /// Ejecuta una consulta y retorna un DataSet
        /// </summary>
        public static DataSet EjecutarConsulta(string sql, params ParamStruct[] params)
        {
            try
            {
                return _dal.ExecDataSet(sql, CommandType.Text, params);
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
        public static int EjecutarComando(string sql, params ParamStruct[] params)
        {
            try
            {
                return _dal.ExecNonQuery(sql, CommandType.Text, params);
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
        public static object EjecutarEscalares(string sql, params ParamStruct[] params)
        {
            try
            {
                return _dal.ExecScalar(sql, CommandType.Text, params);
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
        public static async System.Threading.Tasks.Task<DataSet> EjecutarConsultaAsync(string sql, params ParamStruct[] params)
        {
            try
            {
                return await _dal.ExecDataSetAsync(sql, CommandType.Text, params);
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
    }
}