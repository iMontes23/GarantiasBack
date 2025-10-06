using System;

namespace Navistar.Model.common.DTO.Branch
{
    public class BranchDTO
    {
        public int cd_Sucursal { get; set; }
        public int cd_Entidad { get; set; }
        public string nb_Sucursal { get; set; }
        public string nb_UsuarioCreacion { get; set; }
        public DateTime ts_Creacion { get; set; }
        public string nb_UsuarioModificacion { get; set; }
        public DateTime? ts_Modificacion { get; set; }
        public bool st_Activo { get; set; }
    }
}
