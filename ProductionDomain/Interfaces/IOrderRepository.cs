using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProductionDomain.Entities;

namespace ProductionDomain.Interfaces
{
   
        public interface IOrderRepository
        {
            Task<List<Order>> GetAll();

            Task<Order> GetById(int id);

            Task Add(Order order);

            Task Update(Order order);

            Task Delete(Order order);
        }
    
}
