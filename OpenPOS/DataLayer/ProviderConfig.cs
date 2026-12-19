using System;
using System.Data;
using DAL;

namespace OpenPOS.DataLayer
{
    /// <summary>
    /// Configuración para diferentes proveedores de bases de datos
    /// </summary>
    public static class ProviderConfig
    {
        /// <summary>
        /// Tipos de proveedores soportados
        /// </summary>
        public static class Providers
        {
            public const string SQL_SERVER = "SQL Server";
            public const string MYSQL = "MySQL";
            public const string POSTGRESQL = "PostgreSQL";
            public const string ORACLE = "Oracle";
            public const string SQLITE = "SQLite";
            public const string ODBC = "ODBC";
            public const string OLEDB = "OLE DB";
        }

        /// <summary>
        /// Estructuras de conexión predefinidas para cada proveedor
        /// </summary>
        public static class ConnectionStrings
        {
            /// <summary>
            /// SQL Server (predeterminado)
            /// Data Source=servidor;Initial Catalog=base;User ID=usuario;Password=clave;
            /// Data Source=.\SQLEXPRESS;Initial Catalog=OpenPOS;Integrated Security=true;
            /// </summary>
            public static string SQLServer(string server = ".", string database = "OpenPOS", string user = null, string password = null)
            {
                if (string.IsNullOrEmpty(user))
                    return $"Data Source={server};Initial Catalog={database};Integrated Security=true;";
                return $"Data Source={server};Initial Catalog={database};User ID={user};Password={password};";
            }

            /// <summary>
            /// MySQL
            /// Server=servidor;Database=base;Uid=usuario;Pwd=clave;
            /// </summary>
            public static string MySQL(string server = "localhost", string database = "openpos", string user = "root", string password = "")
            {
                return $"Server={server};Database={database};Uid={user};Pwd={password};";
            }

            /// <summary>
            /// PostgreSQL
            /// Host=servidor;Port=puerto;Database=base;Username=usuario;Password=clave;
            /// </summary>
            public static string PostgreSQL(string host = "localhost", int port = 5432, string database = "openpos", string user = "postgres", string password = "")
            {
                return $"Host={host};Port={port};Database={database};Username={user};Password={password};";
            }

            /// <summary>
            /// Oracle (ODP.NET)
            /// Data Source=servidor:puerto/servicio;User Id=usuario;Password=clave;
            /// </summary>
            public static string Oracle(string dsn = "localhost:1521/XE", string user = "USER", string password = "PASS")
            {
                return $"Data Source={dsn};User Id={user};Password={password};";
            }

            /// <summary>
            /// SQLite
            /// Data Source=ruta archivo.db
            /// </summary>
            public static string SQLite(string filePath = "openpos.db")
            {
                return $"Data Source={filePath};";
            }

            /// <summary>
            /// ODBC
            /// Driver={nombre driver};Server=servidor;Database=base;Uid=usuario;Pwd=clave;
            /// </summary>
            public static string ODBC(string driver, string server = "", string database = "", string user = "", string password = "")
            {
                var parts = new[] { $"Driver={driver}" };
                if (!string.IsNullOrEmpty(server)) parts[^1] = $"{parts[^1]};Server={server}";
                if (!string.IsNullOrEmpty(database)) parts[^1] += $";Database={database}";
                if (!string.IsNullOrEmpty(user)) parts[^1] += $";Uid={user}";
                if (!string.IsNullOrEmpty(password)) parts[^1] += $";Pwd={password}";
                return string.Join(";", parts);
            }
        }

        /// <summary>
        /// Configura el proveedor para el DAL
        /// </summary>
        public static void ConfigurarProveedor(EnumProviders provider)
        {
            _currentProvider = provider;
        }

        /// <summary>
        /// Obtiene el proveedor actualmente configurado
        /// </summary>
        public static EnumProviders ObtenerProveedorActual()
        {
            return _currentProvider;
        }

        /// <summary>
        /// Verifica si el proveedor está soportado
        /// </summary>
        public static bool IsProviderSupported(string providerName)
        {
            return providerName switch
            {
                "SQL Server" or "SqlServer" or "sqlserver" => true,
                "MySQL" or "mysql" => true,
                "PostgreSQL" or "PostgreSQL" or "postgresql" => true,
                "Oracle" or "oracle" => true,
                "SQLite" or "sqlite" => true,
                "ODBC" or "odbc" => true,
                "OLEDB" or "oledb" => true,
                _ => false
            };
        }

        /// <summary>
        /// Obtiene el EnumProviders correspondiente al nombre
        /// </summary>
        public static EnumProviders GetProviderEnum(string providerName)
        {
            return providerName.ToLower() switch
            {
                "sql server" or "sqlserver" => EnumProviders.SQLClient,
                "mysql" => EnumProviders.MySqlClient,
                "postgresql" or "postgresql" => EnumProviders.Npgsql,
                "oracle" => EnumProviders.OracleClient,
                "sqlite" => EnumProviders.SQLLITE,
                "odbc" => EnumProviders.ODBC,
                "oledb" => EnumProviders.OLEDB,
                _ => EnumProviders.SQLClient
            };
        }

        private static EnumProviders _currentProvider = EnumProviders.SQLClient;
    }
}