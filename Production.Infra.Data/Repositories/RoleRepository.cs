using ProductionDomain.Entities;
using ProductionDomain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Production.Infra.Data.Repositories
{
    public class RoleRepository : IRoleRepository
    {
        private readonly ApplicationDBContext _context;

        public RoleRepository(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<List<Permission>> GetAllPermissions()
        {
            return await _context.Permissions.ToListAsync();
        }

        public async Task AddRole(Role role)
        {
            await _context.Roles.AddAsync(role);
            await _context.SaveChangesAsync();
        }

        public async Task AddRolePermissions(List<RolePermission> rolePermissions)
        {
            await _context.RolePermissions.AddRangeAsync(rolePermissions);
            await _context.SaveChangesAsync();
        }
        public async Task<List<Permission>> GetPermissionsByRoleId(int roleId)
        {
            return await _context.RolePermissions
                .Where(x => x.RoleId == roleId)
                .Select(x => x.Permission)
                .ToListAsync();
        }
        public async Task<List<Role>> GetAllRoles()
        {
            // استفاده از شرط مستقیم برای اطمینان
            return await _context.Roles
                .Where(r => r.IsDeleted == false)
                .ToListAsync();
        }

        public async Task<Role> GetByTitle(string title)
        {
            return await _context.Roles
                .FirstOrDefaultAsync(x => x.Title == title);
        }
        public async Task<Role> GetById(int id)
        {
            return await _context.Roles.FindAsync(id);
        }

        public async Task Delete(Role  entity)
        {
            entity.IsDeleted = true;
            await _context.SaveChangesAsync();
        }


        public async Task Update(Role role)
        {
            _context.Roles.Update(role);
            await _context.SaveChangesAsync();
        }
        public async Task RemoveRolePermissions(int roleId)
        {
            var rolePermissions = _context.RolePermissions.Where(r => r.RoleId == roleId);
            _context.RolePermissions.RemoveRange(rolePermissions);
            await _context.SaveChangesAsync();
        }

        public async Task AddRolePermission(int roleId, int permissionId)
        {
            await _context.RolePermissions.AddAsync(new RolePermission()
            {
                RoleId = roleId,
                PermissionId = permissionId
            });
            await _context.SaveChangesAsync();
        }

    }
}
