using System;

namespace Navistar.Model.common.DTO.Visit
{
    public class VisitRegistrationDTO
    {
        public int cd_registrovisita { get; set; }
        public int cd_usuario { get; set; }
        public int cd_tipovisita { get; set; }
        public int cd_entidad { get; set; }
        public int cd_sucursal { get; set; }
        public string cd_gfx { get; set; }
        public DateTime ts_fechavisita { get; set; }
        public string tx_motivo { get; set; }
        public string nb_usuariocreacion { get; set; }
        public DateTime ts_creacion { get; set; }
        public string nb_usuariomodificacion { get; set; }
        public DateTime? ts_modificacion { get; set; }
        public bool st_activo { get; set; }
    }
}
