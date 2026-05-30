using System;
using ProductionDomain.Entities;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductionDomain.Entities
{
   
        public class User : BaseEntities
        {
            public string Name { get; set; }

            public string UserName { get; set; }

            public string Password { get; set; }

            public string  Mobile { get; set; }

            public bool Iactive { get; set; }

            public int? RoleId { get; set; }

            [ForeignKey(nameof(RoleId))]
            public Role RoleName { get; set; }
        }
    
}
