using System;
using System.Collections.Generic;
using System.Text;

namespace Navistar.Database.Carga.Query
{
    public class DrmQuerys
    {
        public static readonly string GET_VISIT = "SELECT * FROM [TEDRM_RegistroVisita] WHERE cd_registrovisita = @cd_registrovisita";
    }
}
