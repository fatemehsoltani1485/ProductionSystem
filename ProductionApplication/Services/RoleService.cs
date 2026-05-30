using ProductionApplication.Interface;
using ProductionDomain.DTOs.RoleDtos;
using ProductionDomain.Entities;
using ProductionDomain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Production.Infra.Data.Repositories;

namespace ProductionApplication.Services
{
    public class RoleService : IRoleService
    {
        private readonly IRoleRepository _roleRepository;

        public RoleService(IRoleRepository roleRepository)
        {
            _roleRepository = roleRepository;
        }

        public async Task<List<Permission>> GetPermissions()
        {
            return await _roleRepository.GetAllPermissions();
        }

        public async Task<List<Permission>> GetPermissionsByRoleId(int roleId)
        {
            return await _roleRepository.GetPermissionsByRoleId(roleId);
        }
        public async Task<List<Role>> GetAllRoles()
        {
            return await _roleRepository.GetAllRoles();
        }

        public async Task CreateRole(CreateRoleDto dto)
        {
            var existRole = await _roleRepository.GetByTitle(dto.RoleTitle);

            if (existRole != null)
                throw new Exception("این نقش قبلا ثبت شده");

            var role = new Role
            {
                Title = dto.RoleTitle
            };

            await _roleRepository.AddRole(role);

            var permissionIds = new List<int>();

            if (!string.IsNullOrWhiteSpace(dto.PermissionIdsJson))
                permissionIds = JsonConvert.DeserializeObject<List<int>>(dto.PermissionIdsJson);

            if (permissionIds.Any())
            {
                var rolePermissions = permissionIds.Select(permissionId => new RolePermission
                {
                    RoleId = role.Id,
                    PermissionId = permissionId
                }).ToList();

                await _roleRepository.AddRolePermissions(rolePermissions);
            }
        }

        public async Task<Role> GetRoleById(int id)
        {
            return await _roleRepository.GetById(id);
        }

        public async Task UpdateRole(EditRoleDto dto)
        {
            var role = await _roleRepository.GetById(dto.Id);
            if (role == null)
                return;

            role.Title = dto.Title;
            await _roleRepository.Update(role);

            // حذف دسترسی های قبلی
            await _roleRepository.RemoveRolePermissions(dto.Id);

            // ثبت دسترسی های جدید
            foreach (var permissionId in dto.PermissionIds)
            {
                await _roleRepository.AddRolePermission(dto.Id, permissionId);
            }
        }
        public async Task DeleteRole(int id)
        {
            var role = await _roleRepository.GetById(id);
            if (role != null)
            {
               await _roleRepository.Delete(role);
            }
        }




    }



}
