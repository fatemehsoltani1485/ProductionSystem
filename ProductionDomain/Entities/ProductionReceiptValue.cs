using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductionDomain.Entities
{
  
        public class ProductionReceiptValue:BaseEntities
        {
            public int Id { get; set; }

            public int ProductionReceiptId { get; set; }
            public ProductionReceipt ProductionReceipt { get; set; }

            public int ParameterId { get; set; }
            public Parameter Parameter { get; set; }

            public int ParameterValueId { get; set; }
            public ParameterValue ParameterValue { get; set; }
        }
    
}
