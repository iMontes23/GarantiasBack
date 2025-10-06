using log4net;
using Microsoft.AspNetCore.Http.Features;
using Navistar.Utils.Core;
using System;

namespace Navistar.Web.API.Providers
{
    public interface ISecurity
    {
        void SetCredentials(IServerVariablesFeature serverVariables);

        String GetUser();
    }

    public class Security : ISecurity
    {
        String user = Constants.EMPTY_STRING;
        private readonly ErrorManager _errorManager;
        private ILog _log;
        public Security()
        {
            _log = new Navistar.Utils.Logger.Logger().GetLog();
            _errorManager = new ErrorManager(_log);
        }

        public void SetCredentials(IServerVariablesFeature serverVariables)
        {
            try
            {
                String usuarioServidor = serverVariables != null ? serverVariables["AUTH_USER"] : null;

                this.user = Constants.EMPTY_STRING;
                if (usuarioServidor != null && !String.IsNullOrEmpty(usuarioServidor))
                {
                    this.user = usuarioServidor;
                }
                else if (serverVariables != null)
                {
                    usuarioServidor = serverVariables["HTTP_IV_USER"];
                    this.user = (usuarioServidor == null || String.IsNullOrEmpty(usuarioServidor)) ? user : usuarioServidor;
                }
                else
                {
                    //this.user = "NAVISTAR\\yyy3v57"; // User Dev
                    this.user = "NAVISTAR\\yyy3z59";//Administrador
                    //this.user = "NAVISTAR\\yyy3z58";//Distribuidor
                    //this.user = "NAVISTAR\\yyy3z66";//Finanzas
                    //this.user = "NAVISTAR\\DY46496";//Distribuidor LATAM
                    //this.user = "NAVISTAR\\yyy4b27";
                    //this.user = "NAVISTAR\\yyy3u84";//Claudia
                }
                this.user = StringUtility.RemoverDominio(this.user);
            }
            catch (Exception e)
            {
                _errorManager.LogError(e, "Security.SetCredentials");
                this.user = Constants.EMPTY_STRING;
            }
        }

        public string GetUser()
        {
            return this.user;
        }

    }
}
