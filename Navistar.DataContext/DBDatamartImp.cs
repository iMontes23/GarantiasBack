using Microsoft.Extensions.Options;
using System.Data.SqlClient;
using Mastercon;
using System;
using log4net;
using Navistar.Utils.Core;


namespace Navistar.DataContext
{
    public class DBDatamartImp
    {
        private Masterconnect_Interface _dbConnectionString;
        private readonly IOptions<ConnectionsConfig> _connectionsConfig;
        private ILog _log;
        private readonly ErrorManager _errorManager;

        // Variable estática para almacenar la cadena de conexión (Singleton)
        private static string _cachedConnectionString;

        // Atributo para garantizar el acceso seguro a la variable
        private static readonly object _lock = new object();

        public DBDatamartImp(IOptions<ConnectionsConfig> connectionsConfig)
        {
            _dbConnectionString = new Masterconnect();
            _connectionsConfig = connectionsConfig;
            _log = new Navistar.Utils.Logger.Logger().GetLog();
            _errorManager = new ErrorManager(_log);
        }

        public string getAppCode()
        {
            return _connectionsConfig.Value.APP_CODE;
        }
        
        //public SqlConnection CrearConexion()
        //{
        //    try
        //    {
        //        string connectionString = _dbConnectionString.GetDataConn(_connectionsConfig.Value.APP_NAME, _connectionsConfig.Value.APP_DB);
        //        Console.WriteLine(connectionString);
        //        return new SqlConnection(connectionString + "Timeout=30;");
        //    }
        //    catch (Exception exception)
        //    {
        //        _errorManager.LogError(exception, "DBDatamartImp.CrearConexion");
        //        throw;
        //    }
        //}
        
        
        public SqlConnection CrearConexion()
        {
            try
            {
                string connectionString = GetCachedConnectionString();
                //_errorManager.LogInfo("cadena:"+ connectionString);
                var connection = new SqlConnection(connectionString);
                return connection;
            }
            catch (Exception ex)
            {
                // Si falla la conexión, actualiza la cadena de conexión

                ClearConnectionStringCache();

                string newConnectionString = GetCachedConnectionString();
                var connection = new SqlConnection(newConnectionString);
                return connection;
            }
        }
        
        // Obtiene la cadena de conexión desde el cache o consulta nuevamente si no está en cache
        private string GetCachedConnectionString()
        {
            if (_cachedConnectionString == null)
            {
                lock (_lock)
                {
                    if (_cachedConnectionString == null)
                    {
                        _cachedConnectionString = GetDataConn();
                    }
                }
            }
            return _cachedConnectionString;
        }

        // Método para limpiar el cache de la cadena de conexión (cuando exista un fallo)
        private void ClearConnectionStringCache()
        {
            lock (_lock) 
            {
                _cachedConnectionString = null;
            }
        }

        // Método que consulta la cadena de conexión
        private string GetDataConn()
        {

            string connectionString = connectionString = (_connectionsConfig.Value.CONNECTION_STRING_AUX.Length == 0 ? "Data Source=NMXSVP86; Initial Catalog=Navistar_ExtraccionReclamosGarantias; User Id=datamart; Password=datamart;" : _connectionsConfig.Value.CONNECTION_STRING_AUX);
            if(_connectionsConfig.Value.USE_MASTERCONN)
            {
                connectionString = _dbConnectionString.GetDataConn(_connectionsConfig.Value.APP_NAME, _connectionsConfig.Value.APP_DB);
            }
            
            connectionString += "Max Pool Size=100;Min Pool Size=0; Timeout=30;";
            return connectionString;
        }
    }
}
