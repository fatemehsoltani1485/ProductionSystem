using Microsoft.EntityFrameworkCore;
using ProductionDomain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProductionDomain.Interfaces;

namespace Production.Infra.Data.Repositories
{
  
        public class UserRepository : IUserRepository
        {
            private readonly ApplicationDBContext _context;

            public UserRepository(ApplicationDBContext context)
            {
                _context = context;
            }

            public async Task Add(User user)
            {
                await _context.Users.AddAsync(user);

                await _context.SaveChangesAsync();
            }

        public async Task<List<User>> GetAll()
        {
            return await _context.Users
                .Where(x => x.RoleId != 1)
                .Include(x => x.RoleName)
                .ToListAsync();
        }


        public async Task<bool> RoleExists(int roleId)
            {
                return await _context.Roles
                    .AnyAsync(x => x.Id == roleId);
            }

        public async Task<User> GetByUsername(string username)
        {
            return await _context.Users
                .Include(x => x.RoleName)
                .FirstOrDefaultAsync(x =>
                    x.UserName == username);
        }

        public async Task<List<string>> GetPermissionsByUserId(int userId)
            {
                return await _context.Users
                    .Where(x => x.Id == userId)
                    .SelectMany(x => x.RoleName.RolePermissions)
                    .Select(x => x.Permission.Title)
                    .ToListAsync();
            }

        public async Task<User?> GetUserById(int id)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.Id == id && !u.IsDeleted);
        }


        public async Task Update(User user)
            {
                _context.Users.Update(user);

                await _context.SaveChangesAsync();
            }

        public async Task Delete(User entity)
        {
            entity.IsDeleted = true;
            await _context.SaveChangesAsync();
        }




    }


}
