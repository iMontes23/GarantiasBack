using System.Collections.Generic;
using Navistar.Model.common.DTO.Catalog;
using System.Threading.Tasks;
using Navistar.Model.Response.Warranty;

namespace Navistar.Business.Core.Catalog
{
    public interface ICatalogBusiness
    {
        Task<IEnumerable<SelectDTO>> GetDealers(string UserID);

        Task<IEnumerable<SelectDTO>> GetBranch(int DealerID);
        Task<IEnumerable<SelectDTO>> GetYears();
        Task<IEnumerable<SelectDTO>> GetWeeks();
        Task<IEnumerable<SelectDTO>> GetWeeksByYear(int year);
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
