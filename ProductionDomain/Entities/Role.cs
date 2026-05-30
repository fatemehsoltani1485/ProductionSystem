using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductionDomain.Entities
{
    public class Role:BaseEntities 
    {
        public  string  Title { get; set; }
        public ICollection<RolePermission>RolePermissions{ get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
