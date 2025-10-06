using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.SqlClient;

namespace Navistar.Model.Response.Warranty
{
    public class ReconcileDto
    {
        public List<Headerdto> Header { get; set; }
        public List<ReconcileClaim> ReconcileClaim { get; set; }

        public ReconcileDto() { 
            Header = new List<Headerdto>();
            ReconcileClaim = new List<ReconcileClaim>();
        }
    }

    public class Headerdto
    {
        public int ID { get; set; }
        public int Claims { get; set; }
        public string Country { get; set; }
        public int Year { get; set; }
        public string GFX { get; set; }
        public string Dealer { get; set; }
        public string Branch { get; set; }
        public string WC { get; set; }
        public string Account { get; set; }
        public double Subtotal { get; set; }
        public double Iva { get; set; }
        public double Total { get; set; }
        public int cd_Factura { get; set; }
        public int Invoice { get; set; }
        public string Serie { get; set; }
        public string Estatus { get; set; }
        public int cd_Warranty_Code { get; set; }
        public int cd_Status { get; set; }
    }

    public class ReconcileClaim
    {
        public int ID { get; set; }
        public string Country { get; set; }
        public string ProcessDate { get; set; }
        public int Year { get; set; }
        public int WeekYear { get; set; }
        public string WeekMonthYear { get; set; }
        public string Claim { get; set; }
        public string VIN { get; set; }
        public string GFX { get; set; }
        public string Dealer { get; set; }
        public string Branch { get; set; }
        public string Description { get; set; }
        public string WC { get; set; }
        public string WCDescription { get; set; }
        public string Account { get; set; }
        public double Iva { get; set; }
        public double Subtotal { get; set; }
        public double Total { get; set; }
        public string Status { get; set; }
        public int Active { get; set; }
        public string st_possibleexport { get; set; }
        public string st_Export { get; set; }
        public string FamilyModel { get; set; }
        public string NounDescription { get; set; }
        public string Serie { get; set; }
        public int Factura { get; set; }


    }
}


  