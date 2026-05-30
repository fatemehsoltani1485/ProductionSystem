using Microsoft.AspNetCore.Mvc;
using ProductionApplication.Interface;
using ProductionApplication.Security;
using ProductionApplication.Services;
using ProductionDomain.DTOs.ProductDto;
using ProductionDomain.Enums;
using ProductionDomain.Utilities;
using System.Linq;
using System.Threading.Tasks;

namespace Presentation.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductService _service;
        private readonly IUnitService _unitService;
        private readonly IParameterService _parameterService;
        private readonly IParameterValueService _valueService;
        private readonly IPermissionService _permissionService;

        public ProductController(IProductService service, IUnitService unitService, IParameterService parameterService, IParameterValueService valueService, IPermissionService permissionService)
        {
            _service = service;
            _unitService = unitService;
            _parameterService = parameterService;
            _valueService = valueService;
            _permissionService = permissionService;
        }
        [PermissionAuthorize(RoleChecker.ProductsView)]

        public async Task<IActionResult> IndexProduct()
        {
            var list = await _service.GetAll();
            return View(list);
        }

        [PermissionAuthorize(RoleChecker.ProductsCreate)]
        public async Task<IActionResult> CreateProduct()
        {
            var dto = new ProductDto
            {
                Units = (await _unitService.GetAll()).ToList(),
                Parameters = (await _parameterService.GetAll()).ToList()
            };

            return View(dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateProduct(ProductDto dto)
        {
            if (!ModelState.IsValid)
            {
                dto.Units = (await _unitService.GetAll()).ToList();
                dto.Parameters = (await _parameterService.GetAll()).ToList();
                return View(dto);
            }

            await _service.Create(dto);
            return RedirectToAction(nameof(IndexProduct));
        }



        [PermissionAuthorize(RoleChecker.ProductsEdit)]

        public async Task<IActionResult> EditProduct(int id)
        {
            var dto = await _service.GetById(id);

            dto.Units = (await _unitService.GetAll()).ToList();
            dto.Parameters = (await _parameterService.GetAll()).ToList();

            return View(dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProduct(int id, ProductDto dto)
        {
            if (!ModelState.IsValid)
            {
                dto.Units = (await _unitService.GetAll()).ToList();
                dto.Parameters = (await _parameterService.GetAll()).ToList();
                return View(dto);
            }

            await _service.Update(id, dto);
            return RedirectToAction(nameof(IndexProduct));
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        [PermissionAuthorize(RoleChecker.ProductsDelete)]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            if (!_permissionService.CheckPermission(RoleChecker.ProductsDelete.ToValue(), User.GetUserId()))
                return Json(new { success = false, Message = "شما دسترسی به این محتوا را ندارید!" });
            await _service.Delete(id);

            TempData["Success"] = "کالا حذف شد";
            return RedirectToAction(nameof(IndexProduct));
        }


        public async Task<JsonResult> GetValues(int parameterId)
        {
            var values = await _valueService.GetByParameterId(parameterId);
            return Json(values);
        }
    }
}