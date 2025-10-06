using System;

namespace Navistar.Model.common.DTO.UserGroup
{
    public class UserGroupDTO
    {

        public int cd_grupo { get; set; }
        public int cd_usuario { get; set; }

        public string nb_usuariocreacion { get; set; }
        public DateTime ts_Creacion { get; set; }
        public string nb_UsuarioModificacion { get; set; }
        public DateTime? ts_Modificacion { get; set; }
        public bool st_Activo { get; set; }

        public string nb_grupo { get; set; }
    }
}
