using System.Threading.Tasks;
using System;
using log4net;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;
using Navistar.Business.Core.Warranty;
using Navistar.Utils.Core;
using Navistar.Web.API.Providers;
using Navistar.Model.Response;

namespace Navistar.Web.API.Controllers
{
    [Produces(Constants.CONFIG_PRODUCES)]
    [Route(UrlConstants.API_CLAIMS)]
    public class ClaimsController : Controller
    {
        private readonly ISecurity profile;
        private readonly IClaimBusiness _claimBusiness;
        private ILog _log;
        private readonly ErrorManager _errorManager;
        private readonly EmailNotificacion _emailNotificacion;

        public ClaimsController(ISecurity security, IClaimBusiness claimBusiness, EmailNotificacion _email)
        {
            this._emailNotificacion = _email;
            this.profile = security;
            this._claimBusiness = claimBusiness;
            _log = new Navistar.Utils.Logger.Logger().GetLog();
            _errorManager = new ErrorManager(_log);
        }

        [EnableCors(Constants.CONFIG_CORS_POLICY)]
        [HttpGet(UrlConstants.GET_CLAIMS_TO_APPROVE)]
        public async Task<IActionResult> GetClaimsToApprove(int dealerID, int branchID, int estatusID, int yearID, int semanaID, string wcIDs)
        {
            string userID = "";
            try
            {
                IServerVariablesFeature serverVars = HttpContext.Features.Get<IServerVariablesFeature>();
                profile.SetCredentials(serverVars);
                userID = profile.GetUser();
                var result = await _claimBusiness.getClaimsToApprove(dealerID, branchID, estatusID, yearID, semanaID, wcIDs, userID);

                return Ok(result);
            }
            catch (UnauthorizedAccessException exception)
            {
                var parametros = new
                {
                    DealerID = dealerID,
                    BranchID = branchID,
                    EstatusID = estatusID,
                    YearID = yearID,
                    SemanaID = semanaID,
                    WcID = wcIDs,
                    UserID = userID
                };
                _errorManager.LogError(exception, "ClaimsController.GetClaimsToApprove", parametros);
                return Unauthorized();
            }
        }

        [EnableCors(Constants.CONFIG_CORS_POLICY)]
        [HttpGet(UrlConstants.GET_INFORMED_CLAIMS)]
        public async Task<IActionResult> GetInformedClaims(int dealerID, int branchID, int estatusID, int yearID, int semanaID, string wcIDs)
        {
            string userID = "";
            try
            {
                IServerVariablesFeature serverVars = HttpContext.Features.Get<IServerVariablesFeature>();
                profile.SetCredentials(serverVars);
                userID = profile.GetUser();
                var result = await _claimBusiness.getInformedClaims(dealerID, branchID, estatusID, yearID, semanaID, wcIDs, userID);

                return Ok(result);
            }
            catch (UnauthorizedAccessException exception)
            {
                var parametros = new
                {
                    DealerID = dealerID,
                    BranchID = branchID,
                    EstatusID = estatusID,
                    YearID = yearID,
                    SemanaID = semanaID,
                    WcID = wcIDs,
                    UserID = userID
                };
                _errorManager.LogError(exception, "ClaimsController.GetInformedClaims", parametros);
                return Unauthorized();
            }

        }

        [EnableCors(Constants.CONFIG_CORS_POLICY)]
        [HttpGet(UrlConstants.GET_CLAIMS_TO_REPORT)]
        public async Task<IActionResult> GetClaimsToReport(int dealerID, int branchID, int estatusID, int yearID, int semanaID, string wcIDs)
        {
            string userID = "";
            try
            {
                IServerVariablesFeature serverVars = HttpContext.Features.Get<IServerVariablesFeature>();
                profile.SetCredentials(serverVars);
                userID = profile.GetUser();
                var result = await _claimBusiness.getClaimsToReport(dealerID, branchID, estatusID, yearID, semanaID, wcIDs, userID);

                return Ok(result);
            }
            catch (UnauthorizedAccessException exception)
            {
                var parametros = new
                {
                    DealerID = dealerID,
                    BranchID = branchID,
                    EstatusID = estatusID,
                    YearID = yearID,
                    SemanaID = semanaID,
                    WcID = wcIDs,
                    UserID = userID
                };
                _errorManager.LogError(exception, "ClaimsController.GetClaimsToReport", parametros);
                return Unauthorized();
            }

        }

