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
   
        public class CityRepository : ICityRepository
        {
            private readonly ApplicationDBContext _context;

            public CityRepository(ApplicationDBContext context)
            {
                _context = context;
            }
            public async Task<List<City>> GetAll()
            {
                return await _context.Cities.ToListAsync();
            }
        public async Task<List<City>> GetByProvinceId(int provinceId)
            {
                return await _context.Cities
                    .Where(x => x.ProvinceId == provinceId)
                    .ToListAsync();
            }
        }
    
}
