using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using log4net;
using Navistar.Business.Core.Warranty;
using Navistar.Model.common.DTO.Catalog;
using Navistar.Model.common.DTO.Warranty;
using Navistar.Model.Response;
using Navistar.Model.Response.Warranty;
using Navistar.Repository.Carga.Warranty;
using Navistar.Utils.Core;

namespace Navistar.Business.CoreImp.Warranty
{
    public class ClaimBusinessImp : IClaimBusiness
    {
        private readonly IClaimRepository _claimRepository;
        private ILog _log;
        private readonly ErrorManager _errorManager;

        public ClaimBusinessImp(IClaimRepository claimRepository)
        {
            this._claimRepository = claimRepository;
            _log = new Navistar.Utils.Logger.Logger().GetLog();
            _errorManager = new ErrorManager(_log);
        }
        public async Task<IEnumerable<ClaimDto>> getClaimsToApprove(int dealerID, int branchID, int estatusID, int yearID, int semanaID, string wcIDs, string userID)
        {
            return await _claimRepository.getClaimsToApprove(dealerID, branchID, estatusID, yearID, semanaID, wcIDs, userID);
        }

        public async Task<IEnumerable<ClaimDto>> getInformedClaims(int dealerID, int branchID, int estatusID, int yearID, int semanaID, string wcIDs, string userID)
        {
            return await _claimRepository.getInformedClaims(dealerID, branchID, estatusID, yearID, semanaID, wcIDs, userID) ;
        }

        public async Task<IEnumerable<ClaimDto>> getClaimsToReport(int dealerID, int branchID, int estatusID, int yearID, int semanaID, string wcIDs, string userID)
        {
            return await _claimRepository.getClaimsToReport(dealerID, branchID, estatusID, yearID, semanaID, wcIDs, userID ) ;
        }
        public async Task<IEnumerable<ClaimDto>> getClaims(int DealerID, int BranchID, int EstatusID, int SemanaID, int WcID, string UserID, string Screen)
        {
            return await _claimRepository.getClaims(DealerID, BranchID, EstatusID, SemanaID, WcID, UserID, Screen);
        }

        public async Task<ExecutionResponse> ApproveReject(int ID, int EstatusID, string UserID, int Motivo, string Descripcion)
        {
            return await _claimRepository.ApproveReject(ID, EstatusID, UserID, Motivo, Descripcion);
        }

        public async Task<ExecutionResponse> ApproveRejectReconcile(int ID, string UserID, int Invoice)
        {
            return await _claimRepository.ApproveRejectReconcile(ID, UserID, Invoice);
        }
        
        public async Task<ExecutionResponse> ApproveRejectManualReconcile(int IDFact, string IDRec)
        {
            return await _claimRepository.ApproveRejectManualReconcile(IDFact, IDRec);
        }

        public async Task<IEnumerable<ClaimInvoiceDto>> getMatchOneToOne()
        {
            return await _claimRepository.getMatchOneToOne();
        }

        public async Task<ExecutionResponse> ReportClaimInvoice(ReportClaimInvoiceDto item, int processType, string UserID, int recordCount, int isStart, int isEnd)
        {
            ExecutionResponse response = new ExecutionResponse();
            try
            {
                response = await _claimRepository.ReportClaimInvoice(item, processType, UserID, recordCount, isStart, isEnd);
            }
            catch (Exception ex)
            {
                var parametros = new
                {
                    processType = processType,
                    UserID = UserID,
                    recordCount = recordCount,
                    isStart = isStart,
                    isEnd = isEnd
                };
                _errorManager.LogError(ex, "ClaimBusinessImp.ReportClaimInvoice", parametros);
                response.Success = false;
            }
            finally
            {
            }
            return response;
        }
        public async Task<ExecutionResponse> ReportClaimInvoice(ReportClaimInvoiceDto item, int processType, string UserID)
        {
            ExecutionResponse response = new ExecutionResponse();
            try
            {
                response = await _claimRepository.ReportClaimInvoice(item, processType, UserID);
            }
            catch (Exception ex)
            {
                var parametros = new
                {
                    processType = processType,
                    UserID = UserID
                };
                _errorManager.LogError(ex, "ClaimBusinessImp.ReportClaimInvoice", parametros);
                response.Success = false;
            }
            finally
            {
            }
            return response;
        }
        public async Task<FileProcessDto> getFileProcess(string fileName)
        {
            return await _claimRepository.getFileProcess(fileName);
        }

        public async Task<IEnumerable<ClaimDto>> getClaimsInformadosHoy(string UserID)
        {
            return await _claimRepository.getClaimsInformadosHoy(UserID);
        }

        public async Task<IEnumerable<WarrantyCodeDto>> GetWarrantyCodes()
        {
            return await _claimRepository.GetWarrantyCodes();
        }
        public async Task<ExecutionResponse> UpdateAccountWarrantyCode(int id, string account, string userID)
        {
            ExecutionResponse response = new ExecutionResponse();
            try
            {
                return await _claimRepository.UpdateAccountWarrantyCode(id, account, userID);
            }
            catch (Exception ex)
            {
                var parametros = new
                {
                    id = id,
                    account = account,
                    userID = userID
                };
                _errorManager.LogError(ex, "ClaimBusinessImp.UpdateAccountWarrantyCode", parametros);
                response.Success = false;
            }
            return response;


        }