        [EnableCors(Constants.CONFIG_CORS_POLICY)]
        [HttpGet(UrlConstants.SET_APPROVE_CLAIM_BY_ADMIN)]
        public async Task<IActionResult> ApproveClaimByAdmin(int id, int estatusID, int reasonID, string comentario)
        {
            ExecutionResponse response = new ExecutionResponse();
            try
            {
                IServerVariablesFeature serverVars = HttpContext.Features.Get<IServerVariablesFeature>();
                profile.SetCredentials(serverVars);
                string userID = profile.GetUser();
                var result = await _claimBusiness.ApproveClaimByAdmin(id, estatusID, userID, reasonID, comentario);
                if (result.Success)
                {
                    response.Success = true;
                    response.Message = "";
                }
                return Ok(result);
            }
            catch (UnauthorizedAccessException exception)
            {
                var parametros = new
                {
                    id = id,
                    estatusID = estatusID,
                    reasonID = reasonID,
                    comentario = comentario
                };
                _errorManager.LogError(exception, "ClaimsController.ApproveClaimByAdmin", parametros);
                return Unauthorized();
            }
        }

        [EnableCors(Constants.CONFIG_CORS_POLICY)]
        [HttpGet(UrlConstants.GET_CLAIMS_TO_CONVERT)]
        public async Task<IActionResult> GetClaimsToConvert(int dealerID, int branchID, int estatusID, int yearID, int semanaID)
        {
            string userID = "";
            try
            {
                IServerVariablesFeature serverVars = HttpContext.Features.Get<IServerVariablesFeature>();
                profile.SetCredentials(serverVars);
                userID = profile.GetUser();
                var result = await _claimBusiness.getClaimsToConvert(dealerID, branchID, estatusID, yearID, semanaID, userID);

                return Ok(result);
            }
            catch (UnauthorizedAccessException exception)
            {
                var parametros = new
                {
                    DealerID = dealerID,
                    BranchID = branchID,
                    EstatusID = estatusID,
                    YearID = yearID,
                    SemanaID = semanaID,
                    UserID = userID
                };
                _errorManager.LogError(exception, "ClaimsController.GetClaimsToConvert", parametros);
                return Unauthorized();
            }
        }

        [EnableCors(Constants.CONFIG_CORS_POLICY)]
        [HttpGet(UrlConstants.SET_CONVERT_USD_TO_MXN)]
        public async Task<IActionResult> ConvertUSDToMXN(int id, double tipoCambio, string fuente)
        {
            ExecutionResponse response = new ExecutionResponse();
            try
            {
                IServerVariablesFeature serverVars = HttpContext.Features.Get<IServerVariablesFeature>();
                profile.SetCredentials(serverVars);
                string userID = profile.GetUser();
                var result = await _claimBusiness.ConvertUSDToMXN(id, userID, tipoCambio, fuente);
                if (result.Success)
                {
                    response.Success = true;
                    response.Message = "";
                }
                return Ok(result);
            }
            catch (UnauthorizedAccessException exception)
            {
                var parametros = new
                {
                    id = id,
                    tipoCambio = tipoCambio,
                    fuente = fuente
                };
                _errorManager.LogError(exception, "ClaimsController.ApproveClaimByAdmin", parametros);
                return Unauthorized();
            }
        }

        [EnableCors(Constants.CONFIG_CORS_POLICY)]
        [HttpGet(UrlConstants.GET_CONVERTED_CLAIMS)]
        public async Task<IActionResult> GetConvertedClaims(int dealerID, int branchID, int estatusID, int yearID, int semanaID)
        {
            string userID = "";
            try
            {
                IServerVariablesFeature serverVars = HttpContext.Features.Get<IServerVariablesFeature>();
                profile.SetCredentials(serverVars);
                userID = profile.GetUser();
                var result = await _claimBusiness.getConvertedClaims(dealerID, branchID, estatusID, yearID, semanaID, userID);

                return Ok(result);
            }
            catch (UnauthorizedAccessException exception)
            {
                var parametros = new
                {
                    DealerID = dealerID,
                    BranchID = branchID,
                    EstatusID = estatusID,
                    YearID = yearID,
                    SemanaID = semanaID,
                    UserID = userID
                };
                _errorManager.LogError(exception, "ClaimsController.GetClaimsToConvert", parametros);
                return Unauthorized();
            }
        }
    }
}
