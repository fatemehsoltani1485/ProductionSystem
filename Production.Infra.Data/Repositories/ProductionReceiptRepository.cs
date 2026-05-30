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
   
        public class ProductionReceiptRepository : IProductionReceiptRepository
        {
            private readonly ApplicationDBContext _context;

            public ProductionReceiptRepository(ApplicationDBContext context)
            {
                _context = context;
            }

            public async Task<List<ProductionReceipt>> GetAll()
            {
                return await _context.ProductionReceipts
                    .Include(x => x.Order)
                    .Include(x => x.Product)
                    .Include(x => x.Values)
                    .ToListAsync();
            }

            public async Task<ProductionReceipt> GetById(int id)
            {
                return await _context.ProductionReceipts
                    .Include(x => x.Values)
                    .FirstOrDefaultAsync(x => x.Id == id);
            }

            public async Task Add(ProductionReceipt receipt)
            {
                await _context.ProductionReceipts.AddAsync(receipt);
                await _context.SaveChangesAsync();
            }

            public async Task Update(ProductionReceipt receipt)
            {
                _context.ProductionReceipts.Update(receipt);
                await _context.SaveChangesAsync();
            }

        public async Task Delete(ProductionReceipt entity)
        {
            entity.IsDeleted = true;
            await _context.SaveChangesAsync();
        }

    }

}
