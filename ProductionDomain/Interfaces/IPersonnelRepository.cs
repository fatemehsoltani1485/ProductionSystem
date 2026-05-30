using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProductionDomain.Entities;

namespace ProductionDomain.Interfaces
{
   
        public interface IPersonnelRepository
        {
            Task<List<Personnel>> GetAll();

            Task<Personnel> GetById(int id);

            Task Add(Personnel entity);

            Task Update(Personnel entity);

            Task Delete(Personnel entity);
        }
    
}
