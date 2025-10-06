using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using log4net;
using Navistar.DataContext;
using Navistar.Utils.Core;
using System.Threading.Tasks;
using Dapper;
using System.Data.SqlClient;
using DocumentFormat.OpenXml.Drawing;
using Navistar.Model.Response.Warranty;

namespace Navistar.Repository.CargaImp
{
    public abstract class BaseRepository
    {
        private readonly DBDatamartImp _dbConnection;
        private readonly ILog _log;
        private readonly ErrorManager _errorManager;
        protected BaseRepository(DBDatamartImp dbConnection, ILog log)
        {
            _dbConnection = dbConnection;
            _log = log;
            _errorManager = new ErrorManager(_log);
        }

        protected async Task<IEnumerable<T>> ExecuteQueryAsync<T>(string storedProcedure, object parameters = null)
        {
            SqlConnection _connection = null;
            try
            {
                _connection = _dbConnection.CrearConexion();
                if (_connection.State != ConnectionState.Open)
                {

                    await _connection.OpenAsync();
                }

                var result = await _connection.QueryAsync<T>(storedProcedure, parameters, commandType: CommandType.StoredProcedure);

                return result;
            }
            catch (Exception ex)
            {
                _errorManager.LogError(ex, $"Error ejecutando {storedProcedure}");
                closeConnection(_connection);
                throw new Exception(ex.Message, ex);
            }
            finally
            {
                closeConnection(_connection);
            }
        }

        public async Task<dynamic> ExecuteQueryMultipleAsync(string storedProcedure, object parameters = null)
        {
            SqlConnection _connection = null;
            try
            {
                _connection = _dbConnection.CrearConexion();
                if (_connection.State != ConnectionState.Open)
                {

                    await _connection.OpenAsync();
                }

                dynamic result = await _connection.QueryMultipleAsync(storedProcedure, parameters, commandType: CommandType.StoredProcedure);
                return result;
            }
            catch (Exception ex)
            {
                _errorManager.LogError(ex, $"Error ejecutando {storedProcedure}");
                closeConnection(_connection);
                throw new Exception(ex.Message, ex);
            }
            finally
            {
                //closeConnection(_connection);
            }
        }

        public async Task<T> ExecuteQueryFirstOrDefaultAsync<T>(string storedProcedure, object parameters = null)
        {
            SqlConnection _connection = null;
            try
            {
                _connection = _dbConnection.CrearConexion();
                if (_connection.State != ConnectionState.Open)
                {
                    await _connection.OpenAsync();
                }

                var result = await _connection.QueryFirstOrDefaultAsync<T>(storedProcedure, parameters, commandType: CommandType.StoredProcedure);
                return result;
            }
            catch (Exception ex)
            {
                _errorManager.LogError(ex, $"Error ejecutando {storedProcedure}");
                 await closeConnection(_connection);
                throw new Exception(ex.Message, ex);
            }
            finally
            {
                await closeConnection(_connection);
            }
        }

        protected async Task<int> ExecuteNonQueryAsync(string storedProcedure, object parameters = null)
        {
            SqlConnection _connection = null;
            SqlTransaction _transaction = null;
            try
            {
                _connection = _dbConnection.CrearConexion();
                if (_connection.State != ConnectionState.Open) { 
                    await _connection.OpenAsync();
                }

                _transaction = _connection.BeginTransaction();

                var rowsAffected = await _connection.ExecuteAsync(storedProcedure, parameters, _transaction, commandType: CommandType.StoredProcedure);
                _transaction.Commit();
                return rowsAffected;
            }
            catch (Exception ex)
            {
                _errorManager.LogError(ex, $"Error ejecutando {storedProcedure}");
                _transaction.Rollback();
                await closeConnection(_connection);
                throw new Exception(ex.Message, ex);
            }
            finally
            {
                await closeConnection(_connection);
            }
        }

        protected async Task<int> ExecuteNonQueryWithTimeOutAsync(string storedProcedure, object parameters = null, int commandTimeOut = 60)
        {
            SqlConnection _connection = null;
            SqlTransaction _transaction = null;
            try
            {
                _connection = _dbConnection.CrearConexion();
                if (_connection.State != ConnectionState.Open)
                {
                    await _connection.OpenAsync();
                }

                _transaction = _connection.BeginTransaction();

                var rowsAffected = await _connection.ExecuteAsync(storedProcedure, parameters, _transaction, commandTimeOut, commandType: CommandType.StoredProcedure);
                _transaction.Commit();
                return rowsAffected;
            }
            catch (Exception ex)
            {
                _errorManager.LogError(ex, $"Error ejecutando {storedProcedure}");
                _transaction.Rollback();
                await closeConnection(_connection);
                throw new Exception(ex.Message, ex);
            }
            finally
            {
                await closeConnection(_connection);
            }
        }


        private async Task closeConnection(SqlConnection _connection)
        {
            if (_connection != null)
            {
                if (_connection.State == ConnectionState.Open)
                {
                    await _connection.CloseAsync();
                }
            }
        }
    }
}
