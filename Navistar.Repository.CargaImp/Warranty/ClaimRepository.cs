using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Office2010.Excel;
using log4net;
using Navistar.Database.Carga.Query.Security;
using Navistar.DataContext;
using Navistar.Model.common.DTO.Catalog;
using Navistar.Model.common.DTO.Warranty;
using Navistar.Model.Response;
using Navistar.Model.Response.Warranty;
using Navistar.Repository.Carga.Warranty;
using Navistar.Utils.Core;
using Navistar.Utils.Logger;

namespace Navistar.Repository.CargaImp.Warranty
{
    public class ClaimRepository : BaseRepository, IClaimRepository
    {

        private DBDatamartImp _dbConnection;
        private ILog _log;
        private readonly ErrorManager _errorManager;

        public ClaimRepository(DBDatamartImp dbConnection) : base(dbConnection, new Navistar.Utils.Logger.Logger().GetLog())
        {
            _dbConnection = dbConnection;
            _log = new Logger().GetLog();
            _errorManager = new ErrorManager(_log);
        }

        public async Task<IEnumerable<ClaimDto>> getClaimsToApprove(int dealerID, int branchID, int estatusID, int yearID, int semanaID, string wcIDs, string userID)
        {
            try
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@cd_Dealer", dealerID, DbType.Int32, ParameterDirection.Input);
                parameters.Add("@cd_Branch", branchID, DbType.Int32, ParameterDirection.Input);
                parameters.Add("@cd_Year", yearID, DbType.Int32, ParameterDirection.Input);
                parameters.Add("@cd_Week", semanaID, DbType.Int32, ParameterDirection.Input);
                parameters.Add("@cd_Status", estatusID, DbType.Int32, ParameterDirection.Input);
                parameters.Add("@cd_Wcs", wcIDs, DbType.String, ParameterDirection.Input);
                parameters.Add("@UserID", userID, DbType.String, ParameterDirection.Input);

                string storedProcedure = SpNamesDB.GET_CLAIMS_TO_APPROVE;
                IEnumerable<ClaimDto> result = await ExecuteQueryAsync<ClaimDto>(storedProcedure, parameters);
                return result;

            }
            catch (Exception exception)
            {
                var parametros = new
                {
                    DealerID = dealerID,
                    BranchID = branchID,
                    EstatusID = estatusID,
                    SemanaID = semanaID,
                    WcID = wcIDs,
                    UserID = userID
                };
                _errorManager.LogError(exception, "ClaimsRepository.getClaimsToApprove", parametros);
                throw;
            }
        }

