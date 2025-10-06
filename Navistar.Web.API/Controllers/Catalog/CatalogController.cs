using log4net;
using Microsoft.AspNetCore.Cors;
using System.Threading.Tasks;
using System;
using Microsoft.AspNetCore.Mvc;
using Navistar.Utils.Core;
using Navistar.Web.API.Providers;
using Navistar.Business.Core.Catalog;
using Microsoft.AspNetCore.Http.Features;

namespace Navistar.Web.API.Controllers.Catalog
{
    [Produces(Constants.CONFIG_PRODUCES)]
    [Route(UrlConstants.API_CATALOG)]
    public class CatalogController : Controller
    {
        private readonly ISecurity profile;
        private readonly ICatalogBusiness _catalogBusiness;
        private ILog _log;
        private readonly ErrorManager _errorManager;

        public CatalogController(ISecurity security, ICatalogBusiness catalogBusiness)
        {
            this.profile = security;
            this._catalogBusiness = catalogBusiness;
            _log = new Navistar.Utils.Logger.Logger().GetLog();
            _errorManager = new ErrorManager(_log);
        }


        [EnableCors(Constants.CONFIG_CORS_POLICY)]
        [HttpGet(UrlConstants.GET_DEALERS)]
        public async Task<IActionResult> GetDealers()
        {
            
            try
            {
                IServerVariablesFeature serverVars = HttpContext.Features.Get<IServerVariablesFeature>();
                profile.SetCredentials(serverVars);
                string userID = profile.GetUser();
                var accessList = await this._catalogBusiness.GetDealers(userID);
                return Ok(accessList);
            }
            catch (UnauthorizedAccessException exception)
            {
                _errorManager.LogError(exception, "CatalogController.GetDealers");
                return Unauthorized();
            }
        }

        [EnableCors(Constants.CONFIG_CORS_POLICY)]
        [HttpGet(UrlConstants.GET_BRANCH)]
        public async Task<IActionResult> GetBranch(int DealerID)
        {

            try
            {
                var accessList = await this._catalogBusiness.GetBranch(DealerID);
                return Ok(accessList);
            }
            catch (UnauthorizedAccessException exception)
            {
                var parametros = new
                {
                    DealerID = DealerID
                };
                _errorManager.LogError(exception, "CatalogController.GetBranch", parametros);
                return Unauthorized();
            }
        }


        [EnableCors(Constants.CONFIG_CORS_POLICY)]
        [HttpGet(UrlConstants.GET_YEARS)]
        public async Task<IActionResult> GetYears()
        {

            try
            {
                var accessList = await this._catalogBusiness.GetYears();
                return Ok(accessList);
            }
            catch (UnauthorizedAccessException exception)
            {
                _errorManager.LogError(exception, "CatalogController.GetYears");
                return Unauthorized();
            }
        }

        [EnableCors(Constants.CONFIG_CORS_POLICY)]
        [HttpGet(UrlConstants.GET_WEEKS)]
        public async Task<IActionResult> GetWeeks()
        {

            try
            {
                var accessList = await this._catalogBusiness.GetWeeks();
                return Ok(accessList);
            }
            catch (UnauthorizedAccessException exception)
            {
                _errorManager.LogError(exception, "CatalogController.GetWeeks");
                return Unauthorized();
            }
        }

        [EnableCors(Constants.CONFIG_CORS_POLICY)]
        [HttpGet(UrlConstants.GET_WEEKS_BY_YEAR)]
        public async Task<IActionResult> GetWeeksByYear(int year)
        {

            try
            {
                var accessList = await this._catalogBusiness.GetWeeksByYear(year);
                return Ok(accessList);
            }
            catch (UnauthorizedAccessException exception)
            {
                _errorManager.LogError(exception, "CatalogController.GetWeeks");
                return Unauthorized();
            }
        }

        [EnableCors(Constants.CONFIG_CORS_POLICY)]
        [HttpGet(UrlConstants.GET_STATUS)]
        public async Task<IActionResult> GetStatus()
        {

            try
            {
                var accessList = await this._catalogBusiness.GetStatus();
                return Ok(accessList);
            }
            catch (UnauthorizedAccessException exception)
            {
                _errorManager.LogError(exception, "CatalogController.GetStatus");
                return Unauthorized();
            }
        }

        [EnableCors(Constants.CONFIG_CORS_POLICY)]
        [HttpGet(UrlConstants.GET_STATUSWARRANTY)]
        public async Task<IActionResult> GetStatusWarranty()
        {

            try
            {
                var accessList = await this._catalogBusiness.GetStatusWarranty();
                return Ok(accessList);
            }
            catch (UnauthorizedAccessException exception)
            {
                _errorManager.LogError(exception, "CatalogController.GetStatusWarranty");
                return Unauthorized();
            }
        }
        
        [EnableCors(Constants.CONFIG_CORS_POLICY)]
        [HttpGet(UrlConstants.GET_STATUSWARRANTYADMIN)]
        public async Task<IActionResult> GetStatusAdmin()
        {

            try
            {
                var accessList = await this._catalogBusiness.GetStatusAdmin();
                return Ok(accessList);
            }
            catch (UnauthorizedAccessException exception)
            {
                _errorManager.LogError(exception, "CatalogController.GetStatusWarranty");
                return Unauthorized();
            }
        }

