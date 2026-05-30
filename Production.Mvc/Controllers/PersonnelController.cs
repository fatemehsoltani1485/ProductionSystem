using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Production.Infra.Data;
using ProductionApplication.Interface;
using ProductionApplication.Security;
using ProductionDomain.DTOs.PersonnelDto;
using ProductionDomain.Entities;
using ProductionDomain.Enums;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ProductionDomain.Utilities;

namespace Presentation.Controllers
{
    public class PersonnelController : Controller
        {
            private readonly IPersonnelService _service;
            private readonly IProvinceService _provinceService;
            private readonly ICityService _cityService;
            private readonly ApplicationDBContext _context;
            private readonly IPermissionService _permissionService;

        public PersonnelController(IPersonnelService service, IProvinceService provinceService, ICityService cityService, ApplicationDBContext context, IPermissionService permissionService)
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
        [PermissionAuthorize(RoleChecker.PersonnelView)]

        public async Task<IActionResult> IndexPersonnel()
            {
                var list = await _service.GetAll();

                return View(list);
            }

        // =========================
        // CREATE GET
        // =========================
        [HttpGet]
        [PermissionAuthorize(RoleChecker.PersonnelCreate)]

        public async Task<IActionResult> CreatePersonnel()
        {
            var dto = new PersonnelDto
            {
                Provinces = await _provinceService.GetAll(),
                Cities = new List<City>() 
            };

            return View(dto);
        }


        // =========================
        // CREATE POST
        // =========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreatePersonnel(PersonnelDto dto)
        {
            if (!ModelState.IsValid)
            {
                dto.Provinces = await _provinceService.GetAll();

                if (dto.ProvinceId.HasValue && dto.ProvinceId.Value > 0)
                {
                    dto.Cities = await _cityService.GetByProvinceId(dto.ProvinceId.Value);
                }
                else
                {
                    dto.Cities = new List<City>();
                }

                return View(dto);
            }

            var exist = await _context.Personnels
                .AnyAsync(x => x.Code == dto.Code);

            if (exist)
            {
                TempData["Error"] = "کد وارد شده تکراری است";

                dto.Provinces = await _provinceService.GetAll();

                if (dto.ProvinceId.HasValue && dto.ProvinceId.Value > 0)
                {
                    dto.Cities = await _cityService.GetByProvinceId(dto.ProvinceId.Value);
                }
                else
                {
                    dto.Cities = new List<City>();
                }

                return View(dto);
            }

            await _service.Create(dto);

            TempData["Success"] = "پرسنل با موفقیت ثبت شد";

            return RedirectToAction("IndexPersonnel");
        }




        // EDIT GET
        [PermissionAuthorize(RoleChecker.PersonnelEdit)]

        public async Task<IActionResult> EditPersonnel(int id)
        {
            var dto = await _service.GetById(id);

            dto.Provinces = await _provinceService.GetAll();

            if (dto.ProvinceId.HasValue)
            {
                dto.Cities = await _cityService.GetByProvinceId(dto.ProvinceId.Value);
            }
            else
            {
                dto.Cities = new List<City>();
            }

            return View(dto);
        }


        // =========================
        // EDIT POST
        // =========================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditPersonnel(PersonnelDto dto)
        {
            if (!ModelState.IsValid)
            {
                dto.Provinces = await _provinceService.GetAll();

                // اصلاح اول: اضافه کردن .Value
                if (dto.ProvinceId.HasValue && dto.ProvinceId.Value > 0)
                {
                    dto.Cities = await _cityService.GetByProvinceId(dto.ProvinceId.Value);
                }
                else
                {
                    dto.Cities = new List<City>();
                }
                return View(dto);
            }

            await _service.Update(dto.Id.Value, dto);

            TempData["Success"] = "پرسنل ویرایش شد";
            return RedirectToAction("IndexPersonnel");
        }


        // =========================
        // DELETE
        // =========================
        [HttpPost]
        [PermissionAuthorize(RoleChecker.PersonnelDelete)]

        public async Task<IActionResult> Delete(int id)
            {
                if (!_permissionService.CheckPermission(RoleChecker.PersonnelDelete.ToValue(), User.GetUserId()))
                    return Json(new { success = false, Message = "شما دسترسی به این محتوا را ندارید!" });
                await _service.Delete(id);

                return Ok();
            }

            // =========================
            // GET CITIES AJAX
            // =========================
            public async Task<JsonResult> GetCities(int provinceId)
            {
                var cities = await _cityService
                    .GetByProvinceId(provinceId);

                return Json(cities);
            }
        }
    
}
