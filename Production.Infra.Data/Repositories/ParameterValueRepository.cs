using Microsoft.EntityFrameworkCore;
using ProductionDomain.Entities;
using ProductionDomain.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Production.Infra.Data.Repositories
{
    public class ParameterValueRepository : IParameterValueRepository
    {
        private readonly ApplicationDBContext _context;

        public ParameterValueRepository(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<List<ParameterValue>> GetByParameterId(int parameterId)
        {
            return await _context.ParameterValues
                .Where(x => x.ParameterId == parameterId)
                .ToListAsync();
        }

        public async Task<ParameterValue> GetById(int id)
        {
            return await _context.ParameterValues.FindAsync(id);
        }

        public async Task Add(ParameterValue entity)
        {
            await _context.ParameterValues.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task Delete(ParameterValue entity)
        {
            entity.IsDeleted = true;
            await _context.SaveChangesAsync();
        }

    }
}