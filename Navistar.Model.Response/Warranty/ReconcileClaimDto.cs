using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.SqlClient;

namespace Navistar.Model.Response.Warranty
{
    public class ReconcileClaimDto
    {
        public int ID { get; set; }
        public string Country { get; set; }
        public string ProcessDate { get; set; }
        public int Year { get; set; }
        public int WeekYear { get; set; }
        public string WeekMonthYear {  get; set; }
        public string Claim { get; set; }
        public string VIN { get; set; }
        public string GFX {  get; set; }
        public string Dealer {  get; set; }
        public string cd_Branch { get; set; }
        public string Branch {  get; set; }
        public string Description {  get; set; }
        public string WC {  get; set; }
        public string Account {  get; set; }
        public double Iva { get; set; }
        public double Total { get; set; }
        public string Status { get; set; }
        public int Active { get; set; }
    }

}


  