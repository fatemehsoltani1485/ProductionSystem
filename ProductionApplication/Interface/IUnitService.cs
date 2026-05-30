using ProductionDomain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProductionDomain.DTOs.UnitDtos;

namespace ProductionApplication.Interface
{
    public interface IUnitService
    {
       
        Task<List<Unit>> GetAll();

        Task Create(CreateUnitDto dto, int userId);
        Task<Unit> GetById(int id);
        Task Update(int id, CreateUnitDto dto);
        Task Delete(int id);
    }
}
