using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ProductionApplication.Interface;
using ProductionApplication.Security;
using ProductionDomain.DTOs.UserDtos;
using ProductionDomain.Enums;
using ProductionDomain.Utilities;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Presentation.Controllers
{
    public class UserController : Controller
    {
        private readonly IUserService _userService;
        private readonly IRoleService _roleService;
        private readonly IPermissionService _permissionService;

        public UserController(IUserService userService, IRoleService roleService, IPermissionService permissionService)
        {
            _userService = userService;
            _roleService = roleService;
            _permissionService = permissionService;
        }

        [PermissionAuthorize(RoleChecker.UsersView)]

        public async Task<IActionResult> IndexUser()
        {
            var users = await _userService.GetAllUsers();
            return View(users);
        }

        [HttpGet]
        [PermissionAuthorize(RoleChecker.UsersCreate)]

        public async Task<IActionResult> CreateUser()
        {
            var roles = await _roleService.GetAllRoles();

            ViewBag.Roles = new SelectList(roles, "Id", "Title");

            return View();
        }


        [HttpPost]
        public async Task<IActionResult> CreateUser(UserCreateDto dto)
        {
            // ۱. چک کن آیا کاربری با این نام کاربری قبلاً در دیتابیس هست؟
            // فرض کردم _userService یک متد مثل GetUserByUserName داشته باشه یا از طریق کانتکست چک کنی
            bool isExist = await _userService.IsUserNameExists(dto.UserName);

            if (isExist)
            {
                ModelState.AddModelError("UserName", "این نام کاربری قبلاً انتخاب شده است.");
            }

            if (!ModelState.IsValid)
            {
                var roles = await _roleService.GetAllRoles();
                ViewBag.Roles = new SelectList(roles, "Id", "Title");
                return View(dto);
            }

            await _userService.CreateUser(dto);
            TempData["Success"] = "کاربر با موفقیت ایجاد شد";

            return RedirectToAction("IndexUser");
        }

        [HttpGet]
        [PermissionAuthorize(RoleChecker.UsersEdit)]

        public async Task<IActionResult> EditUser(int id)
        {
            var user = await _userService.GetUserById(id);
            if (user == null)
                return NotFound();

            
            var dto = new UserUpdateDto
            {
                Name = user .Name,
                UserName = user.UserName,
                Password = user.Password,
                Mobile = user.Mobile,
                RoleId = user .Id,
                Iactive = user.Iactive,
            };

           
            var roles = await _roleService.GetAllRoles();
            ViewBag.Roles = new SelectList(roles, "Id", "Title", user.RoleId);
            return View(dto);
        }


        [HttpPost]
        public async Task<IActionResult> EditUser(UserUpdateDto dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            var user = await _userService.GetUserById(dto.Id);
            if (user == null)
                return NotFound();

            user.Name = dto.Name;
            user.UserName = dto.UserName;
            user.Mobile = dto.Mobile;
            user.RoleId = dto.RoleId;
            user.Iactive = dto.Iactive;

            if (!string.IsNullOrWhiteSpace(dto.Password))
            {
                user.Password = PasswordHash.EncodePasswordMd5(dto.Password);
            }

            await _userService.Update(user);
            return RedirectToAction("IndexUser");
        }




        [HttpGet]
        [PermissionAuthorize(RoleChecker.UsersDelete)]

        public async Task<IActionResult> DeleteUser(int id)
        {
            if (!_permissionService.CheckPermission(RoleChecker.UsersDelete.ToValue(), User.GetUserId()))
                return Json(new { success = false, Message = "شما دسترسی به این محتوا را ندارید!" });
            await _userService.DeleteUser(id);
            TempData["Success"] = "کاربر با موفقیت حذف شد";
            return RedirectToAction(nameof(IndexUser));
        }
        [HttpGet]
        public IActionResult ChangePassword()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ChangePassword(ChangePasswordDto dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            var username = User.FindFirst(ClaimTypes.Name)?.Value;

            var user = await _userService.GetByUserName(username);

            if (user == null)
            {
                ModelState.AddModelError("", "کاربر یافت نشد");
                return View(dto);
            }

            // هش کردن رمز فعلی وارد شده
            var currentPasswordHash =
                PasswordHash.EncodePasswordMd5(dto.CurrentPassword);

            // مقایسه رمز هش شده
            if (user.Password != currentPasswordHash)
            {
                ModelState.AddModelError("CurrentPassword", "رمز فعلی اشتباه است");
                return View(dto);
            }

            // هش کردن رمز جدید
            user.Password =
                PasswordHash.EncodePasswordMd5(dto.NewPassword);

            await _userService.Update(user);

            TempData["Success"] = "رمز عبور با موفقیت تغییر کرد";

            return RedirectToAction(nameof(ChangePassword));
        }

    }
}