        public async Task<IEnumerable<ClaimDto>> getInformedClaims(int dealerID, int branchID, int estatusID, int yearID, int semanaID, string wcIDs, string userID)
        {
            try
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@cd_Dealer", dealerID, DbType.Int32, ParameterDirection.Input);
                parameters.Add("@cd_Branch", branchID, DbType.Int32, ParameterDirection.Input);
                parameters.Add("@cd_Year", yearID, DbType.Int32, ParameterDirection.Input);
                parameters.Add("@cd_Week", semanaID, DbType.Int32, ParameterDirection.Input);
                parameters.Add("@cd_Status", estatusID, DbType.Int32, ParameterDirection.Input);
                parameters.Add("@cd_Wcs", wcIDs, DbType.String, ParameterDirection.Input);
                parameters.Add("@UserID", userID, DbType.String, ParameterDirection.Input);

                string storedProcedure = SpNamesDB.GET_INFORMED_CLAIMS;
                IEnumerable<ClaimDto> result = await ExecuteQueryAsync<ClaimDto>(storedProcedure, parameters);
                return result;

            }
            catch (Exception exception)
            {
                var parametros = new
                {
                    DealerID = dealerID,
                    BranchID = branchID,
                    EstatusID = estatusID,
                    SemanaID = semanaID,
                    WcID = wcIDs,
                    UserID = userID
                };
                _errorManager.LogError(exception, "ClaimsRepository.getClaimsToApprove", parametros);
                throw;
            }
        }

        public async Task<IEnumerable<ClaimDto>> getClaimsToReport(int dealerID, int branchID, int estatusID, int yearID, int semanaID, string wcIDs, string userID)
        {
            try
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@cd_Dealer", dealerID, DbType.Int32, ParameterDirection.Input);
                parameters.Add("@cd_Branch", branchID, DbType.Int32, ParameterDirection.Input);
                parameters.Add("@cd_Year", yearID, DbType.Int32, ParameterDirection.Input);
                parameters.Add("@cd_Week", semanaID, DbType.Int32, ParameterDirection.Input);
                parameters.Add("@cd_Status", estatusID, DbType.Int32, ParameterDirection.Input);
                parameters.Add("@cd_Wcs", wcIDs, DbType.String, ParameterDirection.Input);
                parameters.Add("@UserID", userID, DbType.String, ParameterDirection.Input);

                string storedProcedure = SpNamesDB.GET_CLAIMS_TO_REPORT;
                IEnumerable<ClaimDto> result = await ExecuteQueryAsync<ClaimDto>(storedProcedure, parameters);
                return result;

            }
            catch (Exception exception)
            {
                var parametros = new
                {
                    DealerID = dealerID,
                    BranchID = branchID,
                    EstatusID = estatusID,
                    SemanaID = semanaID,
                    WcID = wcIDs,
                    UserID = userID
                };
                _errorManager.LogError(exception, "ClaimsRepository.getClaimsToApprove", parametros);
                throw;
            }
        }

        public async Task<IEnumerable<ClaimDto>> getClaims(int DealerID, int BranchID, int EstatusID, int SemanaID, int WcID, string UserID, string Screen)
        {
            try
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@cd_Dealer", DealerID, DbType.Int32, ParameterDirection.Input);
                parameters.Add("@cd_Branch", BranchID, DbType.Int32, ParameterDirection.Input);
                parameters.Add("@cd_Status", EstatusID, DbType.Int32, ParameterDirection.Input);
                parameters.Add("@cd_Week", SemanaID, DbType.Int32, ParameterDirection.Input);
                parameters.Add("@cd_Wc", WcID, DbType.Int32, ParameterDirection.Input);
                parameters.Add("@UserID", UserID, DbType.String, ParameterDirection.Input);
                parameters.Add("@screen", Screen, DbType.String, ParameterDirection.Input);

                string storedProcedure = SpNamesDB.GET_CLAIMS;
                IEnumerable<ClaimDto> result = await ExecuteQueryAsync<ClaimDto>(storedProcedure, parameters);

                IEnumerable<ResumeClaimDto> resumen = result.GroupBy(c => c.WC).Select(g => new ResumeClaimDto
                {
                    WC = g.Key,
                    Subtotal = g.Sum(x => x.Subtotal),
                    Iva = g.Sum(x => x.Iva),
                    Total = g.Sum(x => x.Total),
                });
                return result;

            }
            catch (Exception exception)
            {
                var parametros = new
                {
                    DealerID = DealerID,
                    BranchID = BranchID,
                    EstatusID = EstatusID,
                    SemanaID = SemanaID,
                    WcID = WcID,
                    UserID = UserID
                };
                _errorManager.LogError(exception, "ClaimRepository.getClaims", parametros);
                throw;
            }
        }

        public async Task<IEnumerable<ClaimInvoiceDto>> getMatchOneToOne()
        {
            try
            {
                DynamicParameters parameters = new DynamicParameters();
                string storedProcedure = "Sp_MatchClaimInvoice";
                parameters.Add("@str_function", "MatchOneToOne", DbType.String, ParameterDirection.Input);

                return await ExecuteQueryAsync<ClaimInvoiceDto>(storedProcedure, parameters);
            }
            catch (Exception exception)
            {
                _errorManager.LogError(exception, "ClaimRepository.getMatchOneToOne");
                throw;
            }
        }

        public async Task<IEnumerable<ReconcileClaimDto>> getReconcileClaims(int Tipo)
        {
            try
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@Type", Tipo, DbType.Int32, ParameterDirection.Input);

                string storedProcedure = SpNamesDB.GET_CLAIMS_INVOICES;
                IEnumerable<ReconcileClaimDto> result = await ExecuteQueryAsync<ReconcileClaimDto>(storedProcedure, parameters);


                return result;

            }
            catch (Exception exception)
            {
                var parametros = new
                {
                    Tipo = Tipo
                };
                _errorManager.LogError(exception, "ClaimRepository.GetReconcileClaims", parametros);
                throw;
            }
        }

        public async Task<IEnumerable<HeaderClaimDto>> getHeaderClaims()
        {
            try
            {
                DynamicParameters parameters = new DynamicParameters();
                string storedProcedure = "";// SpNamesDB.GET_HEADER_CLAIMS JK;
                IEnumerable<HeaderClaimDto> result = await ExecuteQueryAsync<HeaderClaimDto>(storedProcedure, parameters);
                return result;

            }
            catch (Exception exception)
            {
                var parametros = new { };
                _errorManager.LogError(exception, "warranty.sps_TEAPG_GetClaimsRecon", parametros);
                throw;
            }
        }

        public async Task<IEnumerable<ReconcileClaimDto>> getDetClaims()
        {
            try
            {
                DynamicParameters parameters = new DynamicParameters();
                string storedProcedure = ""; // SpNamesDB.GET_HEADER_CLAIMS JK;
                IEnumerable<ReconcileClaimDto> result = await ExecuteQueryAsync<ReconcileClaimDto>(storedProcedure, parameters);
                return result;

            }
            catch (Exception exception)
            {
                var parametros = new { };
                _errorManager.LogError(exception, "warranty.sps_TEAPG_GetClaimsRecon", parametros);
                throw;
            }
        }

        public async Task<ReconcileDto> GetReconcileDataAsync()
        {
            try
            {
                DynamicParameters parameters = new DynamicParameters();
                dynamic result = await ExecuteQueryMultipleAsync(""/*SpNamesDB.GET_HEADER_CLAIMS JK*/, null);

                var headers = result.Read<Headerdto>();
                var claims = result.Read<ReconcileClaim>();

                return new ReconcileDto
                {
                    Header = headers,
                    ReconcileClaim = claims
                };
            }
            catch (Exception exception)
            {
                var parametros = new { };
                _errorManager.LogError(exception, "ClaimRepository.GetReconcileDataAsync", parametros);
                throw;
            }
        }

        public async Task<ReconcileDto> GetReconcileDataAsyncfilt(int DealerID, int BranchID, int EstatusID, int Year, int SemanaID, int WcID)
        {
            try
            {
                DynamicParameters parameters = new DynamicParameters();
                if (DealerID > 0) {
                    parameters.Add("@cd_Dealer", DealerID, DbType.Int32, ParameterDirection.Input);
                }
                if (BranchID > 0)
                {
                    parameters.Add("@cd_Branch", BranchID, DbType.Int32, ParameterDirection.Input);
                }
                if (EstatusID > 0)
                {
                    parameters.Add("@cd_Status", EstatusID, DbType.Int32, ParameterDirection.Input);
                }
                if(Year> 0)
                {
                    parameters.Add("@Year", Year, DbType.Int32, ParameterDirection.Input);
                }
                if (SemanaID > 0)
                {
                    parameters.Add("@cd_Week", SemanaID, DbType.Int32, ParameterDirection.Input);
                }
                if (WcID > 0)
                {
                    parameters.Add("@cd_Wc", WcID, DbType.Int32, ParameterDirection.Input);
                }

                dynamic result = await ExecuteQueryMultipleAsync(SpNamesDB.GET_RECONCILIATION_TO_APPROVE, parameters);
                
                var headers = result.Read<Headerdto>();
                var claims = result.Read<ReconcileClaim>();

                return new ReconcileDto
                {
                    Header = headers,
                    ReconcileClaim = claims
                };
            }
            catch (Exception exception)
            {
                var parametros = new { };
                _errorManager.LogError(exception, "reconciliation.GetReconcileDataAsyncfilt", parametros);
                throw;
            }
        }
        public async Task<ReconcileDto> GetCertifyClaims(int DealerID, int BranchID, int EstatusID, int Year, int SemanaID, int WcID)
        {
            try
            {
                DynamicParameters parameters = new DynamicParameters();
                if (DealerID > 0)
                {
                    parameters.Add("@cd_Dealer", DealerID, DbType.Int32, ParameterDirection.Input);
                }
                if (BranchID > 0)
                {
                    parameters.Add("@cd_Branch", BranchID, DbType.Int32, ParameterDirection.Input);
                }
                if (EstatusID > 0)
                {
                    parameters.Add("@cd_Status", EstatusID, DbType.Int32, ParameterDirection.Input);
                }
                if (Year > 0)
                {
                    parameters.Add("@Year", Year, DbType.Int32, ParameterDirection.Input);
                }
                if (SemanaID > 0)
                {
                    parameters.Add("@cd_Week", SemanaID, DbType.Int32, ParameterDirection.Input);
                }
                if (WcID > 0)
                {
                    parameters.Add("@cd_Wc", WcID, DbType.Int32, ParameterDirection.Input);
                }

                dynamic result = await ExecuteQueryMultipleAsync(SpNamesDB.GET_CERTIFY_CLAIMS, parameters);

                var headers = result.Read<Headerdto>();
                var claims = result.Read<ReconcileClaim>();

                return new ReconcileDto
                {
                    Header = headers,
                    ReconcileClaim = claims
                };
            }
            catch (Exception exception)
            {
                var parametros = new { };
                _errorManager.LogError(exception, "reconciliation.GetCertifyClaims", parametros);
                throw;
            }
        }

        public async Task<NoReconcileClaimsDto> GetNoReconcileClaims()
        {
            try
            {
                    DynamicParameters parameters = new DynamicParameters();
                

                dynamic result = await ExecuteQueryMultipleAsync(SpNamesDB.GET_NO_RECONCILE, parameters);

                var FacturasNoCon = result.Read<FacturasNoCon>();
                var ReclamosNoCon = result.Read<ReclamosNoCon>();

                return new NoReconcileClaimsDto
                {
                    FacturasNoCon = FacturasNoCon,
                    ReclamosNoCon = ReclamosNoCon
                };
            }
            catch (Exception exception)
            {
                var parametros = new { };
                _errorManager.LogError(exception, "reconciliation.GetNoReconcileClaims", parametros);
                throw;
            }
        }

        public async Task<ExecutionResponse> ApproveReject(int ID, int EstatusID, string UserID, int Motivo, string Descripcion)
        {
            ExecutionResponse response = new ExecutionResponse();
            try
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@cd_Claim", ID, DbType.Int32, ParameterDirection.Input);
                parameters.Add("@cd_Status", EstatusID, DbType.Int32, ParameterDirection.Input);
                parameters.Add("@UserID", UserID, DbType.String, ParameterDirection.Input);
                parameters.Add("@reasonID", Motivo, DbType.Int32, ParameterDirection.Input);
                parameters.Add("@Description", Descripcion, DbType.String, ParameterDirection.Input);

                string storedProcedure = SpNamesDB.SET_APPROVE_REJECT;
                await ExecuteNonQueryAsync(storedProcedure, parameters);
                response.Success = true;
                return response;
            }
            catch (Exception exception)
            {
                var parametros = new
                {
                    ID = ID,
                    EstatusID = EstatusID,
                    UserID = UserID,
                };
                _errorManager.LogError(exception, "ClaimRepository.ApproveReject", parametros);
                throw;
            }
        }

        public async Task<ExecutionResponse> ApproveRejectReconcile(int ID, string UserID, int Invoice)
        {
            ExecutionResponse response = new ExecutionResponse();
            try
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@cd_DealerWeekData", ID, DbType.Int32, ParameterDirection.Input);
                parameters.Add("@UserID", UserID, DbType.String, ParameterDirection.Input);
                parameters.Add("@cd_Invoice", Invoice, DbType.Int32, ParameterDirection.Input);

                string storedProcedure = SpNamesDB.SET_APPROVE_REJECT_RECONCILE;
                await ExecuteNonQueryAsync(storedProcedure, parameters);
                response.Success = true;
                return response;
            }
            catch (Exception exception)
            {
                var parametros = new
                {
                    ID = ID,
                    UserID = UserID,
                    Invoice = Invoice,
                };
                _errorManager.LogError(exception, "ClaimRepository.ApproveRejectReconcile", parametros);
                throw;
            }
        }

        public async Task<IEnumerable<ReclamosNoCondto>> GetNoReconcileClaims(int DealerID, int Year, int WC, int Week)
        {
            try
            {
                DynamicParameters parameters = new DynamicParameters();
                if(DealerID > 0)
                {
                    parameters.Add("@Dealer", DealerID, DbType.Int32, ParameterDirection.Input);
                }
                if (Year > 0)
                {
                    parameters.Add("@Year", Year, DbType.Int32, ParameterDirection.Input);
                }
                if (WC > 0)
                {
                    parameters.Add("@WC", WC, DbType.Int32, ParameterDirection.Input);
                }
                if (Week > 0)
                {
                    parameters.Add("@Week", Week, DbType.Int32, ParameterDirection.Input);
                }
                string storedProcedure = SpNamesDB.GET_NO_RECONCILE_FAC;
                IEnumerable<ReclamosNoCondto> result = await ExecuteQueryAsync<ReclamosNoCondto>(storedProcedure, parameters);
                return result;
            }
            catch (Exception exception)
            {
                var parametros = new { };
                _errorManager.LogError(exception, "reconciliation.sps_TEAPG_GetClaimsNoRecon", parametros);
                throw;
            }
        }

        public async Task<IEnumerable<NotificationsDto>> GetNotifications(int cd_Notifications, int cd_Periodicity, int cd_Dealer)
        {
            try
            {
                DynamicParameters parameters = new DynamicParameters();
                if (cd_Notifications > 0)
                {
                    parameters.Add("@cd_Notifications", cd_Notifications, DbType.Int32, ParameterDirection.Input);
                }
                if (cd_Periodicity > 0)
                {
                    parameters.Add("@cd_Periodicity", cd_Periodicity, DbType.Int32, ParameterDirection.Input);
                }
                if (cd_Dealer > 0)
                {
                    parameters.Add("@cd_Dealer", cd_Dealer, DbType.Int32, ParameterDirection.Input);
                }
                string storedProcedure = SpNamesDB.GET_NOTIFICATIONS;
                IEnumerable<NotificationsDto> result = await ExecuteQueryAsync<NotificationsDto>(storedProcedure, parameters);
                return result;
            }
            catch (Exception exception)
            {
                var parametros = new { };
                _errorManager.LogError(exception, "reconciliation.sps_TEAPG_GetClaimsNoRecon", parametros);
                throw;
            }
        }

        public async Task<IEnumerable<FacturasNoCondto>> GetNoReconcileFac(int DealerID, int Year)
        {
            try
            {
                DynamicParameters parameters = new DynamicParameters();
                if (DealerID > 0)
                {
                    parameters.Add("@DealerID", DealerID, DbType.Int32, ParameterDirection.Input);
                }
                if (Year > 0)
                {
                    parameters.Add("@Year", Year, DbType.Int32, ParameterDirection.Input);
                }
                string storedProcedure = SpNamesDB.GET_NO_RECONCILE;
                IEnumerable<FacturasNoCondto> result = await ExecuteQueryAsync<FacturasNoCondto>(storedProcedure, parameters);
                return result;

            }
            catch (Exception exception)
            {
                var parametros = new
                {
                    DealerID = DealerID,
                    Year = Year
                };
                _errorManager.LogError(exception, "reconciliation.sps_TEAPG_GetClaimsNoRecon", parametros);
                throw;
            }
        }

        public async Task<ExecutionResponse> ApproveRejectManualReconcile(int IDFact, string IDRec)
        {
            ExecutionResponse response = new ExecutionResponse();
            try
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@InvoiceID", IDFact, DbType.Int32, ParameterDirection.Input);
                parameters.Add("@Claims", IDRec, DbType.String, ParameterDirection.Input);
                parameters.Add("@NoClaims", IDRec.Split(',').ToList().Count, DbType.Int32, ParameterDirection.Input);

                string storedProcedure = SpNamesDB.SET_MANUAL_RECONCILIATION;
                await ExecuteNonQueryAsync(storedProcedure, parameters);
                response.Success = true;
                return response;
            }
            catch (Exception exception)
            {
                var parametros = new
                {
                    IDFact = IDFact,
                    IDRec = IDRec,
                };
                _errorManager.LogError(exception, "reconciliation.sps_TEAPG_SetClaimsNoRecon", parametros);
                throw;
            }
        }

        public async Task<ExecutionResponse> ApproveReconcile(int ID, string UserID)
        {
            ExecutionResponse response = new ExecutionResponse();
            try
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@cd_Conciliation", ID, DbType.Int32, ParameterDirection.Input);
                parameters.Add("@UserID", UserID, DbType.String, ParameterDirection.Input);

                string storedProcedure = SpNamesDB.SET_APPROVE_RECONCILE;
                await ExecuteNonQueryAsync(storedProcedure, parameters);
                response.Success = true;
                return response;
            }
            catch (Exception exception)
            {
                var parametros = new
                {
                    ID = ID,
                    UserID = UserID,
                };
                _errorManager.LogError(exception, "ClaimRepository.GetReconcileClaims", parametros);
                throw;
            }
        }

        public async Task<ExecutionResponse> ApproveCertifyAccount(int ID, string UserID)
        {
            ExecutionResponse response = new ExecutionResponse();
            try
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@cd_Conciliation", ID, DbType.Int32, ParameterDirection.Input);
                parameters.Add("@UserID", UserID, DbType.String, ParameterDirection.Input);

                string storedProcedure = SpNamesDB.SET_APPROVE_CERTFY;
                await ExecuteNonQueryAsync(storedProcedure, parameters);
                response.Success = true;
                return response;
            }
            catch (Exception exception)
            {
                var parametros = new
                {
                    ID = ID,
                    UserID = UserID,
                };
                _errorManager.LogError(exception, "ClaimRepository.GetReconcileClaims", parametros);
                throw;
            }
        }

        public async Task<ExecutionResponse> ReportClaimInvoice(ReportClaimInvoiceDto item, int processType, string UserID, int recordCount, int isStart, int isEnd)
        {
            ExecutionResponse response = new ExecutionResponse();

            try
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@cd_Claim", item.cd_DealerWeekData, DbType.Int32, ParameterDirection.Input);
                parameters.Add("@nu_IdPortal", item.IdPortal, DbType.Int32, ParameterDirection.Input);
                parameters.Add("@tx_Invoice", item.Invoice, DbType.String, ParameterDirection.Input);
                parameters.Add("@tx_Acuse", item.Acuse, DbType.String, ParameterDirection.Input);
                parameters.Add("@nb_User", UserID, DbType.String, ParameterDirection.Input);
                parameters.Add("@cd_ProcessType", processType, DbType.Int32, ParameterDirection.Input);

                parameters.Add("@tx_FileName", item.File, DbType.String, ParameterDirection.Input);
                parameters.Add("@nu_RecordCount", recordCount, DbType.Int32, ParameterDirection.Input);
                parameters.Add("@isStart", isStart, DbType.Int32, ParameterDirection.Input);
                parameters.Add("@isEnd", isEnd, DbType.Int32, ParameterDirection.Input);


                string storedProcedure = SpNamesDB.SET_REPORT_INVOICE_TO_CLAIM_FILE;

                await ExecuteNonQueryAsync(storedProcedure, parameters);

                response.Success = true;
                return response;
            }
            catch (Exception ex)
            {
                var parametros = new
                {
                    cd_DealerWeekData = item.cd_DealerWeekData,
                    IdPortal = item.IdPortal,
                    Invoice = item.Invoice,
                    Acuse = item.Acuse,
                    UserID = UserID
                };
                _errorManager.LogError(ex, "ClaimRepository.ReportClaimInvoice", parametros);
                throw new Exception(ex.Message);
            }
        }

        public async Task<ExecutionResponse> ReportClaimInvoice(ReportClaimInvoiceDto item, int processType, string UserID)
        {
            ExecutionResponse response = new ExecutionResponse();

            try
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@cd_Claim", item.cd_DealerWeekData, DbType.Int32, ParameterDirection.Input);
                parameters.Add("@nu_IdPortal", item.IdPortal, DbType.Int32, ParameterDirection.Input);
                parameters.Add("@tx_Invoice", item.Invoice, DbType.String, ParameterDirection.Input);
                parameters.Add("@tx_Acuse", item.Acuse, DbType.String, ParameterDirection.Input);
                parameters.Add("@nb_User", UserID, DbType.String, ParameterDirection.Input);
                parameters.Add("@cd_ProcessType", processType, DbType.Int32, ParameterDirection.Input);
                parameters.Add("@subtotal", item.Subtotal, DbType.Double, ParameterDirection.Input);


                string storedProcedure = SpNamesDB.SET_REPORT_INVOICE_TO_CLAIM_ONE;

                await ExecuteNonQueryAsync(storedProcedure, parameters);

                response.Success = true;
                return response;
            }
            catch (Exception ex)
            {
                var parametros = new
                {
                    cd_DealerWeekData = item.cd_DealerWeekData,
                    IdPortal = item.IdPortal,
                    Invoice = item.Invoice,
                    Acuse = item.Acuse,
                    UserID = UserID
                };
                _errorManager.LogError(ex, "ClaimRepository.ReportClaimInvoice", parametros);
                throw new Exception(ex.Message);
            }
        }

        public async Task<FileProcessDto> getFileProcess(string fileName)
        {
            FileProcessDto itemDto = new FileProcessDto();
            itemDto.Success = false;
            try
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@tx_FileName", fileName, DbType.String, ParameterDirection.Input);

                string storedProcedure = SpNamesDB.GET_FILE_PROCESS_LOG;
                itemDto = await ExecuteQueryFirstOrDefaultAsync<FileProcessDto>(storedProcedure, parameters);
                if (itemDto == null)
                {
                    itemDto = new FileProcessDto();
                    itemDto.Success = false;
                }
                else
                {
                    itemDto.Success = true;
                }
                return itemDto;
            }
            catch (Exception ex)
            {
                var parametros = new
                {
                    fileName = fileName
                };
                _errorManager.LogError(ex, "ClaimRepository.getFileProcess", parametros);
                throw new Exception(ex.Message);
            }
        }


        public async Task<IEnumerable<ClaimDto>> getClaimsInformadosHoy(string UserID)
        {
            try
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@UserID", UserID, DbType.String, ParameterDirection.Input);

                string storedProcedure = SpNamesDB.GET_REPORT_INVOICES_TODAY;
                IEnumerable<ClaimDto> result = await ExecuteQueryAsync<ClaimDto>(storedProcedure, parameters);
                return result;

            }
            catch (Exception exception)
            {
                var parametros = new
                {
                    UserID = UserID
                };
                _errorManager.LogError(exception, "ClaimRepository.getClaimsInformadosHoy", parametros);
                throw;
            }
        }

        public async Task<IEnumerable<WarrantyCodeDto>> GetWarrantyCodes()
        {
            try
            {
                DynamicParameters parameters = new DynamicParameters();
                IEnumerable<WarrantyCodeDto> result = await ExecuteQueryAsync<WarrantyCodeDto>(SpNamesDB.GET_WARRANTY_CODE, parameters);
                return result;
            }
            catch (Exception exception)
            {
                _errorManager.LogError(exception, "ClaimRepository.GetWarrantyCodes");
                throw;
            }
        }

        public async Task<ExecutionResponse> UpdateAccountWarrantyCode(int id, string account, string userID)
        {
            ExecutionResponse response = new ExecutionResponse();

            try
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@id", id, DbType.Int32, ParameterDirection.Input);
                parameters.Add("@Account", account, DbType.String, ParameterDirection.Input);
                parameters.Add("@UserID", userID, DbType.String, ParameterDirection.Input);

                await ExecuteNonQueryAsync(SpNamesDB.UPDATE_ACCOUNT_WARRANTY_CODE, parameters);

                response.Success = true;
                return response;
            }
            catch (Exception ex)
            {
                var parametros = new
                {
                    id = id,
                    IdPortal = account,
                    userID = userID
                };
                _errorManager.LogError(ex, "ClaimRepository.UpdateAccountWarrantyCode", parametros);
                throw new Exception(ex.Message);
            }
        }

        public async Task<ExecutionResponse> InsrtNotification(int NotificationID, string UserCreates, int Dealer, string UserID)
        {
            ExecutionResponse response = new ExecutionResponse();
            try
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@cd_Notification", NotificationID, DbType.Int32, ParameterDirection.Input);
                parameters.Add("@nb_UserCreated", UserCreates, DbType.String, ParameterDirection.Input);
                parameters.Add("@cd_Dealer", Dealer, DbType.Int32, ParameterDirection.Input);
                parameters.Add("@nb_Userid", UserID, DbType.String, ParameterDirection.Input);

                string storedProcedure = SpNamesDB.SET_INSERT_NOTIFICATION;
                await ExecuteNonQueryAsync(storedProcedure, parameters);
                response.Success = true;
                return response;
            }
            catch (Exception exception)
            {
                var parametros = new
                {
                    NotificationID = NotificationID,
                    UserCreates = UserCreates,
                    Dealer = Dealer,
                    UserID = UserID
                };
                _errorManager.LogError(exception, "ClaimRepository.InsrtNotification", parametros);
                throw;
            }
        }

        public async Task<IEnumerable<ClaimTrafficLightDto>> GetClaimTrafficLight()
        {
            try
            {
                IEnumerable<ClaimTrafficLightDto> result = await ExecuteQueryAsync<ClaimTrafficLightDto>("catalog.sps_ClaimTrafficLight", null);
                return result;
            }
            catch (Exception exception)
            {
                _errorManager.LogError(exception, "ClaimRepository.GetClaimTrafficLight");
                throw;
            }
        }

        public async Task<IEnumerable<ClaimInvoiceDto>> GetReconcileApproved()
        {
            try
            {
                DynamicParameters parameters = new DynamicParameters();
                dynamic result = await ExecuteQueryMultipleAsync("reconciliation.sps_TEAPG_GetClaimsReconApproved", null);

                List<ClaimInvoiceDto> list = result.Read<ClaimInvoiceDto>();
                List<DetailClaimInvoiceDto> details = result.Read<DetailClaimInvoiceDto>();

                foreach(ClaimInvoiceDto header in list)
                {
                    List<DetailClaimInvoiceDto> _details = details.Where(c=> c.ID == header.ID).ToList();
                    header.Details = _details;
                }

                return list;
                
            }
            catch (Exception exception)
            {
                var parametros = new { };
                _errorManager.LogError(exception, "reconciliation.GetReconcileApproved", parametros);
                throw;
            }
        }

        public async Task<IEnumerable<LayoutDto>> GetLayout()
        {
            try
            {
                IEnumerable<LayoutDto> result = await ExecuteQueryAsync<LayoutDto>(SpNamesDB.GET_LINES_FOR_LAYOUT, null);
                return result;
            }
            catch (Exception exception)
            {
                _errorManager.LogError(exception, "ClaimRepository.GetLayout");
                throw;
            }
        }

        public async Task<ExecutionResponse> UpdateFileReconciliation(int id, string userId, string file)
        {
            ExecutionResponse response = new ExecutionResponse();
            try
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@cd_Conciliation", id, DbType.Int32, ParameterDirection.Input);
                parameters.Add("@File", file, DbType.String, ParameterDirection.Input);
                parameters.Add("@UserID", userId, DbType.String, ParameterDirection.Input);
                await ExecuteNonQueryAsync(SpNamesDB.CREATE_LAYOUT_FILE, parameters);

                response.Success = true;
                return response;
            }
            catch (Exception ex)
            {
                var parametros = new
                {
                    id = id,
                    file = file,
                    userId = userId
                };
                _errorManager.LogError(ex, "ClaimRepository.UpdateAccountWarrantyCode", parametros);
                throw new Exception(ex.Message);
            }
        }

        public async Task<ExecutionResponse> UpdateNotificarion(int id)
        {
            ExecutionResponse response = new ExecutionResponse();
            try
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@cd_Notification", id, DbType.Int32, ParameterDirection.Input);
                await ExecuteNonQueryAsync(SpNamesDB.UPDATE_nOTIFICACION, parameters);

                response.Success = true;
                return response;
            }
            catch (Exception ex)
            {
                var parametros = new
                {
                    id = id
                };
                _errorManager.LogError(ex, "ClaimRepository.UpdateNotificarion", parametros);
                throw new Exception(ex.Message);
            }
        }

        public async Task<ExecutionResponse> ActualizaNotificaciones(int NotificationSettingsID, int NotificationID, int Dealer, string UserID)
        {
            ExecutionResponse response = new ExecutionResponse();
            try
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@cd_NotificationSetting", NotificationSettingsID, DbType.Int32, ParameterDirection.Input);
                parameters.Add("@cd_Notification", NotificationID, DbType.Int32, ParameterDirection.Input);
                parameters.Add("@cd_Dealer", Dealer, DbType.Int32, ParameterDirection.Input);
                parameters.Add("@@nb_Userid", UserID, DbType.String, ParameterDirection.Input);
                await ExecuteNonQueryAsync(SpNamesDB.ACTUALIZA_NOTIFICACION, parameters);

                response.Success = true;
                return response;
            }
            catch (Exception ex)
            {
                var parametros = new
                {
                };
                _errorManager.LogError(ex, "ClaimRepository.ActualizaNotificaciones", parametros);
                throw new Exception(ex.Message);
            }
        }

        public async Task<IEnumerable<NotificationUpdateDto>> GetNotificacionesByID(int NotificationSettingsID)
        {
            try
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@cd_Notification", NotificationSettingsID, DbType.Int32, ParameterDirection.Input);
                IEnumerable<NotificationUpdateDto> result = await ExecuteQueryAsync<NotificationUpdateDto>(SpNamesDB.GET_NOTIFICATIONBYID, parameters);
                return result;
            }
            catch (Exception exception)
            {
                _errorManager.LogError(exception, "ClaimRepository.GetLayout");
                throw;
            }
        }

        public async Task<ExecutionResponse> ApproveClaimByAdmin(int id, int estatusID, string userID, int reasonID, string comentario)
        {
            ExecutionResponse response = new ExecutionResponse();
            try
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@cd_Claim", id, DbType.Int32, ParameterDirection.Input);
                parameters.Add("@cd_Status", estatusID, DbType.Int32, ParameterDirection.Input);
                parameters.Add("@UserID", userID, DbType.String, ParameterDirection.Input);
                parameters.Add("@reasonID", reasonID, DbType.Int32, ParameterDirection.Input);
                parameters.Add("@Comentario", comentario, DbType.String, ParameterDirection.Input);

                string storedProcedure = SpNamesDB.SET_APPROVE_CLAIM_BY_ADMIN;
                await ExecuteNonQueryAsync(storedProcedure, parameters);
                response.Success = true;
                return response;
            }
            catch (Exception exception)
            {
                var parametros = new
                {
                    id = id,
                    estatusID = estatusID,
                    userID = userID,
                    reasonID = reasonID,
                    comentario = comentario
                };
                _errorManager.LogError(exception, "ClaimRepository.ApproveClaimByAdmin", parametros);
                throw;
            }
        }

        public async Task<IEnumerable<ClaimDto>> getClaimsToConvert(int dealerID, int branchID, int estatusID, int yearID, int semanaID, string userID)
        {
            try
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@cd_Dealer", dealerID, DbType.Int32, ParameterDirection.Input);
                parameters.Add("@cd_Branch", branchID, DbType.Int32, ParameterDirection.Input);
                parameters.Add("@cd_Year", yearID, DbType.Int32, ParameterDirection.Input);
                parameters.Add("@cd_Week", semanaID, DbType.Int32, ParameterDirection.Input);
                parameters.Add("@cd_Status", estatusID, DbType.Int32, ParameterDirection.Input);
                parameters.Add("@UserID", userID, DbType.String, ParameterDirection.Input);

                string storedProcedure = SpNamesDB.GET_CLAIMS_TO_CONVERT;
                IEnumerable<ClaimDto> result = await ExecuteQueryAsync<ClaimDto>(storedProcedure, parameters);
                return result;

            }
            catch (Exception exception)
            {
                var parametros = new
                {
                    DealerID = dealerID,
                    BranchID = branchID,
                    EstatusID = estatusID,
                    SemanaID = semanaID,
                    UserID = userID
                };
                _errorManager.LogError(exception, "ClaimsRepository.getClaimsToConvert", parametros);
                throw;
            }
        }

        public async Task<ExecutionResponse> ConvertUSDToMXN(int id, string userID, double tipoCambio, string fuente)
        {
            ExecutionResponse response = new ExecutionResponse();
            try
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@cd_Claim", id, DbType.Int32, ParameterDirection.Input);
                parameters.Add("@UserID", userID, DbType.String, ParameterDirection.Input);
                parameters.Add("@TipoCambio", tipoCambio, DbType.Double, ParameterDirection.Input);
                parameters.Add("@Fuente", fuente, DbType.String, ParameterDirection.Input);

                string storedProcedure = SpNamesDB.SET_CONVERT_USD_TO_MXN;
                await ExecuteNonQueryAsync(storedProcedure, parameters);
                response.Success = true;
                return response;
            }
            catch (Exception exception)
            {
                var parametros = new
                {
                    id = id,
                    userID = userID,
                    tipoCambio = tipoCambio,
                    fuente = fuente
                };
                _errorManager.LogError(exception, "ClaimRepository.ConvertUSDToMXN", parametros);
                throw;
            }
        }

        public async Task<IEnumerable<ConvertedClaimDto>> getConvertedClaims(int dealerID, int branchID, int estatusID, int yearID, int semanaID, string userID)
        {
            try
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@cd_Dealer", dealerID, DbType.Int32, ParameterDirection.Input);
                parameters.Add("@cd_Branch", branchID, DbType.Int32, ParameterDirection.Input);
                parameters.Add("@cd_Year", yearID, DbType.Int32, ParameterDirection.Input);
                parameters.Add("@cd_Week", semanaID, DbType.Int32, ParameterDirection.Input);
                parameters.Add("@cd_Status", estatusID, DbType.Int32, ParameterDirection.Input);
                parameters.Add("@UserID", userID, DbType.String, ParameterDirection.Input);

                string storedProcedure = SpNamesDB.GET_CONVERTED_CLAIMS;
                IEnumerable<ConvertedClaimDto> result = await ExecuteQueryAsync<ConvertedClaimDto>(storedProcedure, parameters);
                return result;

            }
            catch (Exception exception)
            {
                var parametros = new
                {
                    DealerID = dealerID,
                    BranchID = branchID,
                    EstatusID = estatusID,
                    SemanaID = semanaID,
                    UserID = userID
                };
                _errorManager.LogError(exception, "ClaimsRepository.getConvertedClaims", parametros);
                throw;
            }
        }

        public async Task<NotificacionLayoutDto> getNotificacionLayout()
        {
            try
            {
                string storedProcedure = SpNamesDB.GET_NOTIFICACION_LAYOUT;
                NotificacionLayoutDto result = await ExecuteQueryFirstOrDefaultAsync<NotificacionLayoutDto>(storedProcedure, null);
                return result;

            }
            catch (Exception exception)
            {
                _errorManager.LogError(exception, "ClaimsRepository.getConvertedClaims", null);
                throw;
            }
        }
    }
}
