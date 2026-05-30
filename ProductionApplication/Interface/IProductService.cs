using ProductionDomain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProductionDomain.DTOs.ProductDto;

namespace ProductionApplication.Interface
{
    public interface IProductService
    {
        Task<List<Product>> GetAll();
        Task<ProductDto> GetById(int id);
        Task Create(ProductDto dto);
        Task Update(int id, ProductDto dto);
        Task Delete(int id);
    }
}
