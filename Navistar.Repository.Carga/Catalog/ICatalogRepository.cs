using System.Collections.Generic;
using System.Threading.Tasks;
using Navistar.Model.common.DTO.Catalog;

namespace Navistar.Repository.Carga.Catalog
{
    public interface ICatalogRepository
    {
        Task<IEnumerable<SelectDTO>> GetDealers(string UserID);
        Task<IEnumerable<SelectDTO>> GetBranch(int DealerID);
        Task<IEnumerable<SelectDTO>> GetYears();
        Task<IEnumerable<SelectDTO>> GetWeeksByYear(int year);
        Task<IEnumerable<SelectDTO>> GetWeeks();
        Task<IEnumerable<SelectDTO>> GetStatus();
        Task<IEnumerable<SelectDTO>> GetStatusWarranty();
        Task<IEnumerable<SelectDTO>> GetStatusAdmin();
        Task<IEnumerable<SelectDTO>> GetWcs();
        Task<IEnumerable<SelectDTO>> GetReasons();
        Task<IEnumerable<SelectDTO>> GetStatusReconcile();
        Task<IEnumerable<SelectDTO>> GetStatusCertifyAccount();

        Task<IEnumerable<SelectDTO>> GetStatusOfReportedClaims();
        Task<IEnumerable<SelectDTO>> GetDealersUnReconciledClaims(string UserID);
        Task<IEnumerable<SelectDTO>> GetNotifications();
        Task<IEnumerable<SelectDTO>> GetPeriodicity();
        Task<IEnumerable<SelectDTO>> GetMail(int DealerID);

        Task<IEnumerable<SelectDTO>> GetReasonApproval();

    }
}
