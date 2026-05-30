using ProductionDomain.DTOs.ParameterValueDto;
using ProductionDomain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductionApplication.Interface
{
    public interface IParameterValueService
    {
        Task<List<ParameterValueDto>> GetByParameterId(int parameterId);
        Task Create(ParameterValueDto dto);
        Task Delete(int id);
    }
}
