using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductionDomain.Entities
{
    public class ParameterValue : BaseEntities
    {
        public new int Id { get; set; }

        public string Value { get; set; }

        public int ParameterId { get; set; }
        public Parameter Parameter { get; set; }
    }
}
