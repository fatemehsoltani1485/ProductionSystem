using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProductionDomain.DTOs.PersonnelDto;
using ProductionDomain.Entities;

namespace ProductionApplication.Interface
{
   
        public interface IPersonnelService
        {
            Task<List<Personnel>> GetAll();

            Task<PersonnelDto> GetById(int id);

            Task Create(PersonnelDto dto);

            Task Update(int id, PersonnelDto dto);

            Task Delete(int id);
        }
    
}
