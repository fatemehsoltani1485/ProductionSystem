using ProductionDomain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductionDomain.Interfaces
{
    public interface IUnitRepository
    {
       

        Task<List<Unit>> GetAll();

        Task<Unit> GetById(int id);
        Task AddUnit(Unit unit);
        Task Update(Unit unit);
        Task Delete(Unit unit);
    }
}
