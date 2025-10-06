using System;
namespace Navistar.Model.common.DTO.Entity
{
    public class EntityDTO
    {
        public int cd_Entidad { get; set; }
        public int tp_TipoEntidad { get; set; }
        public string nb_Nombre { get; set; }
        public string cd_rfc { get; set; }
        public string nb_UsuarioCreacion { get; set; }
        public DateTime ts_Creacion { get; set; }
        public string nb_UsuarioModificacion { get; set; }
        public DateTime? ts_Modificacion { get; set; }
        public bool st_Activo { get; set; }
    }
}
