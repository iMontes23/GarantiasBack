using System;
using System.Collections.Generic;
using System.Text;

namespace Navistar.Model.Response.Warranty
{
    public class NoReconcileClaimsDto
    {
        public List<FacturasNoCon> FacturasNoCon { get; set; }
        public List<ReclamosNoCon> ReclamosNoCon { get; set; }

        public NoReconcileClaimsDto()
        {
            FacturasNoCon = new List<FacturasNoCon>();
            ReclamosNoCon = new List<ReclamosNoCon>();
        }
    }

    public class FacturasNoCon
    {
        public int ID { get; set; }
        public string Serie { get; set; }
        public string Folio { get; set; }
        public int Empresa { get; set; }
        public int Proveedor { get; set; }
        public double iva { get; set; }
        public double subtotal { get; set; }
        public double Total { get; set; }
        public string Fecha { get; set; }
        public string Uuid { get; set; }
        public string Concepto { get; set; }
        public string OrdenCompra { get; set; }
        public string FechaAlta { get; set; }
        public string FechaPlanPago { get; set; }
        public string Dealer { get; set; }
        public int Year { get; set; }
        public string Referencia { get; set; }
        public int ID_FacOrig { get; set; }
        public string FechaCreacion { get; set; }
        public string Estatus { get; set; }
        public int cd_Status { get; set; }
    }

    public class ReclamosNoCon
    {
        public int ID { get; set; }
        public string Claims { get; set; }
        public string Country { get; set; }
        public int Year { get; set; }
        public int Week { get; set; }
        public string GFX { get; set; }
        public string Dealer { get; set; }
        public int cd_Branch { get; set; }
        public string Branch { get; set; }
        public string WC { get; set; }
        public double Subtotal { get; set; }
        public double Iva { get; set; }
        public double total { get; set; }
        public string Estatus { get; set; }
        public int cd_Warranty_Code { get; set; }
        public int cd_Status { get; set; }
        public string Vin { get; set; }
        public string Descripcion { get; set; }

    }
}
