using Microsoft.AspNetCore.Mvc;
using Production.Infra.Data;
using ProductionApplication.Interface;
using ProductionApplication.Services;
using ProductionDomain.Entities;
using System.Linq;
using System.Threading.Tasks;
namespace Presentation.Controllers
{
    using Microsoft.AspNetCore.Mvc;
    using ProductionApplication.Interface;
    using ProductionApplication.Security;
    using ProductionDomain.DTOs.ParameterValueDto;
    using ProductionDomain.Enums;
    using ProductionDomain.Utilities;
    using System.Threading.Tasks;

    namespace Presentation.Controllers
    {
        public class ParameterValueController : Controller
        {
            private readonly IParameterValueService _service;
            private readonly ApplicationDBContext _context;
            private readonly IPermissionService _permissionService;

            public ParameterValueController(IParameterValueService service, ApplicationDBContext context, IPermissionService permissionService)
            {
                _service = service;
                _context = context;
                _permissionService = permissionService;
            }

            // 📌 Index
            [PermissionAuthorize(RoleChecker.ParameterValuesView)]

            public async Task<IActionResult> IndexParameterValue(int parameterId)
            {
                var list = await _service.GetByParameterId(parameterId);

                ViewBag.ParameterId = parameterId;

                return View(list);
            }

            // 📌 Create
            [HttpPost]
            [PermissionAuthorize(RoleChecker.ParameterValuesCreate)]

            public async Task<IActionResult> Create(ParameterValueDto dto)
            {
                await _service.Create(dto);

                return RedirectToAction("IndexParameterValue", new { parameterId = dto.ParameterId });
            }

            // 📌 Delete
            [HttpPost]
            [PermissionAuthorize(RoleChecker.ParameterValuesDelete)]

            public async Task<IActionResult> Delete(int id, int parameterId)
            {
                if (!_permissionService.CheckPermission(RoleChecker.ParameterValuesDelete.ToValue(), User.GetUserId()))
                    return Json(new { success = false, Message = "شما دسترسی به این محتوا را ندارید!" });
                await _service.Delete(id);

                return RedirectToAction("IndexParameterValue", new { parameterId });
            }
            [HttpPost]
            [PermissionAuthorize(RoleChecker.ParameterValuesEdit)]

            public IActionResult Edit(int id, string value, int parameterId)
            {
                var item = _context.ParameterValues.FirstOrDefault(x => x.Id == id);

                if (item != null)
                {
                    item.Value = value;
                    _context.SaveChanges();
                }

                return RedirectToAction("IndexParameterValue", new { parameterId = parameterId });
            }

        }



    }
}
