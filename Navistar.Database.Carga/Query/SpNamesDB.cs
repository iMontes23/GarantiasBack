namespace Navistar.Database.Carga.Query.Security
{
    public class SpNamesDB
    {
        /* Warranty */
        public static readonly string GET_USER_INFORMATION = "catalog.sps_GetUserByUsername";

        public static readonly string GET_USER_APLICATION = "catalog.sps_GetApplication";

        public static readonly string GET_USER_PERMISSIONS = "catalog.sps_GetPermissions";

        public static readonly string GET_CATALOG = "catalog.sps_GetCatalogs";

        public static readonly string GET_CLAIMS = "claims.sps_TEAPG_GetClaims";

        public static readonly string SET_APPROVE_REJECT = "claims.spu_ApproveRejectClaim";

        public static readonly string SET_REPORT_INVOICE_TO_CLAIM_FILE = "invoices.spi_ReportInvoiceToClaim";
        
        public static readonly string SET_REPORT_INVOICE_TO_CLAIM_ONE = "invoices.spi_ReportInvoiceToClaim";

        public static readonly string GET_FILE_PROCESS_LOG = "invoices.sps_FileProcessLog";

        public static readonly string GET_RECONCILIATION_TO_APPROVE = "reconciliation.sps_GetReconciliationsToApprove";

        public static readonly string GET_RECONCILE_CLAIMS = "reconciliation.sps_GetClaimsRecon";

        public static readonly string GET_NO_RECONCILE = "reconciliation.sps_GetClaimsNoRecon";

        public static readonly string SET_APPROVE_RECONCILE = "reconciliation.spu_ApproveReconciliation";

        public static readonly string GET_CERTIFY_CLAIMS = "reconciliation.sps_GetReconciliationsToCertify";

        public static readonly string GET_LINES_FOR_LAYOUT = "reconciliation.sps_GetLinesForLayout";
        public static readonly string GET_NOTIFICATIONBYID = "jobs.sps_NotificacionesByID";

        public static readonly string SET_APPROVE_CERTFY = "reconciliation.spu_CertifyAccount";

        public static readonly string CREATE_LAYOUT_FILE = "reconciliation.spu_CreatedFile";

        public static readonly string UPDATE_nOTIFICACION = "jobs.spu_DesactivaNotificaciones";
        public static readonly string ACTUALIZA_NOTIFICACION = "jobs.spu_ActualizaNotificaciones";

        public static readonly string GET_WARRANTY_CODE = "catalog.sps_GetWarrantyCode";

        public static readonly string UPDATE_ACCOUNT_WARRANTY_CODE = "catalog.spu_UpdateAccountWarrantyCode";

        //Claims
        public static readonly string GET_CLAIMS_TO_APPROVE = "claims.sps_GetClaimsToApprove";
        public static readonly string GET_INFORMED_CLAIMS = "claims.sps_GetInformedClaims";
        public static readonly string GET_CLAIMS_TO_REPORT = "claims.sps_GetClaimsToReport";
        public static readonly string GET_WEEKDAYS_INFO = "info.sps_GetWeekDays";
        public static readonly string GET_CLAIMS_TO_CONVERT = "claims.sps_GetClaimsToConvert";
        public static readonly string GET_CONVERTED_CLAIMS = "claims.sps_GetConvertedClaims";
        public static readonly string GET_NOTIFICACION_LAYOUT = "payments.sps_GetNotificacionLayout";

        public static readonly string SET_APPROVE_CLAIM_BY_ADMIN = "claims.spu_ApproveClaimByAdmin"; 

        public static readonly string SET_CONVERT_USD_TO_MXN = "claims.spu_ClaimUSDToMXN";

        public static readonly string SET_APPROVE_REJECT_RECONCILE = "warranty.spu_TEAPG_ReconcileClaim";
        
        public static readonly string GET_NO_RECONCILE_FAC = "reconciliation.sps_GetInvoiceNoRecon";

        public static readonly string SET_APPROVE_REJECT_MANUAL_RECONCILE = "reconciliation.sps_TEAPG_SetClaimsNoRecon";

        public static readonly string SET_MANUAL_RECONCILIATION = "reconciliation.spp_ManualReconciliation";

        public static readonly string GET_REPORT_INVOICES_TODAY = "warranty.sps_TEAPG_GetClaimsInfo";
        
        public static readonly string GET_CLAIMS_INVOICES = "warranty.sps_TEAPG_GetClaimsInvoice";

        public static readonly string GET_NOTIFICATIONS = "claims.sps_GetNotifications";

        public static readonly string SET_INSERT_NOTIFICATION = "claims.sps_InsertNotifications";

    }
}

