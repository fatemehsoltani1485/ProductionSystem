using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductionDomain.Entities
{
    public class Permission
    {
        public int Id { get; set; }
        public string  Title { get; set; }
        public int? ParentId { get; set; }

        public Permission Parent { get; set; }

        public ICollection<Permission> Children { get; set; }
        public ICollection<RolePermission> RolePermissions { get; set; }
    }
}
