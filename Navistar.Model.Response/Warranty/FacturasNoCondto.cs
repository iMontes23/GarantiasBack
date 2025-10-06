using System;
using System.Collections.Generic;
using System.Text;

namespace Navistar.Model.Response.Warranty
{
    public class FacturasNoCondto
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
        public string FechaCreacion { get; set; }
        public string Estatus { get; set; }
        public int cd_Status { get; set; }
    }
}
