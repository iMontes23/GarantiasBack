using System.Threading.Tasks;
using System;
using log4net;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Navistar.Utils.Core;
using Navistar.Web.API.Providers;
using Navistar.Business.Core.Warranty;
using Navistar.Model.Response;
using Microsoft.AspNetCore.Http.Features;
using Navistar.Model.common.DTO.Warranty;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Navistar.Model.Response.Warranty;

namespace Navistar.Web.API.Controllers.Warranty
{
    [Produces(Constants.CONFIG_PRODUCES)]
    [Route(UrlConstants.API_WARRANTY)]
    public class WarrantyController : Controller
    {
        private readonly ISecurity profile;
        private readonly IClaimBusiness _claimBusiness;
        private ILog _log;
        private readonly ErrorManager _errorManager;
        private readonly EmailNotificacion _emailNotificacion;

        public WarrantyController(ISecurity security, IClaimBusiness claimBusiness, EmailNotificacion _email)
        {
            this._emailNotificacion = _email;
            this.profile = security;
            this._claimBusiness = claimBusiness;
            _log = new Navistar.Utils.Logger.Logger().GetLog();
            _errorManager = new ErrorManager(_log);
        }



        [EnableCors(Constants.CONFIG_CORS_POLICY)]
        [HttpGet("GetClaims")]
        public async Task<IActionResult> GetClaims(int DealerID, int BranchID, int EstatusID, int SemanaID, int WcID, string Screen)
        {
            try
            {
                IServerVariablesFeature serverVars = HttpContext.Features.Get<IServerVariablesFeature>();
                profile.SetCredentials(serverVars);
                string userID = profile.GetUser();
                var result = await _claimBusiness.getClaims(DealerID, BranchID, EstatusID, SemanaID, WcID, userID, Screen);

                return Ok(result);
            }
            catch (UnauthorizedAccessException exception)
            {
                var parametros = new
                {
                    DealerID = DealerID,
                    BranchID = BranchID,
                    EstatusID = EstatusID,
                    SemanaID = SemanaID,
                    WcID = WcID
                };
                _errorManager.LogError(exception, "WarrantyController.getClaims", parametros);
                return Unauthorized();
            }

        }

        [EnableCors(Constants.CONFIG_CORS_POLICY)]
        [HttpGet("ApproveReject")]
        public async Task<IActionResult> ApproveReject(int ID, int EstatusID, int Motivo, string Descripcion)
        {
            ExecutionResponse response = new ExecutionResponse();
            try
            {
                IServerVariablesFeature serverVars = HttpContext.Features.Get<IServerVariablesFeature>();
                profile.SetCredentials(serverVars);
                string userID = profile.GetUser();
                var result = await _claimBusiness.ApproveReject(ID, EstatusID, userID, Motivo, Descripcion);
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
                    ID = ID,
                    EstatusID = EstatusID
                };
                _errorManager.LogError(exception, "WarrantyController.ApproveReject", parametros);
                return Unauthorized();
            }
        }

