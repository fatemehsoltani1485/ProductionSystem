using Microsoft.AspNetCore.Mvc;
using Production.Infra.Data;
using ProductionApplication.Interface;
using ProductionApplication.Security;
using ProductionApplication.Services;
using ProductionDomain.DTOs.RoleDtos;
using ProductionDomain.Enums;
using ProductionDomain.Utilities;
using System ;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Presentation.Controllers
{
    public class RoleController : Controller
    {
        private readonly IRoleService _roleService;
        private readonly IPermissionService _permissionService;
        private readonly ApplicationDBContext _context;

        public RoleController(IRoleService roleService, IPermissionService permissionService, ApplicationDBContext context)
        {
            _roleService = roleService;
            _permissionService = permissionService;
            _context = context;
        }

        [HttpGet]
        [PermissionAuthorize(RoleChecker.RolesView)]
        public async Task<IActionResult> Index()
        {
            var roles = await _roleService.GetAllRoles();
            return View(roles);
        }


        [HttpGet]
        [PermissionAuthorize(RoleChecker.RolesCreate)]

        public async Task<IActionResult> Create()
        {
            // ۱. گرفتن لیست از سرویس
            var permissions = await _permissionService.GetAllPermissions();

            // ۲. ریختن لیست توی مدل
            var model = new CreateRoleDto
            {
                AllPermissions = permissions.Select(p => new ProductionDomain.DTOs.PermissionDto.PermissionDto
                {
                    Id = p.Id,
                    Title = p.Title,
                   
                }).ToList(),
                PermissionIds = new List<int>() // لیست خالی برای شروع
            };

            // ۳. پاس دادن مدل به ویو
            return View(model);
        }











        [HttpPost]
      
        public async Task<IActionResult> Create(CreateRoleDto dto)
        {
            if (!ModelState.IsValid)
            {
                // تبدیل لیست Entity به DTO
                var permissions = await _permissionService.GetAllPermissions();
                dto.AllPermissions = permissions.Select(p => new ProductionDomain.DTOs.PermissionDto.PermissionDto
                {
                    Id = p.Id,
                    Title = p.Title,
                    
                }).ToList();

                return View(dto);
            }

            try
            {
                await _roleService.CreateRole(dto);
                TempData["Success"] = "نقش جدید با موفقیت ثبت شد";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "خطایی در ثبت رخ داد: " + ex.Message);

                // اینجا هم باید دوباره لیست رو پر و تبدیل کنی
                var permissions = await _permissionService.GetAllPermissions();
                dto.AllPermissions = permissions.Select(p => new ProductionDomain.DTOs.PermissionDto.PermissionDto
                {
                    Id = p.Id,
                    Title = p.Title,
                  
                }).ToList();

                return View(dto);
            }
        }



        [HttpGet]
        [PermissionAuthorize(RoleChecker.RolesEdit)]
        public async Task<IActionResult> Edit(int id)
        {
            var role = await _roleService.GetRoleById(id);
            if (role == null) return NotFound();

            var permissions = await _permissionService.GetAllPermissions();
            var rolePermissions = await _roleService.GetPermissionsByRoleId(id);

            var dto = new EditRoleDto
            {
                Id = role.Id,
                Title = role.Title,
                // فرض می‌کنیم PermissionIds لیستی از int هست
                PermissionIds = rolePermissions.Select(p => p.Id).ToList()
            };

            ViewBag.Permissions = permissions;
            return View(dto);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(EditRoleDto dto)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Permissions = await _permissionService.GetAllPermissions();
                return View(dto);
            }

            await _roleService.UpdateRole(dto);
            TempData["Success"] = "نقش با موفقیت ویرایش شد";
            return RedirectToAction("Index");
        }

        [PermissionAuthorize(RoleChecker.RolesDelete)]
        public IActionResult Delete(int id)
        {
            if (!_permissionService.CheckPermission(RoleChecker.RolesDelete.ToValue(), User.GetUserId()))
                return Json(new { success = false, Message = "شما دسترسی به این محتوا را ندارید!" });
            var role = _context.Roles.Find(id);
            if (role == null) return NotFound();

            role.IsDeleted = true;
            _context.SaveChanges();

            TempData["Success"] = "نقش با موفقیت حذف شد";
            return RedirectToAction("Index");
        }
    }
}
