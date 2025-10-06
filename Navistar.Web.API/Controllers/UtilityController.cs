using System.Threading.Tasks;
using System;
using log4net;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;
using Navistar.Business.Core.Warranty;
using Navistar.Model.Response;
using Navistar.Utils.Core;
using Navistar.Web.API.Providers;
using Navistar.Business.Core.Utility;

namespace Navistar.Web.API.Controllers
{
    [Produces(Constants.CONFIG_PRODUCES)]
    [Route(UrlConstants.API_UTILITIES)]
    public class UtilityController : Controller
    {
        private readonly ISecurity profile;
        private readonly IUtilityBusiness _utilityBusiness;
        private ILog _log;
        private readonly ErrorManager _errorManager;
        private readonly EmailNotificacion _emailNotificacion;

        public UtilityController(ISecurity security, IUtilityBusiness utilityBusiness, EmailNotificacion _email)
        {
            this._emailNotificacion = _email;
            this.profile = security;
            this._utilityBusiness = utilityBusiness;
            _log = new Navistar.Utils.Logger.Logger().GetLog();
            _errorManager = new ErrorManager(_log);
        }

        [EnableCors(Constants.CONFIG_CORS_POLICY)]
        [HttpGet(UrlConstants.GET_WEEKDAYS)]
        public async Task<IActionResult> WeekDays(int id)
        {
            ExecutionResponse response = new ExecutionResponse();
            try
            {
                IServerVariablesFeature serverVars = HttpContext.Features.Get<IServerVariablesFeature>();
                profile.SetCredentials(serverVars);
                string userID = profile.GetUser();
                var result = await _utilityBusiness.getWeekDays(id);
                return Ok(result);
            }
            catch (UnauthorizedAccessException exception)
            {
                var parametros = new
                {
                    ID = id
                };
                _errorManager.LogError(exception, "UtilityController.ApproveReject", parametros);
                return Unauthorized();
            }
        }
    }
}
