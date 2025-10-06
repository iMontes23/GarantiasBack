using System.Collections.Generic;
using System.Threading.Tasks;
using log4net;
using Navistar.Business.Core.Catalog;
using Navistar.Model.common.DTO.Catalog;
using Navistar.Model.Response.Warranty;
using Navistar.Repository.Carga.Catalog;
using Navistar.Utils.Core;

namespace Navistar.Business.CoreImp.Catalog
{
    public class CatalogBusinessImp : ICatalogBusiness
    {

        private readonly ICatalogRepository _catalogRepository;
        private ILog _log;

        public CatalogBusinessImp(ICatalogRepository catalogRepository)
        {
            this._catalogRepository = catalogRepository;
            _log = new Navistar.Utils.Logger.Logger().GetLog();
        }

        public async Task<IEnumerable<SelectDTO>> GetDealers(string UserID)
        {
            return await _catalogRepository.GetDealers(UserID);
        }

        public async Task<IEnumerable<SelectDTO>> GetBranch(int DealerID)
        {
            return await _catalogRepository.GetBranch(DealerID);
        }

        public async Task<IEnumerable<SelectDTO>> GetYears()
        {
            return await _catalogRepository.GetYears();
        }

        public async Task<IEnumerable<SelectDTO>> GetWeeksByYear(int year)
        {
            return await _catalogRepository.GetWeeksByYear(year);
        }
        public async Task<IEnumerable<SelectDTO>> GetWeeks()
        {
            return await _catalogRepository.GetWeeks();
        }
        public  async Task<IEnumerable<SelectDTO>> GetStatus()
        {
            return await _catalogRepository.GetStatus();
        }
        
        public  async Task<IEnumerable<SelectDTO>> GetStatusWarranty()
        {
            return await _catalogRepository.GetStatusWarranty();
        }
        
        public  async Task<IEnumerable<SelectDTO>> GetStatusAdmin()
        {
            return await _catalogRepository.GetStatusAdmin();
        }

        public async Task<IEnumerable<SelectDTO>> GetWcs()
        {
            return await _catalogRepository.GetWcs();
        }

        public async Task<IEnumerable<SelectDTO>> GetReasons()
        {
            return await _catalogRepository.GetReasons();
        }

        public async Task<IEnumerable<SelectDTO>> GetStatusReconcile()
        {
            return await _catalogRepository.GetStatusReconcile();
        }
        
        public async Task<IEnumerable<SelectDTO>> GetStatusCertifyAccount()
        {
            return await _catalogRepository.GetStatusCertifyAccount();
        }

        public async Task<IEnumerable<SelectDTO>> GetStatusOfReportedClaims()
        {
            return await _catalogRepository.GetStatusOfReportedClaims();    
        }

        public async Task<IEnumerable<SelectDTO>> GetDealersUnReconciledClaims(string UserID)
        {
            return await _catalogRepository.GetDealersUnReconciledClaims(UserID);
        }
        public async Task<IEnumerable<SelectDTO>> GetNotifications()
        {
            return await _catalogRepository.GetNotifications();
        }

        public async Task<IEnumerable<SelectDTO>> GetPeriodicity()
        {
            return await _catalogRepository.GetPeriodicity();
        }
        public async Task<IEnumerable<SelectDTO>> GetMail(int DealerID)
        {
            return await _catalogRepository.GetMail(DealerID);
        }
        public async Task<IEnumerable<SelectDTO>> GetReasonApproval()
        {
            return await _catalogRepository.GetReasonApproval();
        }
    }
}
