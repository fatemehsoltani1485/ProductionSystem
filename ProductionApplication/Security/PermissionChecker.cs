using System.Linq;
using Production.Infra.Data;
using ProductionApplication.Security;

public class PermissionChecker : IPermissionChecker
{
    private readonly ApplicationDBContext _context;

    public PermissionChecker(ApplicationDBContext context)
    {
        _context = context;
    }

    public bool CheckPermission(int permissionId, int userId)
    {
        if (userId == 1)
            return true;

        var user = _context.Users.FirstOrDefault(u => u.Id == userId);

        if (user == null)
            return false;

        return _context.RolePermissions
            .Any(rp => rp.RoleId == user.RoleId && rp.PermissionId == permissionId);
    }


}