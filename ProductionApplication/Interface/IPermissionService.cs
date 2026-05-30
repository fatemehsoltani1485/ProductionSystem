using ProductionDomain.DTOs.PermissionDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProductionDomain.Entities;

namespace ProductionApplication.Interface
{
   
        public interface IPermissionService
        {
            Task<List<PermissionDto>> GetAll();
            Task<List<Permission>> GetAllPermissions();
            bool CheckPermission(int permissionId, int userId);
    }


}
