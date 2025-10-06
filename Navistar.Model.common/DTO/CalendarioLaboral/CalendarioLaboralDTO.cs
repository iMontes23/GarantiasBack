using System;
using System.Collections.Generic;
using System.Text;

namespace Navistar.Model.common.DTO.CalendarioLaboral
{
    public class CalendarioLaboralDTO
    {
        public int cd_fecha { get; set; }
        public DateTime ts_fechaCalendario { get; set; }
        public bool st_diaHabil { get; set; }
        public string tx_descripcion  { get; set; }
        public string nb_usuariocreacion { get; set; }
        public DateTime ts_creacion { get; set; }
        public string nb_usuariomodificacion { get; set; }
        public DateTime? ts_modificacion { get; set; }
        public bool st_activo { get; set; }
    }
}
