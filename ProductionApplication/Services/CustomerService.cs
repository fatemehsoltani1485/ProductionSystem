using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProductionApplication.Interface;
using ProductionDomain.DTOs.CustomerDto;
using ProductionDomain.DTOs.PersonnelDto;
using ProductionDomain.Entities;
using ProductionDomain.Interfaces.ProductionDomain.Interfaces;

namespace ProductionApplication.Services
{
  
        public class CustomerService : ICustomerService
        {
            private readonly ICustomerRepository _repo;

            public CustomerService(ICustomerRepository repo)
            {
                _repo = repo;
            }

            public async Task<List<Customer>> GetAll()
            {
                return await _repo.GetAll();
            }

            public async Task<CustomerDto> GetById(int id)
            {
                var c = await _repo.GetById(id);

                return new CustomerDto
                {
                    Id = c.Id,
                    Title = c.Title,
                    Code = c.Code,
                    Mobile = c.Mobile,
                    Address = c.Address,
                    ProvinceId = c.ProvinceId,
                    CityId = c.CityId
                };
            }

            public async Task Create(CustomerDto dto)
            {
                var entity = new Customer
                {
                    Title = dto.Title,
                    Code = dto.Code, 
                    Mobile = dto.Mobile,
                    Address = dto.Address,
                    ProvinceId = dto.ProvinceId ?? 0,
                    CityId = dto.CityId ?? 0
                };

                await _repo.Add(entity);
            }

            public async Task Update(int id, CustomerDto dto)
            {
                var entity = await _repo.GetById(id);

                entity.Title = dto.Title;
                entity.Code = dto.Code;
                entity.Mobile = dto.Mobile;
                entity.Address = dto.Address;
                entity.ProvinceId = dto.ProvinceId ?? entity.ProvinceId; 
                entity.CityId = dto.CityId ?? entity.CityId;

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
