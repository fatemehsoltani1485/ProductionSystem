using ProductionApplication.Interface;
using ProductionDomain.Entities;
using ProductionDomain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProductionDomain.DTOs.UnitDtos;

namespace ProductionApplication.Services
{
    public class UnitService : IUnitService
    {
        private readonly IUnitRepository _unitRepository;

        public UnitService(IUnitRepository unitRepository)
        {
            _unitRepository = unitRepository;
        }

        public async Task Create(CreateUnitDto dto, int userId)
        {
            var unit = new Unit
            {
                Title = dto.Title,
                Type = dto.Type,
                DecimalCount = dto.DecimalCount,
                CreatorUserId = userId,
                CreateDate = DateTime.Now
            };

            await _unitRepository.AddUnit(unit);
        }
        public async Task<List<Unit>> GetAll()
        {
            return await _unitRepository.GetAll();
        }

        public async Task<Unit> GetById(int id)
        {
            return await _unitRepository.GetById(id);
        }
        public async Task Update(int id, CreateUnitDto dto)
        {
            var unit = await _unitRepository.GetById(id);

            unit.Title = dto.Title;

            unit.Type = dto.Type;

            unit.DecimalCount = dto.DecimalCount;

            await _unitRepository.Update(unit);
        }
        public async Task Delete(int id)
        {
            var unit = await _unitRepository.GetById(id);

            await _unitRepository.Delete(unit);
        }
    }
}
