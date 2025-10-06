 
namespace Navistar.DataContext
{
    [System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
    public class ConnectionsConfig
    { 
        //Connecciones directas en el appsettings 
        //DATABASES

        public string DataMartDB { get; set; } 

        //Parametros para Mastercon   
        public string APP_NAME { get; set; }

        public string APP_DB { get; set; }

        public string APP_CODE { get; set; }
        public bool USE_MASTERCONN { get; set; }
        public string CONNECTION_STRING_AUX {  get; set; }
    }
}
