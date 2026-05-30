using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProductionDomain.DTOs.OrderDto;
using ProductionDomain.Entities;

namespace ProductionApplication.Interface
{
   
        public interface IOrderService
        {
            Task<List<Order>> GetAll();

            Task<OrderDto> GetById(int id);

            Task Create(OrderDto dto);

            Task Update(int id, OrderDto dto);

            Task Delete(int id);
        }
    
}
