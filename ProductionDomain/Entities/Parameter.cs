using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductionDomain.Entities
{
    public class Parameter : BaseEntities
    {
        public int Id { get; set; }
        public string Title { get; set; }

        public int Code { get; set; }

        public int UnitId { get; set; }

        public Unit Unit { get; set; }

        public ICollection<ParameterValue> Values { get; set; } = new List<ParameterValue>();
    }
}
