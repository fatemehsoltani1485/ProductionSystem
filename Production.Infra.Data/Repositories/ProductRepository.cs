using System.Collections.Generic;

using System.Threading.Tasks;
using ProductionDomain.Entities;
using Microsoft.EntityFrameworkCore;
using ProductionDomain.Interfaces.ProductionDomain.Interfaces;


namespace Production.Infra.Data.Repositories
{
    
   
        public class ProductRepository : IProductRepository
        {
            private readonly ApplicationDBContext _context;

            public ProductRepository(ApplicationDBContext context)
            {
                _context = context;
            }

        public async Task<List<Product>> GetAll()
        {
            return await _context.Products
                .Include(x => x.Unit)
                .Include(x => x.ProductParameters)
                .ThenInclude(p => p.Parameter)
                .Include(x => x.ProductParameters)
                .ThenInclude(p => p.ParameterValue)
                .ToListAsync();
        }


        public async Task<Product> GetById(int id)
        {
            return await _context.Products
                .Include(x => x.Unit)
                .Include(x => x.ProductParameters)
                .ThenInclude(x => x.Parameter)
                .Include(x => x.ProductParameters)
                .ThenInclude(x => x.ParameterValue)
                .FirstOrDefaultAsync(x => x.Id == id);
        }


        public async Task Add(Product entity)
            {
                await _context.Products.AddAsync(entity);
                await _context.SaveChangesAsync();
            }

            public async Task Update(Product entity)
            {
                _context.Products.Update(entity);
                await _context.SaveChangesAsync();
            }

        public async Task Delete(Product entity)
        {
            entity.IsDeleted = true;
            await _context.SaveChangesAsync();
        }

    }
}