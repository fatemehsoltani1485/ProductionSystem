using ProductionDomain.DTOs.ParameterDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProductionDomain.Entities;

namespace ProductionApplication.Interface
{
    public interface IParameterService
    {
        Task<List<Parameter>> GetAll();
        Task<ParameterDto> GetById(int id);
        Task Create(ParameterDto dto);
        Task Update(int id, ParameterDto dto);
        Task Delete(int id);

    }
}
