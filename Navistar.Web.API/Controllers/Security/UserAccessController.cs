using log4net;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;
using Navistar.Business.Core.Security;
using Navistar.Utils.Core;
using Navistar.Web.API.Providers;
using System;
using System.Threading.Tasks;

namespace Navistar.Web.API.Controllers.Security
{
    [Produces(Constants.CONFIG_PRODUCES)]
    [Route(UrlConstants.API_ROUTE_SECURITY)]
    public class UserAccessController : Controller
    {
        private readonly ISecurity profile;
        private readonly IUserAccessBusiness _userAccessBusiness;
        private ILog _log;
        private readonly ErrorManager _errorManager;

        public UserAccessController(ISecurity security, IUserAccessBusiness userAccessBusiness)
        {
            this.profile = security;
            this._userAccessBusiness = userAccessBusiness;
            _log = new Navistar.Utils.Logger.Logger().GetLog();
            _errorManager = new ErrorManager(_log);
        }


        [EnableCors(Constants.CONFIG_CORS_POLICY)]
        [HttpGet(UrlConstants.GET_USER_INFORMATION)]
        public async Task<IActionResult> GetUserInformationIntranet([FromQuery] string userAuth)
        {
            _errorManager.LogInfo("GetUserInformationIntranet" + userAuth);
            try
            {
                var accessList = await this._userAccessBusiness.GetUserInformation(userAuth);
                return Ok(accessList);
            }
            catch (UnauthorizedAccessException exception)
            {
                var parametros = new
                {
                    userAuth = userAuth
                };
                _errorManager.LogError(exception, "UserAccessController.GetUserInformationIntranet", parametros);
                return Unauthorized();
            }
        }

        [EnableCors(Constants.CONFIG_CORS_POLICY)]
        [HttpGet(UrlConstants.GET_USER_INFORMATION_INTRANET)]
        public async Task<IActionResult> GetUserInformation()
        {
            _errorManager.LogInfo("GetUserInformation");
            string userID = string.Empty;
            try
            {
                IServerVariablesFeature serverVars = HttpContext.Features.Get<IServerVariablesFeature>();
                profile.SetCredentials(serverVars);
                userID = "yyy";
                userID = profile.GetUser();

                var accessList = await this._userAccessBusiness.GetUserInformation(userID);
                return Ok(accessList);
            }
            catch (UnauthorizedAccessException exception)
            {
                var parametros = new
                {
                    userID = userID
                };
                _errorManager.LogError(exception, "UserAccessController.GetUserInformation");
                return Unauthorized();
            }
        }


        [EnableCors(Constants.CONFIG_CORS_POLICY)]
        [HttpGet(UrlConstants.GET_USER_MENU)]
        public async Task<IActionResult> GetUserMenuItems([FromQuery] string userID)
        {
            _errorManager.LogInfo("GetUserMenuItems");
            try
            {
                if (userID == null || userID == "")
                {
                    IServerVariablesFeature serverVars = HttpContext.Features.Get<IServerVariablesFeature>();
                    profile.SetCredentials(serverVars);
                    userID = profile.GetUser();
                }
                
                var accessList = await this._userAccessBusiness.GetUserMenuItems(userID);
                return Ok(accessList);
            }
            catch (UnauthorizedAccessException exception)
            {
                _errorManager.LogError(exception, "UserAccessController.GetUserMenuItems");
                return Unauthorized();
            }
        }

    }
}