        [EnableCors(Constants.CONFIG_CORS_POLICY)]
        [HttpGet(UrlConstants.GET_WCS)]
        public async Task<IActionResult> GetWcs()
        {

            try
            {
                var accessList = await this._catalogBusiness.GetWcs();
                return Ok(accessList);
            }
            catch (UnauthorizedAccessException exception)
            {
                _errorManager.LogError(exception, "CatalogController.GetWcs");
                return Unauthorized();
            }
        }

        [EnableCors(Constants.CONFIG_CORS_POLICY)]
        [HttpGet(UrlConstants.GET_REASONS)]
        public async Task<IActionResult> GetReasons()
        {

            try
            {
                var accessList = await this._catalogBusiness.GetReasons();
                return Ok(accessList);
            }
            catch (UnauthorizedAccessException exception)
            {
                _errorManager.LogError(exception, "CatalogController.GetReason");
                return Unauthorized();
            }
        }

        [EnableCors(Constants.CONFIG_CORS_POLICY)]
        [HttpGet(UrlConstants.GET_STATUS_RECONCILE)]
        public async Task<IActionResult> GetStatusReconcile()
        {

            try
            {
                var accessList = await this._catalogBusiness.GetStatusReconcile();
                return Ok(accessList);
            }
            catch (UnauthorizedAccessException exception)
            {
                _errorManager.LogError(exception, "CatalogController.GetStatusReconcile");
                return Unauthorized();
            }
        }

        [EnableCors(Constants.CONFIG_CORS_POLICY)]
        [HttpGet(UrlConstants.GET_STATUS_Certify)]
        public async Task<IActionResult> GetStatusCertifyAccount()
        {

            try
            {
                var accessList = await this._catalogBusiness.GetStatusCertifyAccount();
                return Ok(accessList);
            }
            catch (UnauthorizedAccessException exception)
            {
                _errorManager.LogError(exception, "CatalogController.GetStatusCertifyAccount");
                return Unauthorized();
            }
        }

        [EnableCors(Constants.CONFIG_CORS_POLICY)]
        [HttpGet(UrlConstants.GET_STATUS_OF_REPORTED_CLAIM)]
        public async Task<IActionResult> GetStatusOfReportedClaims()
        {
            try
            {
                var accessList = await this._catalogBusiness.GetStatusOfReportedClaims();
                return Ok(accessList);
            }
            catch (UnauthorizedAccessException exception)
            {
                _errorManager.LogError(exception, "CatalogController.GetStatusOfReportedClaims");
                return Unauthorized();
            }
        }

        [EnableCors(Constants.CONFIG_CORS_POLICY)]
        [HttpGet(UrlConstants.GET_DEALERS_UNRECONCILED_CLAIMS)]
        public async Task<IActionResult> GetDealersUnReconciledClaims()
        {

            try
            {
                IServerVariablesFeature serverVars = HttpContext.Features.Get<IServerVariablesFeature>();
                profile.SetCredentials(serverVars);
                string userID = profile.GetUser();
                var accessList = await this._catalogBusiness.GetDealersUnReconciledClaims(userID);
                return Ok(accessList);
            }
            catch (UnauthorizedAccessException exception)
            {
                _errorManager.LogError(exception, "CatalogController.GetDealersUnReconciledClaims");
                return Unauthorized();
            }
        }

        [EnableCors(Constants.CONFIG_CORS_POLICY)]
        [HttpGet(UrlConstants.GET_NOTIFICATIONS)]
        public async Task<IActionResult> GetNotifications()
        {

            try
            {
            var accessList = await this._catalogBusiness.GetNotifications();
                 return Ok(accessList);
            }
            catch (UnauthorizedAccessException exception)
            {
                    _errorManager.LogError(exception, "CatalogController.GetNotifications");
                return Unauthorized();
            }
        }

        [EnableCors(Constants.CONFIG_CORS_POLICY)]
        [HttpGet(UrlConstants.GET_PERIODICITY)]
        public async Task<IActionResult> GetPeriodicity()
        {

            try
            {
                var accessList = await this._catalogBusiness.GetPeriodicity();
                return Ok(accessList);
            }
            catch (UnauthorizedAccessException exception)
            {
                _errorManager.LogError(exception, "CatalogController.GetPeriodicity");
                return Unauthorized();
            }
        }

        [EnableCors(Constants.CONFIG_CORS_POLICY)]
        [HttpGet(UrlConstants.GET_MAIL)]
        public async Task<IActionResult> GetMail(int DealerID)
        {
            try
            {
                var accessList = await this._catalogBusiness.GetMail(DealerID);
                return Ok(accessList);
            }
            catch (UnauthorizedAccessException exception)
            {
                var parametros = new
                {
                    DealerID = DealerID
                };
                _errorManager.LogError(exception, "CatalogController.GetMail", parametros);
                return Unauthorized();
            }
        }

        [HttpGet("GetReasonApproval")]
        public async Task<IActionResult> GetReasonApproval()
        {

            try
            {
            var accessList = await this._catalogBusiness.GetReasonApproval();
                 return Ok(accessList);
            }
            catch (UnauthorizedAccessException exception)
            {
                _errorManager.LogError(exception, "CatalogController.GetReasonApproval");
                return Unauthorized();
            }
        }
    }
}
