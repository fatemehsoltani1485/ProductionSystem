using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductionApplication.Security
{

        public interface IPermissionChecker
        {
            bool CheckPermission(int permissionId, int userId);
        }
    

}
