using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProductionApplication.Interface;
using ProductionDomain.Entities;
using ProductionDomain.Interfaces.ProductionDomain.Interfaces;

namespace ProductionApplication.Services
{
   
        public class ProvinceService : IProvinceService
        {
            private readonly IProvinceRepository _repo;

            public ProvinceService(IProvinceRepository repo)
            {
                _repo = repo;
            }

            public async Task<List<Province>> GetAll()
            {
                return await _repo.GetAll();
            }
        }
    
}
