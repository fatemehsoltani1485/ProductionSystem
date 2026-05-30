using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

using ProductionDomain.Enums;


namespace ProductionDomain.Entities
{
   

    public class Unit : BaseEntities
    {
        public string Title { get; set; }

        public UnitType Type { get; set; }

        public int DecimalCount { get; set; }
        public int CreatorUserId { get; set; }
        public User CreatorUser { get; set; }
        
        public DateTime CreateDate { get; set; }

        public ICollection<Parameter> Parameters { get; set; } = new List<Parameter>();
    }
}
