using ProductionDomain.DTOs.LoginDtos;
using ProductionDomain.DTOs.UserDtos;
using ProductionDomain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductionApplication.Interface
{
    public interface IUserService
    {
        Task CreateUser(UserCreateDto dto);
        Task<List<User>> GetAllUsers();
        Task<User> Login(LoginUpdateDto dto);

        Task<User> GetUserById(int id);
        Task UpdateUser(int id, UserCreateDto dto);
        Task DeleteUser(int id);
        Task<User> GetByUserName(string username);

        Task Update(User user);
        Task<bool> IsUserNameExists(string userName);

    }

}