using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProductionDomain.Entities;


namespace ProductionDomain.Interfaces
{
   

    public interface IPermissionRepository
    {
        Task<List<Permission>> GetAll();
        bool CheckPermission(int permissionId, int userId);
    }
}

