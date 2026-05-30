using Microsoft.AspNetCore.Mvc;
using ProductionApplication.Interface;
using ProductionApplication.Security;
using ProductionApplication.Services;
using ProductionDomain.DTOs.UnitDtos;
using ProductionDomain.Enums;
using ProductionDomain.Utilities;
using System.Security.Claims;
using System.Threading.Tasks;
namespace Presentation.Controllers
{
    public class UnitController : Controller
    {
        private readonly IUnitService _unitService;
        private readonly IPermissionService _permissionService;

        public UnitController(IUnitService unitService, IPermissionService permissionService)
        {
            _unitService = unitService;
            _permissionService = permissionService;
        }
        [PermissionAuthorize(RoleChecker.UnitsView)]

        public async Task<IActionResult> IndexUnit()
        {
            var units = await _unitService.GetAll();

            return View(units);
        }

        [HttpGet]
        [PermissionAuthorize(RoleChecker.UnitsCreate)]


        public IActionResult CreateUnit()
        {
            return View(new CreateUnitDto());
        }


        [HttpPost]
        public async Task<IActionResult> CreateUnit(CreateUnitDto dto)
        {
            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            await _unitService.Create(dto, userId);

            TempData["Success"] = "واحد با موفقیت ثبت شد";

            return RedirectToAction("IndexUnit");
        }


        [HttpGet]
        [PermissionAuthorize(RoleChecker.UnitsEdit)]

        public async Task<IActionResult> EditUnit(int id)
        {
            var unit = await _unitService.GetById(id);

            var dto = new CreateUnitDto
            {
                Title = unit.Title,
                Type = unit.Type,
                DecimalCount = unit.DecimalCount
            };

            return View(dto);
        }
        [HttpPost]
        public async Task<IActionResult> EditUnit (int id, CreateUnitDto dto)
        {
            await _unitService.Update(id, dto);

            TempData["Success"] = "واحد ویرایش شد";

            return RedirectToAction("IndexUnit");
        }
        [PermissionAuthorize(RoleChecker.UnitsDelete)]

        public async Task<IActionResult> Delete(int id)
        {
            if (!_permissionService.CheckPermission(RoleChecker.UnitsDelete.ToValue(), User.GetUserId()))
                return Json(new { success = false, Message = "شما دسترسی به این محتوا را ندارید!" });
            await _unitService.Delete(id);

            TempData["Success"] = "واحد حذف شد";

            return RedirectToAction("IndexUnit");
        }
    }
}
