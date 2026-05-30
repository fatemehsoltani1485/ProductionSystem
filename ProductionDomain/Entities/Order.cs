using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductionDomain.Entities
{
   
        public class Order : BaseEntities
        {
            public int Id { get; set; }

            public string Title { get; set; }

            public int Code { get; set; }

            // Customer
            public int CustomerId { get; set; }
            public Customer Customer { get; set; }

            // Product
            public int ProductId { get; set; }
            public Product Product { get; set; }

            // Delivery Date
            public DateTime DeliveryDate { get; set; }
        }
    
}
