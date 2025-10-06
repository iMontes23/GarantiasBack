using Dapper;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using System;
using log4net;
using Navistar.Database.Carga.Query.Security;
using Navistar.DataContext;
using Navistar.Model.common.DTO.Catalog;
using Navistar.Repository.Carga.Catalog;
using Navistar.Utils.Core;
using DocumentFormat.OpenXml.Bibliography;

namespace Navistar.Repository.CargaImp.Catalog
{
    public class CatalogRepository : BaseRepository, ICatalogRepository
    {
        private DBDatamartImp _dbConnection;
        private ILog _log;
        private readonly ErrorManager _errorManager;

        public CatalogRepository(DBDatamartImp dbConnection) : base(dbConnection, new Navistar.Utils.Logger.Logger().GetLog())
        {
            _dbConnection = dbConnection;
            _log = new Navistar.Utils.Logger.Logger().GetLog();
            _errorManager = new ErrorManager(_log);
        }

        public async Task<IEnumerable<SelectDTO>> GetDealers(string UserID)
        {
            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@str_Opcion", "GetDealers", DbType.String, ParameterDirection.Input);
                parameters.Add("@UserID", UserID, DbType.String, ParameterDirection.Input);

                string storedProcedure = SpNamesDB.GET_CATALOG;
                return await ExecuteQueryAsync<SelectDTO>(storedProcedure, parameters);
            }
            catch (Exception ex)
            {
                var parametros = new
                {
                    UserID = UserID
                };
                _errorManager.LogError(ex, "CatalogRepository.GetDealers", parametros);
                throw;
            }

        }

