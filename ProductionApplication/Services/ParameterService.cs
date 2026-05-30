using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProductionApplication.Interface;
using ProductionDomain.DTOs.ParameterDto;
using ProductionDomain.Entities;
using ProductionDomain.Interfaces;

namespace ProductionApplication.Services
{
  

    public class ParameterService : IParameterService
    {
        private readonly IParameterRepository _repo;

        public ParameterService(IParameterRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<Parameter>> GetAll()
        {
            return await _repo.GetAll();
        }

        public async Task Create(ParameterDto dto)
        {
            var parameter = new Parameter
            {
                Title = dto.Title,
                Code = dto.Code,
                UnitId = dto.UnitId.Value
            };

            await _repo.Add(parameter);
        }

        public async Task Update(int id, ParameterDto dto)
        {
            var param = await _repo.GetById(id);

            param.Title = dto.Title;
            param.Code = dto.Code;
            param.UnitId = dto.UnitId.Value;

            await _repo.Update(param);
        }

        public async Task Delete(int id)
        {
            var param = await _repo.GetById(id);

            if (param == null)
                return;

            await _repo.Delete(param);
        }
        public async Task<ParameterDto> GetById(int id)
        {
            var param = await _repo.GetById(id);

            return new ParameterDto
            {
                Id = param.Id,
                Title = param.Title,
                Code = param.Code,
                UnitId = param.UnitId
            };
        }
    }
}
