using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.SqlClient;

namespace Navistar.Model.Response.Warranty
{
    public class HeaderClaimDto
    {
        public int ID { get; set; }
        public int Claims { get; set; }
        public string Country { get; set; }
        public int Year { get; set; }
        public string GFX { get; set; }
        public string Dealer { get; set; }
        public string cd_Branch { get; set; }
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
    }

}


  