        [EnableCors(Constants.CONFIG_CORS_POLICY)]
        [HttpGet("ApproveRejectReconcile")]
        public async Task<IActionResult> ApproveRejectReconcile(int ID, int invoice)
        {
            ExecutionResponse response = new ExecutionResponse();
            try
            {
                IServerVariablesFeature serverVars = HttpContext.Features.Get<IServerVariablesFeature>();
                profile.SetCredentials(serverVars);
                string userID = profile.GetUser();
                var result = await _claimBusiness.ApproveRejectReconcile(ID, userID, invoice);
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
                    ID = ID,
                    invoice = invoice
                };
                _errorManager.LogError(exception, "WarrantyController.ApproveRejectReconcile", parametros);
                return Unauthorized();
            }
        }

        [EnableCors(Constants.CONFIG_CORS_POLICY)]
        [HttpGet("ApproveRejectManualReconcile")]
        public async Task<IActionResult> ApproveRejectManualReconcile(int IDFact, string IDRec)
        {
            ExecutionResponse response = new ExecutionResponse();
            try
            {
                IServerVariablesFeature serverVars = HttpContext.Features.Get<IServerVariablesFeature>();
                profile.SetCredentials(serverVars);
                string userID = profile.GetUser();
                var result = await _claimBusiness.ApproveRejectManualReconcile(IDFact, IDRec);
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
                    IDFact = IDFact,
                    IDRec = IDRec,
                };
                _errorManager.LogError(exception, "reconciliation.sps_TEAPG_SetClaimsNoRecon", parametros);
                return Unauthorized();
            }
        }

        [EnableCors(Constants.CONFIG_CORS_POLICY)]
        [HttpGet("GetMatchOneToOne")]
        public async Task<IActionResult> GetMatchOneToOne()
        {
            try
            {
                IServerVariablesFeature serverVars = HttpContext.Features.Get<IServerVariablesFeature>();
                profile.SetCredentials(serverVars);
                string userID = profile.GetUser();
                var result = await _claimBusiness.getMatchOneToOne();
                return Ok(result);
            }
            catch (UnauthorizedAccessException exception)
            {
                _errorManager.LogError(exception, "WarrantyController.GetMatchOneToOne");
                return Unauthorized();
            }
        }

        [EnableCors(Constants.CONFIG_CORS_POLICY)]
        [HttpPost("ReportClaimInvoice")]
        public async Task<IActionResult> ReportClaimInvoice([FromBody] List<ReportClaimInvoiceDto> list)
        {
            ExecutionResponse response = new ExecutionResponse();
            response.Success = true;
            try
            {
                IServerVariablesFeature serverVars = HttpContext.Features.Get<IServerVariablesFeature>();
                profile.SetCredentials(serverVars);
                string userID = profile.GetUser();
                int index = 0;
                foreach (ReportClaimInvoiceDto objItem in list)
                {
                    index++;
                    response = await _claimBusiness.ReportClaimInvoice(objItem, 1, userID, list.Count, index == 1 ? 1 : 0, index == list.Count ? 1 : 0);
                    if (!response.Success)
                    {
                        return Ok(response);
                    }
                }

                return Ok(response);
            }
            catch (UnauthorizedAccessException exception)
            {
                var parametros = new
                {
                    //ID = ID,
                    //EstatusID = EstatusID
                };
                _errorManager.LogError(exception, "WarrantyController.ApproveReject", parametros);
                return Unauthorized();
            }
        }

        [EnableCors(Constants.CONFIG_CORS_POLICY)]
        [HttpGet("GetNoReconcileClaims")]
        public async Task<IActionResult> GetNoReconcileClaims(int DealerID, int Year, int WC, int Week)
        {
            try
            {
                IServerVariablesFeature serverVars = HttpContext.Features.Get<IServerVariablesFeature>();
                profile.SetCredentials(serverVars);
                string userID = profile.GetUser();
                var result = await _claimBusiness.GetNoReconcileClaims(DealerID, Year, WC, Week);
                return Ok(result);
            }
            catch (UnauthorizedAccessException exception)
            {
                var parametros = new { };
                _errorManager.LogError(exception, "WarrantyController.getDetClaims", parametros);
                return Unauthorized();
            }

        }
        [EnableCors(Constants.CONFIG_CORS_POLICY)]
        [HttpGet("GetNoReconcileFac")]
        public async Task<IActionResult> GetNoReconcileFac(int DealerID, int Year)
        {
            try
            {
                IServerVariablesFeature serverVars = HttpContext.Features.Get<IServerVariablesFeature>();
                profile.SetCredentials(serverVars);
                string userID = profile.GetUser();
                var result = await _claimBusiness.GetNoReconcileFac(DealerID, Year);
                return Ok(result);
            }
            catch (UnauthorizedAccessException exception)
            {
                var parametros = new { };
                _errorManager.LogError(exception, "WarrantyController.GetNoReconcileFac", parametros);
                return Unauthorized();
            }

        }

        [EnableCors(Constants.CONFIG_CORS_POLICY)]
        [HttpGet("validateFileName")]
        public async Task<IActionResult> validateFileName(string fileName)
        {
            ExecutionResponse response = new ExecutionResponse();
            response.Success = true;
            try
            {
                IServerVariablesFeature serverVars = HttpContext.Features.Get<IServerVariablesFeature>();
                profile.SetCredentials(serverVars);
                string userID = profile.GetUser();
                var result = await _claimBusiness.getFileProcess(fileName);

                return Ok(result);
            }
            catch (UnauthorizedAccessException exception)
            {
                var parametros = new
                {
                    fileName = fileName
                };
                _errorManager.LogError(exception, "WarrantyController.validateFileName", parametros);
                return Unauthorized();
            }
        }

        [EnableCors(Constants.CONFIG_CORS_POLICY)]
        [HttpPost("ReportClaimInvoiceOne")]
        public async Task<IActionResult> ReportClaimInvoiceOne([FromBody] List<ReportClaimInvoiceDto> list)
        {
            ExecutionResponse response = new ExecutionResponse();
            response.Success = true;
            try
            {
                IServerVariablesFeature serverVars = HttpContext.Features.Get<IServerVariablesFeature>();
                profile.SetCredentials(serverVars);
                string userID = profile.GetUser();
                foreach (ReportClaimInvoiceDto objItem in list)
                {
                    response = await _claimBusiness.ReportClaimInvoice(objItem, 2, userID);
                    if (!response.Success)
                    {
                        return Ok(response);
                    }
                }

                return Ok(response);
            }
            catch (UnauthorizedAccessException exception)
            {
                var parametros = new
                {
                    //ID = ID,
                    //EstatusID = EstatusID
                };
                _errorManager.LogError(exception, "WarrantyController.ApproveReject", parametros);
                return Unauthorized();
            }
        }

        [EnableCors(Constants.CONFIG_CORS_POLICY)]
        [HttpGet("getClaimsInformadosHoy")]
        public async Task<IActionResult> getClaimsInformadosHoy()
        {
            try
            {
                IServerVariablesFeature serverVars = HttpContext.Features.Get<IServerVariablesFeature>();
                profile.SetCredentials(serverVars);
                string userID = profile.GetUser();
                var result = await _claimBusiness.getClaimsInformadosHoy(userID);
                return Ok(result);
            }
            catch (UnauthorizedAccessException exception)
            {
                _errorManager.LogError(exception, "WarrantyController.getClaims");
                return Unauthorized();
            }
        }

        [EnableCors(Constants.CONFIG_CORS_POLICY)]
        [HttpGet(UrlConstants.GET_WARRANTY_CODE)]
        public async Task<IActionResult> GetWarrantyCode()
        {

            try
            {
                var accessList = await _claimBusiness.GetWarrantyCodes();
                return Ok(accessList);
            }
            catch (UnauthorizedAccessException exception)
            {
                _errorManager.LogError(exception, "CatalogController.GetWarrantyCode");
                return Unauthorized();
            }
        }

        [EnableCors(Constants.CONFIG_CORS_POLICY)]
        [HttpGet(UrlConstants.UPDATE_WARRANTY_CODE)]
        public async Task<IActionResult> UpdateWarrantyCode(int id, string account)
        {
            ExecutionResponse response = new ExecutionResponse();
            try
            {
                IServerVariablesFeature serverVars = HttpContext.Features.Get<IServerVariablesFeature>();
                profile.SetCredentials(serverVars);
                string userID = profile.GetUser();
                var result = await _claimBusiness.UpdateAccountWarrantyCode(id, account, userID);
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
                    account = account
                };
                _errorManager.LogError(exception, "WarrantyController.UpdateWarrantyCode", parametros);
                return Unauthorized();
            }
        }

        [EnableCors(Constants.CONFIG_CORS_POLICY)]
        [HttpGet("GetReconcileClaims")]
        public async Task<IActionResult> getReconcileClaims(int Tipo)
        {
            try
            {
                IServerVariablesFeature serverVars = HttpContext.Features.Get<IServerVariablesFeature>();
                profile.SetCredentials(serverVars);
                string userID = profile.GetUser();
                var result = await _claimBusiness.getReconcileClaims(Tipo);
                return Ok(result);
            }
            catch (UnauthorizedAccessException exception)
            {
                var parametros = new
                {
                    Tipo = Tipo
                };
                _errorManager.LogError(exception, "WarrantyController.getClaims", parametros);
                return Unauthorized();
            }

        }

        [EnableCors(Constants.CONFIG_CORS_POLICY)]
        [HttpGet("GetHeaderClaims")]
        public async Task<IActionResult> getHeaderClaims()
        {
            try
            {
                IServerVariablesFeature serverVars = HttpContext.Features.Get<IServerVariablesFeature>();
                profile.SetCredentials(serverVars);
                string userID = profile.GetUser();
                var result = await _claimBusiness.getHeaderClaims();
                return Ok(result);
            }
            catch (UnauthorizedAccessException exception)
            {
                var parametros = new { };
                _errorManager.LogError(exception, "WarrantyController.getHeaderClaims", parametros);
                return Unauthorized();
            }

        }

        [EnableCors(Constants.CONFIG_CORS_POLICY)]
        [HttpGet("GetDetClaims")]
        public async Task<IActionResult> getDetClaims()
        {
            try
            {
                IServerVariablesFeature serverVars = HttpContext.Features.Get<IServerVariablesFeature>();
                profile.SetCredentials(serverVars);
                string userID = profile.GetUser();
                var result = await _claimBusiness.getDetClaims();
                return Ok(result);
            }
            catch (UnauthorizedAccessException exception)
            {
                var parametros = new { };
                _errorManager.LogError(exception, "WarrantyController.getDetClaims", parametros);
                return Unauthorized();
            }

        }

        [EnableCors(Constants.CONFIG_CORS_POLICY)]
        [HttpGet("GetReconcile")]
        public async Task<IActionResult> GetReconcileDataAsync()
        {
            try
            {
                IServerVariablesFeature serverVars = HttpContext.Features.Get<IServerVariablesFeature>();
                profile.SetCredentials(serverVars);
                string userID = profile.GetUser();
                var result = await _claimBusiness.GetReconcileDataAsync();
                return Ok(result);
            }
            catch (UnauthorizedAccessException exception)
            {
                var parametros = new { };
                _errorManager.LogError(exception, "WarrantyController.getDetClaims", parametros);
                return Unauthorized();
            }
        }

        [EnableCors(Constants.CONFIG_CORS_POLICY)]
        [HttpGet("GetClaimTrafficLight")]
        public async Task<IActionResult> GetClaimTrafficLight()
        {
            var result = await _claimBusiness.GetClaimTrafficLight();
            return Ok(result);
        }

        [EnableCors(Constants.CONFIG_CORS_POLICY)]
        [HttpGet("GetReconcileApproved")]
        public async Task<IActionResult> GetReconcileApproved()
        {
            try
            {
                IServerVariablesFeature serverVars = HttpContext.Features.Get<IServerVariablesFeature>();
                profile.SetCredentials(serverVars);
                string userID = profile.GetUser();
                var result = await _claimBusiness.GetReconcileApproved();
                return Ok(result);
            }
            catch (UnauthorizedAccessException exception)
            {
                var parametros = new { };
                _errorManager.LogError(exception, "WarrantyController.GetReconcileApproved", parametros);
                return Unauthorized();
            }
        }

        [EnableCors(Constants.CONFIG_CORS_POLICY)]
        [HttpGet("GetReconcilefilt")]
        public async Task<IActionResult> GetReconcileDataAsyncfilt(int DealerID, int BranchID, int Year, int SemanaID, int EstatusID, int WcID)
        {
            try
            {
                IServerVariablesFeature serverVars = HttpContext.Features.Get<IServerVariablesFeature>();
                profile.SetCredentials(serverVars);
                string userID = profile.GetUser();
                var result = await _claimBusiness.GetReconcileDataAsyncfilt(DealerID, BranchID, EstatusID, Year, SemanaID, WcID);
                return Ok(result);
            }
            catch (UnauthorizedAccessException exception)
            {
                var parametros = new { };
                _errorManager.LogError(exception, "WarrantyController.getDetClaims", parametros);
                return Unauthorized();
            }

        }

        [EnableCors(Constants.CONFIG_CORS_POLICY)]
        [HttpGet("GetCertifyClaims")]
        public async Task<IActionResult> GetCertifyClaims(int DealerID, int BranchID, int EstatusID, int Year, int SemanaID, int WcID)
        {
            try
            {
                IServerVariablesFeature serverVars = HttpContext.Features.Get<IServerVariablesFeature>();
                profile.SetCredentials(serverVars);
                string userID = profile.GetUser();
                var result = await _claimBusiness.GetCertifyClaims(DealerID, BranchID, EstatusID, Year, SemanaID, WcID);
                return Ok(result);
            }
            catch (UnauthorizedAccessException exception)
            {
                var parametros = new { };
                _errorManager.LogError(exception, "WarrantyController.getDetClaims", parametros);
                return Unauthorized();
            }

        }

        //[EnableCors(Constants.CONFIG_CORS_POLICY)]
        //[HttpGet("GetNoReconcileClaims")]
        //public async Task<IActionResult> GetNoReconcileClaims()
        //{
        //    try
        //    {
        //        IServerVariablesFeature serverVars = HttpContext.Features.Get<IServerVariablesFeature>();
        //        profile.SetCredentials(serverVars);
        //        string userID = profile.GetUser();
        //        var result = await _claimBusiness.GetNoReconcileClaims();
        //        return Ok(result);
        //    }
        //    catch (UnauthorizedAccessException exception)
        //    {
        //        var parametros = new { };
        //        _errorManager.LogError(exception, "WarrantyController.getDetClaims", parametros);
        //        return Unauthorized();
        //    }

        //}

        [EnableCors(Constants.CONFIG_CORS_POLICY)]
        [HttpGet("ApproveReconcile")]
        public async Task<IActionResult> ApproveReconcile(int ID)
        {
            ExecutionResponse response = new ExecutionResponse();
            try
            {
                IServerVariablesFeature serverVars = HttpContext.Features.Get<IServerVariablesFeature>();
                profile.SetCredentials(serverVars);
                string userID = profile.GetUser();
                var result = await _claimBusiness.ApproveReconcile(ID, userID);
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
                    ID = ID
                };
                _errorManager.LogError(exception, "WarrantyController.ApproveReconcile", parametros);
                return Unauthorized();
            }
        }

        [EnableCors(Constants.CONFIG_CORS_POLICY)]
        [HttpGet("ApproveCertifyAccount")]
        public async Task<IActionResult> ApproveCertifyAccount(int ID)
        {
            ExecutionResponse response = new ExecutionResponse();
            try
            {
                IServerVariablesFeature serverVars = HttpContext.Features.Get<IServerVariablesFeature>();
                profile.SetCredentials(serverVars);
                string userID = profile.GetUser();
                var result = await _claimBusiness.ApproveCertifyAccount(ID, userID);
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
                    ID = ID
                };
                _errorManager.LogError(exception, "WarrantyController.ApproveReconcile", parametros);
                return Unauthorized();
            }
        }

        [EnableCors(Constants.CONFIG_CORS_POLICY)]
        [HttpGet("createLayout")]
        public async Task<IActionResult> createLayout()
        {
            ExecutionResponse response = new ExecutionResponse();
            try
            {
                string timestamp = $"{DateTime.Now:yyyyMMddHHmmss}";
                NotificacionLayoutDto parameter = await _claimBusiness.getNotificacionLayout();
                var result = await _claimBusiness.GetLayout();
                IServerVariablesFeature serverVars = HttpContext.Features.Get<IServerVariablesFeature>();
                profile.SetCredentials(serverVars);
                string userID = profile.GetUser();
                string rutaDirectorio = Path.Combine(AppContext.BaseDirectory, "Solicitudes");
                
                if (result.Any())
                {
                    FileUtility.CrearDirectorioVacio(rutaDirectorio);
                    var grupos = result.GroupBy(r => r.Company);
                    foreach(var grupo in grupos)
                    {
                        int company = grupo.Key;
                        var lineas = grupo.Select(r => r.Linea).ToList();
                        if (lineas.Any())
                        {
                            string prefijo = company switch
                            {
                                498 => "IMM",
                                931 => "IPD",
                                _ => $"Cia{company}"
                            };

                            string nombreArchivo = $"{prefijo}_Garantias_{timestamp}";
                            string rutaArchivo = Path.Combine(rutaDirectorio, nombreArchivo);

                            FileUtility.WriteAllLines(rutaArchivo, lineas);

                            foreach (var line in grupo)
                            {
                                await _claimBusiness.UpdateFileReconciliation(line.Id, userID, rutaArchivo);
                            }

                            string html = string.Format(parameter.Message, company, lineas.Count);

                            _emailNotificacion.sendMailWithAttachmentToPayment($"Solicitud de pago {prefijo} - {timestamp}", html, rutaArchivo, parameter.Email);
                            response.Success = true;
                            response.Message = "";
                        }                        
                    }

                }
                return Ok(response);
            }
            catch (UnauthorizedAccessException exception)
            {
                _errorManager.LogError(exception, "WarrantyController.createLayout");
                return Unauthorized();
            }
        }

        [EnableCors(Constants.CONFIG_CORS_POLICY)]
        [HttpGet("GetNotificationsSettiengs")]
        public async Task<IActionResult> GetNotificationsSettiengs(int cd_Notifications, int cd_Periodicity, int cd_Dealer)
        {
            try
            {
                IServerVariablesFeature serverVars = HttpContext.Features.Get<IServerVariablesFeature>();
                profile.SetCredentials(serverVars);
                string userID = profile.GetUser();
                var result = await _claimBusiness.GetNotifications(cd_Notifications, cd_Periodicity, cd_Dealer);
                return Ok(result);
            }
            catch (UnauthorizedAccessException exception)
            {
                var parametros = new { };
                _errorManager.LogError(exception, "WarrantyController.GetNotifications", parametros);
                return Unauthorized();
            }
        }

        [EnableCors(Constants.CONFIG_CORS_POLICY)]
        [HttpGet("InsrtNotification")]
        public async Task<IActionResult> InsrtNotification(int NotificationID, int Dealer, string UserID)
        {
            ExecutionResponse response = new ExecutionResponse();
            try
            {
                IServerVariablesFeature serverVars = HttpContext.Features.Get<IServerVariablesFeature>();
                profile.SetCredentials(serverVars);
                string userID = profile.GetUser();
                var result = await _claimBusiness.InsrtNotification(NotificationID, userID, Dealer, UserID);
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
                    NotificationID = NotificationID,
                    userID = UserID,
                    Dealer = Dealer
                };
                _errorManager.LogError(exception, "WarrantyController.InsrtNotification", parametros);
                return Unauthorized();
            }
        }
        
        [EnableCors(Constants.CONFIG_CORS_POLICY)]
        [HttpGet("UpdateNotification")]
        public async Task<IActionResult> UpdateNotification(int id)
        {
            ExecutionResponse response = new ExecutionResponse();
            try
            {
                IServerVariablesFeature serverVars = HttpContext.Features.Get<IServerVariablesFeature>();
                profile.SetCredentials(serverVars);
                string userID = profile.GetUser();
                var result = await _claimBusiness.UpdateNotificarion(id);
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
                    id = id
                };
                _errorManager.LogError(exception, "WarrantyController.InsrtNotification", parametros);
                return Unauthorized();
            }
        }

        [EnableCors(Constants.CONFIG_CORS_POLICY)]
        [HttpGet("ActualizaNotificaciones")]
        public async Task<IActionResult> ActualizaNotificaciones(int NotificationSettingsID, int NotificationID, int Dealer)
        {
            ExecutionResponse response = new ExecutionResponse();
            try
            {
                IServerVariablesFeature serverVars = HttpContext.Features.Get<IServerVariablesFeature>();
                profile.SetCredentials(serverVars);
                string userID = profile.GetUser();
                var result = await _claimBusiness.ActualizaNotificaciones(NotificationSettingsID, NotificationID, Dealer, userID);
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
                };
                _errorManager.LogError(exception, "WarrantyController.ActualizaNotificaciones", parametros);
                return Unauthorized();
            }
        }

        [EnableCors(Constants.CONFIG_CORS_POLICY)]
        [HttpGet("GetNotificacionesByID")]
        public async Task<IActionResult> GetNotificacionesByID(int NotificationSettingsID)
        {
            try
            {
                IServerVariablesFeature serverVars = HttpContext.Features.Get<IServerVariablesFeature>();
                profile.SetCredentials(serverVars);
                string userID = profile.GetUser();
                var result = await _claimBusiness.GetNotificacionesByID(NotificationSettingsID);
                return Ok(result);
            }
            catch (UnauthorizedAccessException exception)
            {
                var parametros = new { };
                _errorManager.LogError(exception, "WarrantyController.GetNotificacionesByID", parametros);
                return Unauthorized();
            }
        }
    }
}
