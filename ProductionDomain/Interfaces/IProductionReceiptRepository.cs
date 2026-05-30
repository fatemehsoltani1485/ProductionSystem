using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProductionDomain.Entities;

namespace ProductionDomain.Interfaces
{
   
        public interface IProductionReceiptRepository
        {
            Task<List<ProductionReceipt>> GetAll();

            Task<ProductionReceipt> GetById(int id);

            Task Add(ProductionReceipt receipt);

            Task Update(ProductionReceipt receipt);

            Task Delete(ProductionReceipt receipt);
        }
    
}
