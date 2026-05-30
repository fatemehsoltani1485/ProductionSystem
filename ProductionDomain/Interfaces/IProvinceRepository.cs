using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProductionDomain.Entities;

namespace ProductionDomain.Interfaces
{


    namespace ProductionDomain.Interfaces
    {
        public interface IProvinceRepository
        {
            Task<List<Province>> GetAll();
        }
    }
}
