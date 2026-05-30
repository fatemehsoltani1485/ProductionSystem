using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProductionDomain.DTOs.ProductionReceiptDto;
using ProductionDomain.Entities;

namespace ProductionApplication.Interface
{
 
        public interface IProductionReceiptService
        {
            Task<List<ProductionReceipt>> GetAll();

            Task<ProductionReceiptDto> GetById(int id);

            Task Create(ProductionReceiptDto dto);

            Task Update(int id, ProductionReceiptDto dto);

            Task Delete(int id);
        }
    
}
