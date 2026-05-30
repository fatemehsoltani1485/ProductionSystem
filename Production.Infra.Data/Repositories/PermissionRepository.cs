using Microsoft.EntityFrameworkCore;
using Production.Infra.Data;
using ProductionDomain.Entities;
using ProductionDomain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class PermissionRepository : IPermissionRepository
{
    private readonly ApplicationDBContext _context;

    public PermissionRepository(ApplicationDBContext context)
    {
        _context = context;
    }

    public async Task<List<Permission>> GetAll()
    {
        return await _context.Permissions
            .Include(x => x.Children)
            .ToListAsync();
    }


    public bool CheckPermission(int permissionId, int userId)
    {
        //var user = _context.Users.FirstOrDefault(u => u.Id == userId);

        //if (user == null)
        //    return false;
        if (userId ==1)
            return true; 
        
        //return _context.RolePermissions.Any(rp => rp.RoleId == user.RoleId && rp.PermissionId == permissionId);
        return _context.Users.Any(rp => rp.Id == userId && rp.RoleName.RolePermissions.Any(r=> r.PermissionId == permissionId));
    }
}



