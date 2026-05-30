using ProductionDomain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductionDomain.Interfaces
{
    public  interface IRoleRepository
    {
        Task<List<Permission>> GetAllPermissions();
        Task AddRole(Role role);
        Task AddRolePermissions(List<RolePermission> rolePermissions);
        Task<List<Permission>> GetPermissionsByRoleId(int roleId);
        Task<List<Role>> GetAllRoles();
        Task<Role> GetByTitle(string title);
        Task<Role> GetById(int id);
        Task Delete(Role role);
        Task Update(Role role);
        Task RemoveRolePermissions(int roleId);
        Task AddRolePermission(int roleId, int permissionId);



    }
}
