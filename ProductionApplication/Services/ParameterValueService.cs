using ProductionApplication.Interface;
using ProductionDomain.DTOs.ParameterValueDto;
using ProductionDomain.Entities;
using ProductionDomain.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProductionApplication.Services
{
    public class ParameterValueService : IParameterValueService
    {
        private readonly IParameterValueRepository _repo;

        public ParameterValueService(IParameterValueRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<ParameterValueDto>> GetByParameterId(int parameterId)
        {
            var list = await _repo.GetByParameterId(parameterId);

            return list.Select(x => new ParameterValueDto
            {
                Id = x.Id,
                Value = x.Value,
                ParameterId = x.ParameterId
            }).ToList();
        }

        public async Task Create(ParameterValueDto dto)
        {
            var entity = new ParameterValue
            {
                Value = dto.Value,
                ParameterId = dto.ParameterId
            };

            await _repo.Add(entity);
        }

        public async Task Delete(int id)
        {
            var entity = await _repo.GetById(id);

            if (entity == null)
                return;

            await _repo.Delete(entity);
        }
    }
}