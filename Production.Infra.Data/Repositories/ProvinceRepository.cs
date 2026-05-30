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
    
        public class ProvinceRepository : IProvinceRepository
        {
            private readonly ApplicationDBContext _context;

            public ProvinceRepository(ApplicationDBContext context)
            {
                _context = context;
            }

            public async Task<List<Province>> GetAll()
            {
                return await _context.Provinces.ToListAsync();
            }
        }
    
}
