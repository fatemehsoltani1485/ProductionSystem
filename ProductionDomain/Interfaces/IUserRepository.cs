using ProductionDomain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductionDomain.Interfaces
{
  
        public interface IUserRepository
        {
            Task Add(User user);

            Task<List<User>> GetAll();

            Task<bool> RoleExists(int roleId);

            Task<User> GetByUsername(string username);

            Task<List<string>> GetPermissionsByUserId(int userId);

            Task<User> GetUserById(int id);

            Task Update(User user);

            Task Delete(User entity);
        }
}
