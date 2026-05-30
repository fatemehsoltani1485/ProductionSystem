using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Production.Infra.Data;
using ProductionApplication.Interface;
using ProductionApplication.Security;
using ProductionDomain.DTOs.CustomerDto;
using ProductionDomain.Enums;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using ProductionDomain.Utilities;

namespace Presentation.Controllers
{
    public class CustomerController : Controller
        {
            private readonly ICustomerService _service;
            private readonly IProvinceService _provinceService;
            private readonly ICityService _cityService;
            private readonly ApplicationDBContext _context;
            private readonly IPermissionService _permissionService;

            public CustomerController(ICustomerService service, IProvinceService provinceService, ICityService cityService, ApplicationDBContext context, IPermissionService permissionService)
            {
                _service = service;
                _provinceService = provinceService;
                _cityService = cityService;
                _context = context;
                _permissionService = permissionService;
            }

            // =========================
        // INDEX
        // =========================
        [PermissionAuthorize(RoleChecker.CustomersView)]
        public async Task<IActionResult> IndexCustomer()
            {
                var list = await _service.GetAll();

                return View(list);
            }

        // =========================
        // CREATE GET
        // =========================
        [PermissionAuthorize(RoleChecker.CustomersCreate)]

        public async Task<IActionResult> CreateCustomer()
            {
                var provinces = await _provinceService.GetAll();

                var dto = new CustomerDto
                {
                    Provinces = provinces.ToList()
                };

                return View(dto);
            }

        // =========================
        // CREATE POST
        // =========================
        [HttpPost]
        public async Task<IActionResult> CreateCustomer(CustomerDto dto)
        {
            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            var exist = await _context.Customers
                .AnyAsync(x => x.Code == dto.Code);

            if (exist)
            {
                TempData["Error"] = "کد وارد شده تکراری است";
                return View(dto);
            }

            await _service.Create(dto);

            TempData["Success"] = "مشتری با موفقیت ثبت شد";

            return RedirectToAction("IndexCustomer");
        }


        // EDIT GET

        [PermissionAuthorize(RoleChecker.CustomersEdit)]

        public async Task<IActionResult> EditCustomer(int id)
        {
            var dto = await _service.GetById(id);

            dto.Provinces = await _provinceService.GetAll();

            if (dto.ProvinceId.HasValue)
            {
                dto.Cities = await _cityService.GetByProvinceId(dto.ProvinceId.Value);
            }
            else
            {
                dto.Cities = new List<ProductionDomain.Entities.City>(); // اگر خالی بود لیست تهی بده
            }

            return View(dto);
        }


        // EDIT POST
        [HttpPost]
        public async Task<IActionResult> EditCustomer(CustomerDto dto)
        {
            if (!ModelState.IsValid)
            {
                dto.Provinces = await _provinceService.GetAll();

                if (dto.ProvinceId.HasValue)
                    dto.Cities = await _cityService.GetByProvinceId(dto.ProvinceId.Value);

                return View(dto);
            }

            var exist = await _context.Customers
                .AnyAsync(x => x.Code == dto.Code && x.Id != dto.Id);

            if (exist)
            {
                TempData["Error"] = "کد وارد شده تکراری است";

                dto.Provinces = await _provinceService.GetAll();

                if (dto.ProvinceId.HasValue)
                    dto.Cities = await _cityService.GetByProvinceId(dto.ProvinceId.Value);

                return View(dto);
            }

            await _service.Update(dto.Id.Value, dto);

            TempData["Success"] = "مشتری با موفقیت ویرایش شد";

            return RedirectToAction("IndexCustomer");
        }


        // DELETE

        [HttpPost]
        [PermissionAuthorize(RoleChecker.CustomersDelete)]
        public async Task<IActionResult> DeleteCustomer(int id)
        {
            if(!_permissionService.CheckPermission(RoleChecker.CustomersDelete.ToValue(), User.GetUserId()))
                return Json(new { success = false,  Message = "شما دسترسی به این محتوا را ندارید!"});

            await _service.Delete(id);

            return Json(new { success = true });
        }




        // GET CITIES AJAX

        public async Task<JsonResult> GetCities(int provinceId)
            {
                var cities = await _cityService
                    .GetByProvinceId(provinceId);

                return Json(cities);
            }
        }
    
}
