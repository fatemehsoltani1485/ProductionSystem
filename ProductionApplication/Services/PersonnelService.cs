using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProductionApplication.Interface;
using ProductionDomain.DTOs.PersonnelDto;
using ProductionDomain.Entities;
using ProductionDomain.Interfaces;

namespace ProductionApplication.Services
{
  
        public class PersonnelService : IPersonnelService
        {
            private readonly IPersonnelRepository _repo;

            public PersonnelService(IPersonnelRepository repo)
            {
                _repo = repo;
            }

            public async Task<List<Personnel>> GetAll()
            {
                return await _repo.GetAll();
            }

            public async Task<PersonnelDto> GetById(int id)
            {
                var p = await _repo.GetById(id);

                return new PersonnelDto
                {
                    Id = p.Id,
                    Title = p.Title,
                    Code = p.Code,
                    Mobile = p.Mobile,
                    Address = p.Address,
                    ProvinceId = p.ProvinceId,
                    CityId = p.CityId
                };
            }

            public async Task Create(PersonnelDto dto)
            {
                var entity = new Personnel
                {
                    Title = dto.Title,
                    Code = dto.Code,
                    Mobile = dto.Mobile,
                    Address = dto.Address,
                    ProvinceId = dto.ProvinceId.Value,
                    CityId = dto.CityId
                };

                await _repo.Add(entity);
            }

            public async Task Update(int id, PersonnelDto dto)
            {
                var entity = await _repo.GetById(id);

                entity.Title = dto.Title;
                entity.Code = dto.Code;
                entity.Mobile = dto.Mobile;
                entity.Address = dto.Address;
                entity.ProvinceId = dto.ProvinceId.Value;
                entity.CityId = dto.CityId;

                await _repo.Update(entity);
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
