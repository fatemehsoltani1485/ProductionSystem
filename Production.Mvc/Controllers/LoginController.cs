using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductionApplication.Interface;
using ProductionDomain.DTOs.LoginDtos;
using System.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;

namespace Presentation.Controllers
{
    [AllowAnonymous]
    public class LoginController : Controller
    {
        private readonly IUserService _userService;

        public LoginController(IUserService userService)
        {
            _userService = userService;
        }

        // نمایش صفحه لاگین
        public IActionResult Login()
        {
            return View();
        }

        // ارسال فرم لاگین
        [HttpPost]
        public async Task<IActionResult> Login(LoginUpdateDto dto)
        {
            try
            {
                var user = await _userService.Login(dto);

                if (user == null)
                {
                    ViewBag.Error = "User not found or password is wrong";
                    return View(dto);
                }

                // Claims
                var claims = new List<Claim>
                {
                    // یوزرنیم
                    new Claim(ClaimTypes.Name, user.UserName),

                    // اسم واقعی
                    new Claim("FullName", user.Name ?? ""),

                    // آیدی
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString())
                };

                var identity = new ClaimsIdentity(
                    claims,
                    CookieAuthenticationDefaults.AuthenticationScheme);

                var principal = new ClaimsPrincipal(identity);

                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    principal
                );

                // بعد از لاگین موفق
                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View(dto);
            }

        }


        [Authorize]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(
                CookieAuthenticationDefaults.AuthenticationScheme);

            return RedirectToAction("Login", "Login");
        }

      
    

}
}