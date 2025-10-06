using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.SqlClient;

namespace Navistar.Model.Response.Warranty
{
    public class ClaimDto
    {
        public int ID { get; set; }
        public string Country { get; set; }
        public string ProcessDate { get; set; }
        public int Year { get; set; }
        public int Month { get; set; }
        public int WeekYear { get; set; }
        public int WeekMonth { get; set; }
        public string WeekMonthYear {  get; set; }
        public string Claim { get; set; }
        public string VIN { get; set; }
        public string GFX {  get; set; }
        public string Dealer {  get; set; }
        public string cd_Branch { get; set; }
        public string Branch {  get; set; }
        public string Description {  get; set; }
        public string WC {  get; set; }
        public double Subtotal { get; set; }
        public double Iva { get; set; }
        public double Total { get; set; }
        public string Status { get; set; }
        public int IdPortal { get; set; }
        public string Factura { get; set; }
        public string Acuse { get; set; }
        public string Reason { get; set; }
        public string DescriptionReason { get; set; }
        public int DiasTranscurridos { get; set; }
        public string Semaforo { get; set; }
        public string Color {  get; set; }
        public int cd_Status { get; set; }
        public int EsProcesable { get; set; }

    }

    public class  ResumeClaimDto
    {
        public string WC { get; set; }
        public double Subtotal { get; set; }
        public double Iva { get; set; }
        public double Total { get; set; }
    }
}


