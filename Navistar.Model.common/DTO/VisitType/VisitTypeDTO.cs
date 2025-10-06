using System;

namespace Navistar.Model.common.DTO.EntityType
{
    public class VisitTypeDTO
    {
        public int cd_tipovisita { get; set; }

        public int cd_Id { get; set; }

        public string nb_nombre { get; set; }
        public string nb_usuariocreacion { get; set; }
        public DateTime ts_creacion { get; set; }
        public string nb_usuariomodificacion { get; set; }
        public DateTime? ts_modificacion { get; set; }
        public bool st_activo { get; set; }
    }
}
