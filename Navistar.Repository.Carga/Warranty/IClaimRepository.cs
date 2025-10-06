using System.Collections.Generic;
using System.Threading.Tasks;
using log4net.Filter;
using Navistar.Model.common.DTO.Catalog;
using Navistar.Model.common.DTO.Warranty;
using Navistar.Model.Response;
using Navistar.Model.Response.Warranty;

namespace Navistar.Repository.Carga.Warranty
{
    public interface IClaimRepository
    {
        Task<IEnumerable<ClaimDto>> getClaimsToApprove(int dealerID, int branchID, int estatusID, int yearID, int semanaID, string wcIDs, string userID);
        Task<IEnumerable<ClaimDto>> getInformedClaims(int dealerID, int branchID, int estatusID, int yearID, int semanaID, string wcIDs, string userID);
        Task<IEnumerable<ClaimDto>> getClaimsToReport(int dealerID, int branchID, int estatusID, int yearID, int semanaID, string wcIDs, string userID);
        Task<IEnumerable<ClaimDto>> getClaims(int DealerID, int BranchID, int EstatusID, int SemanaID, int WcID, string UserID, string Screen);
        Task<ExecutionResponse> ApproveReject(int ID, int EstatusID, string UserID, int Motivo, string Descripcion);
        Task<ExecutionResponse> ApproveRejectReconcile(int ID, string UserID, int Invoice);
        Task<ExecutionResponse> ApproveRejectManualReconcile(int IDFact, string IDRec);
        Task<IEnumerable<ClaimInvoiceDto>> getMatchOneToOne();
        Task<ExecutionResponse> ReportClaimInvoice(ReportClaimInvoiceDto item, int processType, string UserID, int recordCount, int isStart, int isEnd);
        Task<ExecutionResponse> ReportClaimInvoice(ReportClaimInvoiceDto item, int processType, string UserID);
        Task<FileProcessDto> getFileProcess(string fileName);
        Task<IEnumerable<ClaimDto>> getClaimsInformadosHoy(string UserID);

        Task<IEnumerable<WarrantyCodeDto>> GetWarrantyCodes();

        Task<ExecutionResponse> UpdateAccountWarrantyCode(int id, string account, string userID);
        Task<IEnumerable<ReconcileClaimDto>> getReconcileClaims(int Tipo);
        Task<IEnumerable<HeaderClaimDto>> getHeaderClaims();
        Task<IEnumerable<ReconcileClaimDto>> getDetClaims();
        Task<ReconcileDto> GetReconcileDataAsync();

        Task<ExecutionResponse> ApproveReconcile(int ID, string UserID);
        Task<ExecutionResponse> ApproveCertifyAccount(int ID, string UserID);
        Task<ReconcileDto> GetReconcileDataAsyncfilt(int DealerID, int BranchID, int EstatusID, int Year, int SemanaID, int WcID);

        Task<ReconcileDto> GetCertifyClaims(int DealerID, int BranchID, int EstatusID, int Year, int SemanaID, int WcID);
        Task<NoReconcileClaimsDto> GetNoReconcileClaims();

        Task<IEnumerable<ReclamosNoCondto>> GetNoReconcileClaims(int DealerID, int Year, int WC, int Week);
        Task<IEnumerable<FacturasNoCondto>> GetNoReconcileFac(int DealerID, int Year);

        Task<IEnumerable<ClaimInvoiceDto>> GetReconcileApproved();
        Task<IEnumerable<ClaimTrafficLightDto>> GetClaimTrafficLight();

        Task<IEnumerable<LayoutDto>> GetLayout();
        Task<ExecutionResponse> UpdateFileReconciliation(int id, string userId, string file);
        Task<IEnumerable<NotificationsDto>> GetNotifications(int cd_Notifications, int cd_Periodicity, int cd_Dealer);
        Task<ExecutionResponse> InsrtNotification(int NotificationID, string UserCreates, int Dealer, string UserID);
        Task<ExecutionResponse> UpdateNotificarion(int id);

        Task<ExecutionResponse> ActualizaNotificaciones(int NotificationSettingsID, int NotificationID, int Dealer, string UserID);
        Task<IEnumerable<NotificationUpdateDto>> GetNotificacionesByID(int NotificationSettingsID);
        Task<ExecutionResponse> ApproveClaimByAdmin(int id, int estatusID, string userID, int reasonID, string comentario);

        Task<IEnumerable<ClaimDto>> getClaimsToConvert(int dealerID, int branchID, int estatusID, int yearID, int semanaID, string userID);

        Task<ExecutionResponse> ConvertUSDToMXN(int id, string UserID, double tipoCambio, string fuente);

        Task<IEnumerable<ConvertedClaimDto>> getConvertedClaims(int dealerID, int branchID, int estatusID, int yearID, int semanaID, string userID);

        Task<NotificacionLayoutDto> getNotificacionLayout();
    }
}
