using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Production.Infra.Data;
using ProductionApplication.Interface;
using ProductionApplication.Security;
using ProductionApplication.Services;
using ProductionDomain.DTOs.ParameterDto;
using ProductionDomain.Enums;
using ProductionDomain.Utilities;
using System.Linq;
using System.Resources;
using System.Threading.Tasks;

namespace Presentation.Controllers
{
  

    public class ParameterController : Controller
    {
        private readonly IParameterService _service;
        private readonly IUnitService _unitService;
        private readonly ApplicationDBContext _context;
        private readonly IPermissionService _permissionService;

        public ParameterController(IParameterService service, IUnitService unitService, ApplicationDBContext context, IPermissionService permissionService)
        {
            _service = service;
            _unitService = unitService;
            _context = context;
            _permissionService = permissionService;
        }

        // 📌 Index
        [PermissionAuthorize(RoleChecker.ParametersView)]
        public async Task<IActionResult> IndexParameter()
        {
            // فقط اون‌هایی که IsDeleted اون‌ها false هست رو بیار
            var list = await _context.Parameters.Where(p => !p.IsDeleted).ToListAsync();
            return View(list);
        }


        // 📌 Create GET
        [PermissionAuthorize(RoleChecker.ParametersCreate)]

        public async Task<IActionResult> CreateParameter()
        {
            var units = await _unitService.GetAll();

            var dto = new ParameterDto
            {
                Units = units.ToList()
            };

            return View(dto);
        }

        // 📌 Create POST
        [HttpPost]
        public async Task<IActionResult> CreateParameter(ParameterDto dto)
        {
            if (!ModelState.IsValid)
            {
                dto.Units = (await _unitService.GetAll()).ToList();
                return View(dto);
            }

            var exist = await _context.Parameters
                .AnyAsync(x => x.Code == dto.Code);

            if (exist)
            {
                TempData["Error"] = "کد وارد شده تکراری است";

                dto.Units = (await _unitService.GetAll()).ToList();

                return View(dto);
            }

            await _service.Create(dto);

            TempData["Success"] = "پارامتر با موفقیت ثبت شد";

            return RedirectToAction("IndexParameter");
        }


        // 📌 Edit GET

        [PermissionAuthorize(RoleChecker.ParametersEdit)]

        public async Task<IActionResult> EditParameter(int id)
        {
            var param = await _service.GetById(id);
            var units = await _unitService.GetAll();

            var dto = new ParameterDto
            {
                Id = param.Id,
                Title = param.Title,
                Code = param.Code,
                UnitId = param.UnitId,
                Units = units.ToList()
            };

            return View(dto);
        }


        // 📌 Edit POST
        [HttpPost]
        public async Task<IActionResult> EditParameter(ParameterDto dto)
        {
            if (!ModelState.IsValid)
            {
                dto.Units = (await _unitService.GetAll()).ToList();
                return View(dto);
            }

            var exist = await _context.Parameters
                .AnyAsync(x => x.Code == dto.Code && x.Id != dto.Id);

            if (exist)
            {
                TempData["Error"] = "کد وارد شده تکراری است";

                dto.Units = (await _unitService.GetAll()).ToList();

                return View(dto);
            }

            await _service.Update(dto.Id, dto);

            TempData["Success"] = "پارامتر با موفقیت ویرایش شد";

            return RedirectToAction("IndexParameter");
        }


        // 📌 Delete

        [HttpPost]
        [PermissionAuthorize(RoleChecker.ParametersDelete)]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            if (!_permissionService.CheckPermission(RoleChecker.ParametersDelete.ToValue(), User.GetUserId()))
                return Json(new { success = false, Message = "شما دسترسی به این محتوا را ندارید!" });

            var param = await _context.Parameters.FindAsync(id);

            param.IsDeleted = true;

            _context.Parameters.Update(param);
            await _context.SaveChangesAsync();

            return RedirectToAction("IndexParameter");
        }

    }
}
