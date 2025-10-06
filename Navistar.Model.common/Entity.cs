using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Navistar.Model.common
{
    [NotMapped]
    public class Entity
    {
        public Guid Id { get; set; }
    }
}
