using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductionDomain.Entities
{
    
        public class ProductParameter:BaseEntities 
        {
            public int Id { get; set; }
            public int ProductId { get; set; }
            public int ParameterId { get; set; }
            public int ValueId { get; set; }

            public Product Product { get; set; }
            public Parameter Parameter { get; set; }
            public ParameterValue ParameterValue { get; set; }
        }

}





