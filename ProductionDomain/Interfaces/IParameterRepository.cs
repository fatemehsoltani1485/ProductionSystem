using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProductionDomain.Entities;

namespace ProductionDomain.Interfaces
{
    public interface IParameterRepository
    {
        Task<List<Parameter>> GetAll();
        Task<Parameter> GetById(int id);
        Task Add(Parameter parameter);
        Task Update(Parameter parameter);
        Task Delete(Parameter parameter);
    }
}
