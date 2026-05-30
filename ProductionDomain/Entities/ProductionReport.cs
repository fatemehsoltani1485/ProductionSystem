using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductionDomain.Entities
{
    public class ProductionReport:BaseEntities 
    {
        public int Id { get; set; }

        public int ProductId { get; set; }
        public Product Product { get; set; }

        public int OrderId { get; set; }
        public Order Order { get; set; }

        public int ParameterId { get; set; }
        public Parameter Parameter { get; set; }

        public int ParameterValueId { get; set; }
        public ParameterValue ParameterValue { get; set; }

        public DateTime CreatedDate { get; set; }
    }
}
