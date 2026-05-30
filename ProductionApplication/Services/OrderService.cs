using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProductionApplication.Interface;
using ProductionDomain.DTOs.OrderDto;
using ProductionDomain.Entities;
using ProductionDomain.Interfaces;
using System.Globalization;
namespace ProductionApplication.Services
{
   
        public class OrderService : IOrderService
        {
            private readonly IOrderRepository _repo;

            public OrderService(IOrderRepository repo)
            {
                _repo = repo;
            }

            public async Task<List<Order>> GetAll()
            {
                return await _repo.GetAll();
            }

        public async Task<OrderDto> GetById(int id)
        {
            var entity = await _repo.GetById(id);

            if (entity == null)
                return null;

            return new OrderDto
            {
                Id = entity.Id,
                Title = entity.Title,
                Code = entity.Code,
                CustomerId = entity.CustomerId,
                ProductId = entity.ProductId,

                DeliveryDateShamsi = entity.DeliveryDate.ToString("yyyy/MM/dd")
            };
        }

        public async Task Create(OrderDto dto)
        {
            var parts = dto.DeliveryDateShamsi.Split('/');

            PersianCalendar pc = new PersianCalendar();

            DateTime miladiDate = pc.ToDateTime(
                int.Parse(parts[0]),
                int.Parse(parts[1]),
                int.Parse(parts[2]),
                0,
                0,
                0,
                0
            );

            var order = new Order
            {
                Title = dto.Title,
                Code = dto.Code,
                CustomerId = dto.CustomerId,
                ProductId = dto.ProductId,
                DeliveryDate = miladiDate
            };

            await _repo.Add(order);
        }

        public async Task Update(int id, OrderDto dto)
            {
                var order = await _repo.GetById(id);

                order.Title = dto.Title;
                order.Code = dto.Code;
                order.CustomerId = dto.CustomerId;
                order.ProductId = dto.ProductId;
                var parts = dto.DeliveryDateShamsi.Split('/');

                PersianCalendar pc = new PersianCalendar();

                DateTime miladiDate = pc.ToDateTime(
                    int.Parse(parts[0]),
                    int.Parse(parts[1]),
                    int.Parse(parts[2]),
                    0,
                    0,
                    0,
                    0
                );

                order.DeliveryDate = miladiDate;
            await _repo.Update(order);
            }

        public async Task Delete(int id)
            {
                var order = await _repo.GetById(id);

                if (order == null)
                    return;

                await _repo.Delete(order);
            }
        }
    
}
