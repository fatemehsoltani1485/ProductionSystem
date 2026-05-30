using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProductionDomain.Entities;

namespace ProductionApplication.Interface
{
   
        public interface IProvinceService
        {
            Task<List<Province>> GetAll();
        }
    
}
