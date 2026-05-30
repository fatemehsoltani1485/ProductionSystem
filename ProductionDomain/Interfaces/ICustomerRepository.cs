using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProductionDomain.Entities;

namespace ProductionDomain.Interfaces
{
    

    namespace ProductionDomain.Interfaces
    {
        public interface ICustomerRepository
        {
            Task<List<Customer>> GetAll();

            Task<Customer> GetById(int id);

            Task Add(Customer entity);

            Task Update(Customer entity);

            Task Delete(Customer entity);
        }
    }
}
