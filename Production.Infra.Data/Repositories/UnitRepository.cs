using ProductionDomain.Entities;
using ProductionDomain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Production.Infra.Data.Repositories
{
    using Microsoft.EntityFrameworkCore;

    public class UnitRepository : IUnitRepository
    {
        private readonly ApplicationDBContext _context;

        public UnitRepository(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<List<Unit>> GetAll()
        {
            return await _context.Units
                .Include(x => x.CreatorUser)
                .ToListAsync();
        }

        public async Task<Unit> GetById(int id)
        {
            return await _context.Units.FindAsync(id);
        }

        public async Task AddUnit(Unit unit)
        {
            await _context.Units.AddAsync(unit);
            await _context.SaveChangesAsync();
        }

        public async Task Update(Unit unit)
        {
            _context.Units.Update(unit);
            await _context.SaveChangesAsync();
        }

        public async Task Delete(Unit  entity)
        {
            entity.IsDeleted = true;
            await _context.SaveChangesAsync();
        }

    }
}
