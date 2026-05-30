using ProductionDomain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;


namespace ProductionDomain.Interfaces
{
   

    namespace ProductionDomain.Interfaces
    {
        public interface IProductRepository
        {
            Task<List<Product>> GetAll();
            Task<Product> GetById(int id);

            Task Add(Product entity);
            Task Update(Product entity);
            Task Delete(Product entity);
        }
    }
}
