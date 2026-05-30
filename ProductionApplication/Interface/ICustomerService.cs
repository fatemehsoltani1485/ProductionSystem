using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProductionDomain.DTOs.CustomerDto;
using ProductionDomain.Entities;

namespace ProductionApplication.Interface
{
    
        public interface ICustomerService
        {
            Task<List<Customer>> GetAll();

            Task<CustomerDto> GetById(int id);

            Task Create(CustomerDto dto);

            Task Update(int id, CustomerDto dto);

            Task Delete(int id);
        }
    
}
