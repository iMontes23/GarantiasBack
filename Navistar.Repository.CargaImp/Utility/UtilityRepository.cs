using System.Collections.Generic;
using System.Data;
using System;
using System.Threading.Tasks;
using Dapper;
using DocumentFormat.OpenXml.Bibliography;
using log4net;
using Navistar.Database.Carga.Query.Security;
using Navistar.DataContext;
using Navistar.Model.Response;
using Navistar.Model.Response.Warranty;
using Navistar.Repository.Carga.Utility;
using Navistar.Repository.Carga.Warranty;
using Navistar.Utils.Core;
using Navistar.Utils.Logger;

namespace Navistar.Repository.CargaImp.Utility
{
    public class UtilityRepository : BaseRepository, IUtilityRepository
    {
        private DBDatamartImp _dbConnection;
        private ILog _log;
        private readonly ErrorManager _errorManager;

        public UtilityRepository(DBDatamartImp dbConnection) : base(dbConnection, new Navistar.Utils.Logger.Logger().GetLog())
        {
            _dbConnection = dbConnection;
            _log = new Logger().GetLog();
            _errorManager = new ErrorManager(_log);
        }

        public async Task<ExecutionResponse> getWeekDays(int ID)
        {
            ExecutionResponse response = new ExecutionResponse();
            try
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@cd_ID", ID, DbType.Int32, ParameterDirection.Input);

                string storedProcedure = SpNamesDB.GET_WEEKDAYS_INFO;
                response = await ExecuteQueryFirstOrDefaultAsync<ExecutionResponse>(storedProcedure, parameters);

                return response;

            }
            catch (Exception exception)
            {
                var parametros = new
                {
                    ID = ID
                };
                _errorManager.LogError(exception, "UtilityRepository.getWeekDays", parametros);
                throw;
            }
        }
    }
}
