using DocumentFormat.OpenXml.Vml;

namespace Navistar.Utils.Core
{
    public static class UrlConstants
    {
        // Routes
        public const string API_ROUTE_SECURITY = "api/security";
        public const string API_ROUTE_FAVORITES = "api/favorites";
        public const string API_ROUTE_RECENT_APPS = "api/recentApps";
        public const string API_ROUTE_HELP = "api/help";
        public const string API_CLAIMS = "api/claims";
        public const string API_WARRANTY = "api/warranty";
        public const string API_UTILITIES = "api/utilities";
        public const string API_CATALOG = "api/catalog";

        // Security
        public const string GET_USER_INFORMATION = "GetUserInformation";
        public const string GET_USER_INFORMATION_INTRANET = "GetUserInformationIntranet";
        public const string GET_USER_MENU = "GetUserMenu";
        public const string VALIDATE_USER_MENU = "ValidateUserMenu";

        

        //Warranty
        public const string GET_OPTIONS_SELECT = "GetOptionsSelect";

        public const string GET_DEALERS = "GetDealers";
        public const string GET_DEALERS_UNRECONCILED_CLAIMS = "GetDealersUnReconciledClaims";
        public const string GET_BRANCH = "GetBranch";
        public const string GET_MAIL = "GetMail";
        public const string GET_YEARS = "GetYears";
        public const string GET_WEEKS = "GetWeeks";
        public const string GET_WEEKS_BY_YEAR = "GetWeeksByYear";
        public const string GET_STATUS = "GetStatus";
        public const string GET_STATUSWARRANTY = "GetStatusWarranty";
        public const string GET_STATUSWARRANTYADMIN = "GetStatusWarrantyAdmin";
        public const string GET_WCS = "GetWcs";
        public const string GET_WARRANTY_CODE = "GetWarrantyCode";
        public const string UPDATE_WARRANTY_CODE = "UpdateWarrantyCode";
        public const string GET_REASONS = "GetReason";
        public const string GET_STATUS_RECONCILE = "GetStatusReconcile";
        public const string GET_STATUS_Certify = "GetStatuscertify";
        public const string GET_STATUS_OF_REPORTED_CLAIM = "GetStatusOfReportedClaims";
        public const string GET_NOTIFICATIONS = "GetNotifications";
        public const string GET_PERIODICITY = "GetPeriodicity";


        //Utiliy
        public const string GET_WEEKDAYS = "WeekDays";


        //Claims
        public const string GET_CLAIMS_TO_APPROVE = "GetClaimsToApprove";
        public const string GET_INFORMED_CLAIMS = "GetInformedClaims";
        public const string GET_CLAIMS_TO_REPORT = "GetClaimsToReport";
        public const string SET_APPROVE_CLAIM_BY_ADMIN = "ApproveClaimByAdmin";
        public const string GET_CLAIMS_TO_CONVERT = "GetClaimsToConvert";
        public const string GET_CONVERTED_CLAIMS = "GetConvertedClaims";
        public const string SET_CONVERT_USD_TO_MXN = "ConvertUSDToMXN";
    }

}
