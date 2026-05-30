using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProductionDomain.Entities;

namespace ProductionApplication.Interface
{
   
        public interface ICityService
        {
            Task<List<City>> GetAll();

        Task<List<City>> GetByProvinceId(int provinceId);
        }
    
}
