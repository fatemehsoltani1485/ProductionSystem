using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProductionDomain.DTOs.RoleDtos;
using ProductionDomain.Entities;

namespace ProductionApplication.Interface
{
    public interface IRoleService
    {
        Task<List<Permission>> GetPermissionsByRoleId(int roleId);

        Task<List<Permission>> GetPermissions();
        Task CreateRole(CreateRoleDto dto);
        Task<List<Role>> GetAllRoles();
        Task DeleteRole(int id);
        Task<Role> GetRoleById(int id);
        Task UpdateRole(EditRoleDto dto);


    }

}