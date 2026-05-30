using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProductionDomain.Entities;

namespace ProductionDomain.Interfaces
{
   
        public interface ICityRepository
        {
            Task<List<City>> GetAll();

        Task<List<City>> GetByProvinceId(int provinceId);
        }
    
}
