namespace Navistar.Model.common.DTO.Warranty
{
    public class ReportClaimInvoiceDto
    {
        public int cd_ClaimInvoice {  get; set; }
        public int cd_DealerWeekData { get; set; }
        public int IdPortal { get; set; }
        public string Invoice { get; set; }
        public string Acuse { get; set; }
        public string File { get; set; }
        public double Subtotal { get; set; }
    }
}