        public async Task<IEnumerable<ReconcileClaimDto>> getReconcileClaims(int Tipo)
        {
            return await _claimRepository.getReconcileClaims(Tipo);
        }
        
        public async Task<IEnumerable<HeaderClaimDto>> getHeaderClaims()
        {
            return await _claimRepository.getHeaderClaims();
        }
        
        public async Task<IEnumerable<ReconcileClaimDto>> getDetClaims()
        {
            return await _claimRepository.getDetClaims();
        }
        
        public async Task<ReconcileDto> GetReconcileDataAsync()
        {
            return await _claimRepository.GetReconcileDataAsync();
        }


        public async Task<ExecutionResponse> ApproveReconcile(int ID, string UserID)
        {
            return await _claimRepository.ApproveReconcile(ID, UserID);
        }
        
        public async Task<ExecutionResponse> ApproveCertifyAccount(int ID, string UserID)
        {
            return await _claimRepository.ApproveCertifyAccount(ID, UserID);
        }
        public async Task<ReconcileDto> GetReconcileDataAsyncfilt(int DealerID, int BranchID, int EstatusID, int Year, int SemanaID, int WcID)
        {
            return await _claimRepository.GetReconcileDataAsyncfilt(DealerID, BranchID, EstatusID, Year, SemanaID, WcID);
        }
        public async Task<ReconcileDto> GetCertifyClaims(int DealerID, int BranchID, int EstatusID, int Year, int SemanaID, int WcID)
        {
            return await _claimRepository.GetCertifyClaims(DealerID, BranchID, EstatusID, Year, SemanaID, WcID);
        }
        public async Task<IEnumerable<ReclamosNoCondto>> GetNoReconcileClaims(int DealerID, int Year, int WC, int Week)
        {
            return await _claimRepository.GetNoReconcileClaims(DealerID, Year, WC, Week);
        }
        public async Task<IEnumerable<FacturasNoCondto>> GetNoReconcileFac(int DealerID, int Year)
        {
            return await _claimRepository.GetNoReconcileFac(DealerID, Year);
        }

        public async Task<NoReconcileClaimsDto> GetNoReconcileClaims()
        {
            return await _claimRepository.GetNoReconcileClaims();
        }
        public async Task<IEnumerable<ClaimInvoiceDto>> GetReconcileApproved()
        {
            return await _claimRepository.GetReconcileApproved();
        }

        public async Task<IEnumerable<ClaimTrafficLightDto>> GetClaimTrafficLight()
        {
            return await _claimRepository.GetClaimTrafficLight();
        }

        public async Task<IEnumerable<LayoutDto>> GetLayout()
        {
            return await _claimRepository.GetLayout();
        }

        public async Task<ExecutionResponse> UpdateFileReconciliation(int id, string userId, string file)
        {
            return await _claimRepository.UpdateFileReconciliation(id, userId, file);
        }
        public async Task<IEnumerable<NotificationsDto>> GetNotifications(int cd_Notifications, int cd_Periodicity, int cd_Dealer)
        {
            return await _claimRepository.GetNotifications(cd_Notifications, cd_Periodicity, cd_Dealer);
        }
        public async Task<ExecutionResponse> InsrtNotification(int NotificationID, string UserCreates, int Dealer, string UserID)
        {
            return await _claimRepository.InsrtNotification(NotificationID, UserCreates, Dealer, UserID);
        }
        public async Task<ExecutionResponse> UpdateNotificarion(int id)
        {
            return await _claimRepository.UpdateNotificarion(id);
        }
        public async Task<ExecutionResponse> ActualizaNotificaciones(int NotificationSettingsID, int NotificationID, int Dealer, string UserID)
        {
            return await _claimRepository.ActualizaNotificaciones(NotificationSettingsID, NotificationID, Dealer, UserID);
        }
        
        public async Task<IEnumerable<NotificationUpdateDto>> GetNotificacionesByID(int NotificationSettingsID)
        {
            return await _claimRepository.GetNotificacionesByID(NotificationSettingsID);
        }
        public async Task<ExecutionResponse> ApproveClaimByAdmin(int id, int estatusID, string userID, int reasonID, string comentario)
        {
            return await _claimRepository.ApproveClaimByAdmin(id, estatusID, userID, reasonID, comentario);
        }

        public async Task<IEnumerable<ClaimDto>> getClaimsToConvert(int dealerID, int branchID, int estatusID, int yearID, int semanaID, string userID)
        {
            return await _claimRepository.getClaimsToConvert(dealerID, branchID, estatusID, yearID, semanaID, userID);
        }

        public async Task<ExecutionResponse> ConvertUSDToMXN(int id, string userID, double tipoCambio, string fuente)
        {
            return await _claimRepository.ConvertUSDToMXN(id, userID, tipoCambio, fuente);
        }

        public async Task<IEnumerable<ConvertedClaimDto>> getConvertedClaims(int dealerID, int branchID, int estatusID, int yearID, int semanaID, string userID)
        {
            return await _claimRepository.getConvertedClaims(dealerID, branchID, estatusID, yearID, semanaID, userID );
        }

        public async Task<NotificacionLayoutDto> getNotificacionLayout()
        {
            return await _claimRepository.getNotificacionLayout();
        }
    }
}
