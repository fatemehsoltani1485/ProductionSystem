using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Production.Infra.Data.Repositories
{
    using Microsoft.EntityFrameworkCore;
    using ProductionDomain.Entities;
    using ProductionDomain.Interfaces;

    namespace Production.Infra.Data.Repositories
    {
        public class PersonnelRepository : IPersonnelRepository
        {
            private readonly ApplicationDBContext _context;

            public PersonnelRepository(ApplicationDBContext context)
            {
                _context = context;
            }

            public async Task<List<Personnel>> GetAll()
            {
                return await _context.Personnels
                    .Include(x => x.Province)
                    .Include(x => x.City)
                    .ToListAsync();
            }

            public async Task<Personnel> GetById(int id)
            {
                return await _context.Personnels
                    .FirstOrDefaultAsync(x => x.Id == id);
            }

            public async Task Add(Personnel entity)
            {
                await _context.Personnels.AddAsync(entity);
                await _context.SaveChangesAsync();
            }

            public async Task Update(Personnel entity)
            {
                _context.Personnels.Update(entity);
                await _context.SaveChangesAsync();
            }

            public async Task Delete(Personnel entity)
            {
                entity.IsDeleted = true;
                await _context.SaveChangesAsync();
            }

        }
    }
}
