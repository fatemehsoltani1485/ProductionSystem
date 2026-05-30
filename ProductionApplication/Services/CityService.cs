using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProductionApplication.Interface;
using ProductionDomain.Entities;
using ProductionDomain.Interfaces;

namespace ProductionApplication.Services
{
   
        public class CityService : ICityService
        {
            private readonly ICityRepository _repo;

            public CityService(ICityRepository repo)
            {
                _repo = repo;
            }
            public async Task<List<City>> GetAll()
            {
                return await _repo.GetAll();
            }
        public async Task<List<City>> GetByProvinceId(int provinceId)
            {
                return await _repo.GetByProvinceId(provinceId);
            }
        }
    
}
