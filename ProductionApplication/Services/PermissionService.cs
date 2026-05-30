using ProductionApplication.Interface;
using ProductionDomain.DTOs.PermissionDto;
using ProductionDomain.DTOs.RoleDtos;
using ProductionDomain.Entities;
using ProductionDomain.Interfaces;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Production.Infra.Data;

namespace ProductionApplication.Services
{
    public class PermissionService : IPermissionService
    {
        private readonly IPermissionRepository _permissionRepository;
        private readonly ApplicationDBContext _context;
        public PermissionService(IPermissionRepository permissionRepository , ApplicationDBContext context) 
        {
            _permissionRepository = permissionRepository;
            _context = context;
        }

        public async Task<List<PermissionDto>> GetAll()
        {
            var list = await _context.Permissions
                .Select(x => new PermissionDto
                {
                    Id = x.Id,
                    Title = x.Title,
                })
                .ToListAsync();

            return list;
        }


        public async Task<List<Permission>> GetAllPermissions()
        {
            return await _permissionRepository.GetAll();
        }

        public bool CheckPermission(int permissionId, int userId)
        {
            return _permissionRepository.CheckPermission(permissionId, userId);
        }
    }
}