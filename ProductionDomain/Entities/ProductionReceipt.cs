using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductionDomain.Entities
{
  
        public class ProductionReceipt : BaseEntities
        {
            public int Id { get; set; }

            public int OrderId { get; set; }
            public Order Order { get; set; }

            public int ProductId { get; set; }
            public Product Product { get; set; }

            public string Barcode { get; set; }

            public DateTime Date { get; set; }

            public List<ProductionReceiptValue> Values { get; set; }
        }
    
}
