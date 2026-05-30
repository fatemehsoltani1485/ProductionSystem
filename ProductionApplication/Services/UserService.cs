using ProductionApplication.Interface;
using ProductionDomain.DTOs.UserDtos;
using ProductionDomain.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Production.Infra.Data;
using ProductionApplication.Security;
using ProductionDomain.DTOs.LoginDtos;
using ProductionDomain.Entities;


namespace ProductionApplication.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly ApplicationDBContext _context;

        public UserService(
            IUserRepository userRepository,
            ApplicationDBContext context)
        {
            _userRepository = userRepository;
            _context = context;
        }

        public async Task CreateUser(UserCreateDto dto)
        {
            var roleExists = await _userRepository.RoleExists(dto.RoleId);

            if (!roleExists)
                throw new Exception("Role not found");

            var user = new User
            {
                Name = dto.Name,

                UserName = dto.UserName,

                Password = PasswordHash.EncodePasswordMd5(dto.Password),

                Mobile = dto.Mobile,

                Iactive = dto.Iactive,

                RoleId = dto.RoleId
            };

            await _userRepository.Add(user);
        }

        public async Task<List<User>> GetAllUsers()
        {
            return await _userRepository.GetAll();
        }


        public async Task<User> Login(LoginUpdateDto dto)
        {
            var user = await _userRepository
                .GetByUsername(dto.UserName);

            if (user == null)
                throw new Exception("کاربر یافت نشد");

            if (!user.Iactive)
                throw new Exception("کاربر غیرفعال است");

            var password =
                PasswordHash.EncodePasswordMd5(dto.Password.Trim());

            if (user.Password != password)
                throw new Exception("رمز عبور اشتباه است");

            return user;
        }



        public async Task<User> GetUserById(int id)
        {
            return await _userRepository.GetUserById(id);
        }

        public async Task UpdateUser(int id, UserCreateDto dto)
        {
            var user = await _userRepository.GetUserById(id);

            if (user == null)
                throw new Exception("User not found");

            user.Name = dto.Name;

            user.UserName = dto.UserName;

            user.Mobile = dto.Mobile;

            user.Iactive = dto.Iactive;

            user.RoleId = dto.RoleId;

            if (!string.IsNullOrEmpty(dto.Password))
            {
                user.Password =
                    PasswordHash.EncodePasswordMd5(dto.Password);
            }

            await _userRepository.Update(user);
        }

        public async Task DeleteUser(int id)
        {
            var user = await _userRepository.GetUserById(id);

            if (user != null)
            {
                await _userRepository.Delete(user);
            }
        }


        public async Task Update(User user)
        {
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
        }
        public async Task<User > GetByUserName(string userName)
        {
            return await _userRepository.GetByUsername(userName);
        }

        public async Task<bool> IsUserNameExists(string userName)
        {
            // این کد چک می‌کنه ببینه یوزری با این نام هست یا نه
            return await _context.Users.AnyAsync(u => u.UserName == userName);
        }

    }
}
