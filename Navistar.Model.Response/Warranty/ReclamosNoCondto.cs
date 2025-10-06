using System;
using System.Collections.Generic;
using System.Text;

namespace Navistar.Model.Response.Warranty
{
    public class ReclamosNoCondto
    {
        public int ID { get; set; }
        public string Claims { get; set; }
        public string Country { get; set; }
        public int Year { get; set; }
        public int Week { get; set; }
        public string WeekMonthYear { get; set; }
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
