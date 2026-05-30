using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductionDomain.Entities
{
    public  class RolePermission:BaseEntities 
    {
        public  int  RoleId { get; set; }
        public Role Role { get; set; }

        public int  PermissionId { get; set; }
        public  Permission  Permission  { get; set; }
        
    }
}
