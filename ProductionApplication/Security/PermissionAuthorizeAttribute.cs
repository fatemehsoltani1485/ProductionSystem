using Microsoft.AspNetCore.Mvc;
using ProductionDomain.Enums;

namespace ProductionApplication.Security
{
    public class PermissionAuthorizeAttribute : TypeFilterAttribute
    {
        public PermissionAuthorizeAttribute(RoleChecker permission)
            : base(typeof(PermissionFilter))
        {
            Arguments = new object[] { permission };
        }
    }
}