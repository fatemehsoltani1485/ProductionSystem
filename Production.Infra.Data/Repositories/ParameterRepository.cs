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
   

    public class ParameterRepository : IParameterRepository
    {
        private readonly ApplicationDBContext _context;

        public ParameterRepository(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<List<Parameter>> GetAll()
        {
            return await _context.Parameters
                .Include(x => x.Unit)
                .ToListAsync();
        }

        public async Task<Parameter> GetById(int id)
        {
            return await _context.Parameters
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task Add(Parameter parameter)
        {
            await _context.Parameters.AddAsync(parameter);
            await _context.SaveChangesAsync();
        }

        public async Task Update(Parameter parameter)
        {
            _context.Parameters.Update(parameter);
            await _context.SaveChangesAsync();
        }

        public async Task Delete(Parameter entity)
        {
            entity.IsDeleted = true;
            await _context.SaveChangesAsync();
        }

    }
}
