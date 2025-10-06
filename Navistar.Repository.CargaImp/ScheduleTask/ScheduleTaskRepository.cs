using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Dapper;
using DocumentFormat.OpenXml.Spreadsheet;
using log4net;
using Navistar.DataContext;
using Navistar.Model.Response.Warranty;
using Navistar.Repository.Carga.ScheduleTask;
using Navistar.Utils.Core;

namespace Navistar.Repository.CargaImp.ScheduleTask
{
    public class ScheduleTaskRepository : BaseRepository, IScheduleTaskRepository
    {
        private DBDatamartImp _dbConnection;
        private ILog _log;
        private readonly ErrorManager _errorManager;

        public ScheduleTaskRepository(DBDatamartImp dbConnection) : base(dbConnection, new Navistar.Utils.Logger.Logger().GetLog())
        {
            _dbConnection = dbConnection;
            _log = new Navistar.Utils.Logger.Logger().GetLog();
            _errorManager = new ErrorManager(_log);
        }

        public async Task executeAutomaticReconciliation()
        {
            try
            {
                _errorManager.LogInfo("Inicio de conciliacion de reclamos");
                await ExecuteNonQueryWithTimeOutAsync("jobs.spp_AutomaticRecon", null, 600);
                _errorManager.LogInfo("Fin de conciliacion de reclamos");
            }
            catch (Exception ex)
            {
                _errorManager.LogError(ex, "ScheduleTaskRepository.executeAutomaticReconciliation", null);
                throw;
            }
        }

        public async Task executeExtractClaims()
        {
            try
            {
                _errorManager.LogInfo("Inicio de insercion de reclamos");
                await ExecuteNonQueryWithTimeOutAsync("jobs.spp_ReclamosGarantias", null, 600);
                _errorManager.LogInfo("Fin de insercion de reclamos");
            }
            catch (Exception ex)
            {
                _errorManager.LogError(ex, "ScheduleTaskRepository.executeExtractClaims", null);
                throw;
            }
        }

        public async Task executeExtractInvoices()
        {
            try
            {
                _errorManager.LogInfo("Inicio de insercion de facturas");
                await ExecuteNonQueryWithTimeOutAsync("jobs.spp_Factura", null, 600);
                _errorManager.LogInfo("Fin de insercion de facturas");
            }
            catch (Exception ex)
            {
                _errorManager.LogError(ex, "ScheduleTaskRepository.executeExtractInvoices", null);
                throw;
            }
        }

        public async Task executeNotification()
        {
            try
            {
                _errorManager.LogInfo("Inicio de deteccion de acciones para notificaciones");
                await ExecuteNonQueryWithTimeOutAsync("SP_EjecutarNotificaciones", null, 600);
                _errorManager.LogInfo("Fin de deteccion");
            }
            catch (Exception ex)
            {
                _errorManager.LogError(ex, "ScheduleTaskRepository.executeNotification", null);
                throw;
            }
        }

        public async Task<IEnumerable<NotificationMailDto>> executeExtractNotification()
        {
            try
            {
                DynamicParameters parameters = new DynamicParameters();
                _errorManager.LogInfo("Inicio de consulta para notificaciones a enviar");
                IEnumerable<NotificationMailDto> result = await ExecuteQueryAsync<NotificationMailDto>("jobs.spp_Notificaciones", parameters);
                _errorManager.LogInfo("Fin de consulta");
                return result;
            }
            catch (Exception ex)
            {
                _errorManager.LogError(ex, "ScheduleTaskRepository.executeExtractNotification", null);
                throw;
            }
        }

        public async Task executeCloseNotification(int ID)
        {
            try
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@cd_LogNotiifcation", ID, DbType.Int32, ParameterDirection.Input);
                _errorManager.LogInfo("Inicio de modificacion de estatus de notificaciones");
                await ExecuteNonQueryWithTimeOutAsync("jobs.spu_Notificaciones", parameters, 600);
                _errorManager.LogInfo("Fin de modificacion");
            }
            catch (Exception ex)
            {
                _errorManager.LogError(ex, "ScheduleTaskRepository.executeCloseNotification", null);
                throw;
            }
        }
    }
}
