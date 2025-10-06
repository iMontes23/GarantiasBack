using System;
using System.Collections.Generic;
using System.Text;

namespace Navistar.Model.common.DTO.ConfigParam
{
    public class ParamDTO
    {
        public int cd_parametro { get; set; }
        public string tx_descripcion { get; set; }
        public string nb_valor { get; set; }
        public string nb_usuariocreacion { get; set; }
        public DateTime ts_creacion { get; set; }
        public string nb_usuariomodificacion { get; set; }
        public DateTime? ts_modificacion { get; set; }
        public bool st_activo { get; set; }
    }
}