        public async Task<IEnumerable<SelectDTO>> GetBranch(int DealerID)
        {
            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@str_Opcion", "GetBranch", DbType.String, ParameterDirection.Input);
                parameters.Add("@DealerID", DealerID, DbType.Int32, ParameterDirection.Input);

                string storedProcedure = SpNamesDB.GET_CATALOG;
                return await ExecuteQueryAsync<SelectDTO>(storedProcedure, parameters);
            }
            catch (Exception ex)
            {
                var parametros = new
                {
                    DealerID = DealerID
                };
                _errorManager.LogError(ex, "CatalogRepository.GetBranch", parametros);
                throw;
            }
        }

        public async Task<IEnumerable<SelectDTO>> GetYears()
        {
            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@str_Opcion", "GetYears", DbType.String, ParameterDirection.Input);
                

                string storedProcedure = SpNamesDB.GET_CATALOG;

                return await ExecuteQueryAsync<SelectDTO>(storedProcedure, parameters);
            }
            catch (Exception exception)
            {
                _errorManager.LogError(exception, "CatalogRepository.GetYears");
                throw;
            }
        }

        public async Task<IEnumerable<SelectDTO>> GetWeeksByYear(int year)
        {
            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@str_Opcion", "GetWeeksByYear", DbType.String, ParameterDirection.Input);
                parameters.Add("@UserID", "", DbType.String, ParameterDirection.Input);
                parameters.Add("@Year", year, DbType.Int32, ParameterDirection.Input);

                string storedProcedure = SpNamesDB.GET_CATALOG;

                return await ExecuteQueryAsync<SelectDTO>(storedProcedure, parameters);
            }
            catch (Exception exception)
            {
                _errorManager.LogError(exception, "CatalogRepository.GetWeeksByYear");
                throw;
            }
        }

        public async Task<IEnumerable<SelectDTO>> GetWeeks()
        {
            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@str_Opcion", "GetWeeks", DbType.String, ParameterDirection.Input);

                string storedProcedure = SpNamesDB.GET_CATALOG;

                return await ExecuteQueryAsync<SelectDTO>(storedProcedure, parameters);
            }
            catch (Exception exception)
            {
                _errorManager.LogError(exception, "CatalogRepository.GetWeeks");
                throw;
            }
        }

        public async Task<IEnumerable<SelectDTO>> GetStatus()
        {
            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@str_Opcion", "GetStatus", DbType.String, ParameterDirection.Input);

                string storedProcedure = SpNamesDB.GET_CATALOG;

                return await ExecuteQueryAsync<SelectDTO>(storedProcedure, parameters);
            }
            catch (Exception exception)
            {
                _errorManager.LogError(exception, "CatalogRepository.GetStatus");
                throw;
            }
        }

        public async Task<IEnumerable<SelectDTO>> GetStatusAdmin()
        {
            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@str_Opcion", "GetStatusWarrantyAdmin", DbType.String, ParameterDirection.Input);

                string storedProcedure = SpNamesDB.GET_CATALOG;

                return await ExecuteQueryAsync<SelectDTO>(storedProcedure, parameters);
            }
            catch (Exception exception)
            {
                _errorManager.LogError(exception, "CatalogRepository.GetStatusWarrantyAdmin");
                throw;
            }
        }

        public async Task<IEnumerable<SelectDTO>> GetNotifications()
        {
            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@str_Opcion", "GetNotifications", DbType.String, ParameterDirection.Input);

                string storedProcedure = SpNamesDB.GET_CATALOG;

                return await ExecuteQueryAsync<SelectDTO>(storedProcedure, parameters);
            }
            catch (Exception exception)
            {
                _errorManager.LogError(exception, "CatalogRepository.GetNotifications");
                throw;
            }
        }

        public async Task<IEnumerable<SelectDTO>> GetPeriodicity()
        {
            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@str_Opcion", "GetPeriodicity", DbType.String, ParameterDirection.Input);

                string storedProcedure = SpNamesDB.GET_CATALOG;

                return await ExecuteQueryAsync<SelectDTO>(storedProcedure, parameters);
            }
            catch (Exception exception)
            {
                _errorManager.LogError(exception, "CatalogRepository.GetPeriodicity");
                throw;
            }
        }

        public async Task<IEnumerable<SelectDTO>> GetStatusWarranty()
        {
            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@str_Opcion", "GetStatusWarranty", DbType.String, ParameterDirection.Input);

                string storedProcedure = SpNamesDB.GET_CATALOG;

                return await ExecuteQueryAsync<SelectDTO>(storedProcedure, parameters);
            }
            catch (Exception exception)
            {
                _errorManager.LogError(exception, "CatalogRepository.GetStatusWarranty");
                throw;
            }
        }

        public async Task<IEnumerable<SelectDTO>> GetWcs()
        {
            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@str_Opcion", "getWcs", DbType.String, ParameterDirection.Input);

                string storedProcedure = SpNamesDB.GET_CATALOG;

                return await ExecuteQueryAsync<SelectDTO>(storedProcedure, parameters);

            }
            catch (Exception exception)
            {
                _errorManager.LogError(exception, "CatalogRepository.GetWcs");
                throw;
            }
        }

        public async Task<IEnumerable<SelectDTO>> GetReasons()
        {
            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@str_Opcion", "GetReason", DbType.String, ParameterDirection.Input);

                string storedProcedure = SpNamesDB.GET_CATALOG;
                return await ExecuteQueryAsync<SelectDTO>(storedProcedure, parameters);
            }
            catch (Exception ex)
            {

                _errorManager.LogError(ex, "CatalogRepository.GetReason");
                throw;
            }

        }

        public async Task<IEnumerable<SelectDTO>> GetStatusReconcile()
        {
            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@str_Opcion", "GetStatusRecon", DbType.String, ParameterDirection.Input);

                string storedProcedure = SpNamesDB.GET_CATALOG;

                return await ExecuteQueryAsync<SelectDTO>(storedProcedure, parameters);
            }
            catch (Exception exception)
            {
                _errorManager.LogError(exception, "CatalogRepository.GetStatusReconcile");
                throw;
            }
        }

        public async Task<IEnumerable<SelectDTO>> GetStatusCertifyAccount()
        {
            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@str_Opcion", "GetStatusCertifyAccount", DbType.String, ParameterDirection.Input);

                string storedProcedure = SpNamesDB.GET_CATALOG;

                return await ExecuteQueryAsync<SelectDTO>(storedProcedure, parameters);
            }
            catch (Exception exception)
            {
                _errorManager.LogError(exception, "CatalogRepository.GetStatusReconcile");
                throw;
            }
        }

        public async Task<IEnumerable<SelectDTO>> GetStatusOfReportedClaims()
        {
            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@str_Opcion", "GetStatusOfReportedClaims", DbType.String, ParameterDirection.Input);

                string storedProcedure = SpNamesDB.GET_CATALOG;

                return await ExecuteQueryAsync<SelectDTO>(storedProcedure, parameters);
            }
            catch (Exception exception)
            {
                _errorManager.LogError(exception, "CatalogRepository.GetStatusOfReportedClaims");
                throw;
            }
        }

        public async Task<IEnumerable<SelectDTO>> GetDealersUnReconciledClaims(string UserID)
        {
            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@str_Opcion", "GetDealersUnReconciledClaims", DbType.String, ParameterDirection.Input);
                parameters.Add("@UserID", UserID, DbType.String, ParameterDirection.Input);

                string storedProcedure = SpNamesDB.GET_CATALOG;
                return await ExecuteQueryAsync<SelectDTO>(storedProcedure, parameters);
            }
            catch (Exception ex)
            {
                var parametros = new
                {
                    UserID = UserID
                };
                _errorManager.LogError(ex, "CatalogRepository.GetDealersUnReconciledClaims", parametros);
                throw;
            }
        }

        public async Task<IEnumerable<SelectDTO>> GetReasonApproval()
        {
            try
            {
                var parameters = new DynamicParameters();
                parameters.Add("@str_Opcion", "GetReasonApproval", DbType.String, ParameterDirection.Input);

                string storedProcedure = SpNamesDB.GET_CATALOG;
                return await ExecuteQueryAsync<SelectDTO>(storedProcedure, parameters);
            }
            catch (Exception ex)
            {

                _errorManager.LogError(ex, "CatalogRepository.GetReasonApproval");
                throw;
            }

        }

        public async Task<IEnumerable<SelectDTO>> GetMail(int DealerID)
        {
            try
            {
                if (DealerID == 1 || DealerID == 4 || DealerID == 7)
                {
                    DealerID = 418;
                }
                else if(DealerID == 8)
                {
                    DealerID = 413;
                }

                var parameters = new DynamicParameters();
                parameters.Add("@str_Opcion", "GetMail", DbType.String, ParameterDirection.Input);
                parameters.Add("@DealerID", DealerID, DbType.Int32, ParameterDirection.Input);

                string storedProcedure = SpNamesDB.GET_CATALOG;
                return await ExecuteQueryAsync<SelectDTO>(storedProcedure, parameters);
            }
            catch (Exception ex)
            {
                var parametros = new
                {
                    DealerID = DealerID
                };
                _errorManager.LogError(ex, "CatalogRepository.GetBranch", parametros);
                throw;
            }
        }
    }
}
