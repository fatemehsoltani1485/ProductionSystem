using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ProductionDomain.Entities;
using ProductionDomain.Interfaces.ProductionDomain.Interfaces;

namespace Production.Infra.Data.Repositories
{
   
        public class CustomerRepository : ICustomerRepository
        {
            private readonly ApplicationDBContext _context;

            public CustomerRepository(ApplicationDBContext context)
            {
                _context = context;
            }

            public async Task<List<Customer>> GetAll()
            {
                return await _context.Customers
                    .Include(x => x.Province)
                    .Include(x => x.City)
                    .ToListAsync();
            }

            public async Task<Customer> GetById(int id)
            {
                return await _context.Customers
                    .FirstOrDefaultAsync(x => x.Id == id);
            }

            public async Task Add(Customer entity)
            {
                await _context.Customers.AddAsync(entity);
                await _context.SaveChangesAsync();
            }

            public async Task Update(Customer entity)
            {
                _context.Customers.Update(entity);
                await _context.SaveChangesAsync();
            }

            public async Task Delete(Customer entity)
            {
                entity.IsDeleted = true;
                _context.Customers.Update(entity);
                await _context.SaveChangesAsync();
            }



    }
}
