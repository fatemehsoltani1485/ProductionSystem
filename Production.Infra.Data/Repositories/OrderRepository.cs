using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ProductionDomain.Entities;
using ProductionDomain.Interfaces;

namespace Production.Infra.Data.Repositories
{
   
        public class OrderRepository : IOrderRepository
        {
            private readonly ApplicationDBContext _context;

            public OrderRepository(ApplicationDBContext context)
            {
                _context = context;
            }

            public async Task<List<Order>> GetAll()
            {
                return await _context.Orders
                    .Include(x => x.Customer)
                    .Include(x => x.Product)
                    .ToListAsync();
            }

            public async Task<Order> GetById(int id)
            {
                return await _context.Orders
                    .FirstOrDefaultAsync(x => x.Id == id);
            }

            public async Task Add(Order order)
            {
                await _context.Orders.AddAsync(order);
                await _context.SaveChangesAsync();
            }

            public async Task Update(Order order)
            {
                _context.Orders.Update(order);
                await _context.SaveChangesAsync();
            }

        public async Task Delete(Order entity)
        {
            entity.IsDeleted = true;
            await _context.SaveChangesAsync();
        }

    }

}
