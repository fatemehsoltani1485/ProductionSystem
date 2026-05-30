using ProductionDomain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductionDomain.Interfaces
{
    public interface IParameterValueRepository
    {
        Task<List<ParameterValue>> GetByParameterId(int parameterId);
        Task<ParameterValue> GetById(int id);
        Task Add(ParameterValue entity);
        Task Delete(ParameterValue entity);
    }
}
