using Dapper;
using log4net;
using Navistar.Database.Carga.Query;
using Navistar.Database.Carga.Query.Security;
using Navistar.DataContext;
using Navistar.Model.common.DTO.Security;
using Navistar.Repository.Carga.Security;
using Navistar.Utils.Core;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace Navistar.Repository.CargaImp.Security
{
    public class UserAccessRepository : IUserAccessRepository
    {

        private DBDatamartImp _dbConnection;
        private ILog _log;
        private readonly ErrorManager _errorManager;

        public UserAccessRepository(DBDatamartImp dbConnection)
        {
            _dbConnection = dbConnection;
            _log = new Navistar.Utils.Logger.Logger().GetLog();
            _errorManager = new ErrorManager(_log);
        }


        public async Task<UserInformationDTO> GetUserInformation(string userID)
        {
            try
            {
               
                var parameters = new DynamicParameters();
                parameters.Add(ArgumentsNamesDB.USER_ID, userID, DbType.String, ParameterDirection.Input);

                string storedProcedure = SpNamesDB.GET_USER_INFORMATION;
                using var _dbContext = this._dbConnection.CrearConexion();
                await _dbContext.OpenAsync();
                IEnumerable<UserInformationDTO> result = await _dbContext.QueryAsync<UserInformationDTO>(
                    storedProcedure,
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                return result.Count() > 0 ? result.First() : null;

            }
            catch (Exception exception)
            {
                var parametros = new
                {
                    userID = userID
                };
                _errorManager.LogError(exception, "UserAccessRepository.GetUserInformation", parametros);
                throw;
            }
        }

        public async Task<IEnumerable<UserApplicationDTO>> GetUserMenuItems(string userID)
        {
            try
            {
                string appCode = this._dbConnection.getAppCode();
                var parameters = new DynamicParameters();
                parameters.Add(ArgumentsNamesDB.NTUSER, userID, DbType.String, ParameterDirection.Input);
                parameters.Add(ArgumentsNamesDB.APP_CODE, string.IsNullOrWhiteSpace(appCode) ? Constants.EMPTY_STRING : appCode.Trim(),
                    DbType.String, ParameterDirection.Input);

                var parameters2 = new DynamicParameters();
                parameters2.Add(ArgumentsNamesDB.APP_CODE, string.IsNullOrWhiteSpace(appCode) ? Constants.EMPTY_STRING : appCode.Trim(),
                    DbType.String, ParameterDirection.Input);

                string storedProcedureAplication = SpNamesDB.GET_USER_APLICATION;
                string storedProcedurePermission = SpNamesDB.GET_USER_PERMISSIONS;

                using var _dbContext = this._dbConnection.CrearConexion();
                await _dbContext.OpenAsync();

                IEnumerable<UserMenuOptionDTO> result = await _dbContext.QueryAsync<UserMenuOptionDTO>(
                        storedProcedurePermission,
                        parameters,
                        commandType: CommandType.StoredProcedure
                    );

                IEnumerable<UserApplicationDTO> result2 = await _dbContext.QueryAsync<UserApplicationDTO>(
                        storedProcedureAplication,
                        parameters2,
                        commandType: CommandType.StoredProcedure
                 );

                if (result2 != null)
                {
                    result2.First().Type = "MENU";
                    result2.First().HasOptions = true;
                }

                MapMenuData(result2, result);

                return result2;
            }
            catch (Exception exception)
            {
                var parametros = new
                {
                    userID = userID
                };
                _errorManager.LogError(exception, "UserAccessRepository.GetUserMenuItems", parametros);
                throw;
            }
        }


        private IEnumerable<UserApplicationDTO> MapMenuData(
            IEnumerable<UserApplicationDTO> applicationsUser, IEnumerable<UserMenuOptionDTO> optionsMenuUser)
        {
            try
            {
                Dictionary<string, List<UserMenuOptionDTO>> optionsByApp = new Dictionary<string, List<UserMenuOptionDTO>>();
                foreach (var option in optionsMenuUser)
                {
                    if (!optionsByApp.ContainsKey(option.AppCode))
                    {
                        optionsByApp[option.AppCode] = new List<UserMenuOptionDTO>();
                    }
                    optionsByApp[option.AppCode].Add(option);
                }

                foreach (var application in applicationsUser)
                {
                    if (optionsByApp.TryGetValue(application.AppCode, out var opcionesParaMenu))
                    {
                        application.ApplicationOptions = opcionesParaMenu;
                    }
                    else
                    {
                        application.ApplicationOptions = new List<UserMenuOptionDTO>();
                    }
                }
                return applicationsUser;

            }
            catch (Exception exception)
            {
                _errorManager.LogError(exception, "UserAccessRepository.MapMenuData");
                throw exception;
            }
        }

    }
}
