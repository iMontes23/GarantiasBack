using System;
using System.Collections.Generic;
using System.Security.Claims;

namespace Navistar.Model.Response.Warranty
{
    public class ClaimInvoiceDto
    {
        public int ID { get; set; } // cd_Conciliacion
        public int Claims { get; set; } // nu_Claims
        public string Country { get; set; }
        public int Year { get; set; }
        public string GFX { get; set; }
        public string Dealer { get; set; }
        public int Cd_Branch { get; set; }
        public string Branch { get; set; }
        public string WC { get; set; } // nb_warranty_code
        public string Account { get; set; }
        public decimal Subtotal { get; set; }
        public decimal Iva { get; set; }
        public decimal Total { get; set; }
        public int Cd_Factura { get; set; }
        public int cd_Status { get; set; }
        public string Invoice { get; set; } // nu_Folio
        public string Serie { get; set; }
        public string Estatus { get; set; }
        public List<DetailClaimInvoiceDto> Details { get; set; }
    }


    public class DetailClaimInvoiceDto
    {
        public int ID { get; set; } // cd_Conciliacion 
        public string Country { get; set; }
        public string ProcessDate { get; set; }
        public int Year { get; set; }
        public int WeekYear { get; set; }
        public string WeekMonthYear { get; set; }
        public string Claim { get; set; }
        public string VIN { get; set; }
        public string GFX { get; set; }
        public string Dealer { get; set; }
        public int Cd_Branch { get; set; }
        public string Branch { get; set; }
        public string Description { get; set; }
        public string WC { get; set; }
        public string Account { get; set; }
        public decimal Iva { get; set; }
        public decimal Total { get; set; }
        public string Status { get; set; }
        public bool Active { get; set; }
    }
}
