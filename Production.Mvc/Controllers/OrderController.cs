using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Production.Infra.Data;
using ProductionApplication.Interface;
using ProductionApplication.Security;
using ProductionDomain.DTOs.OrderDto;
using ProductionDomain.Enums;
using System.Threading.Tasks;
using ProductionDomain.Utilities;

namespace Presentation.Controllers
{
    public class OrderController : Controller
        {
            private readonly IOrderService _service;
            private readonly ICustomerService _customerService;
            private readonly IProductService _productService;
            private readonly ApplicationDBContext _context;
            private readonly IPermissionService _permissionService;

            public OrderController(IOrderService service, ICustomerService customerService, IProductService productService, ApplicationDBContext context, IPermissionService permissionService)
            {
                _service = service;
                _customerService = customerService;
                _productService = productService;
                _context = context;
                _permissionService = permissionService;
            }

            // INDEX
        [PermissionAuthorize(RoleChecker.OrdersView)]

        public async Task<IActionResult> IndexOrder()
            {
                var list = await _service.GetAll();
                return View(list);
            }

            [PermissionAuthorize(RoleChecker.OrdersCreate)]
            public async Task<IActionResult> CreateOrder()
            {
                var dto = new OrderDto
                {
                    Customers = await _customerService.GetAll(),
                    Products = await _productService.GetAll()
                };

                return View(dto);
            }

            [HttpPost]
            [ValidateAntiForgeryToken]
            public async Task<IActionResult> CreateOrder(OrderDto dto)
            {
                // دوباره پر کردن dropdown ها
                dto.Customers = await _customerService.GetAll();
                dto.Products = await _productService.GetAll();

                if (!ModelState.IsValid)
                {
                    return View(dto);
                }

                var exist = await _context.Orders
                    .AnyAsync(x => x.Code == dto.Code);

                if (exist)
                {
                    ModelState.AddModelError("Code", "کد وارد شده تکراری است");

                    return View(dto);
                }

                await _service.Create(dto);

                TempData["Success"] = "سفارش با موفقیت ثبت شد";

                return RedirectToAction(nameof(IndexOrder));
            }

        // EDIT GET
        [PermissionAuthorize(RoleChecker.OrdersEdit)]

        public async Task<IActionResult> EditOrder(int id)
            {
                var dto = await _service.GetById(id);

                dto.Customers = await _customerService.GetAll();
                dto.Products = await _productService.GetAll();

                return View(dto);
            }

        // EDIT POST
        [HttpPost]
        public async Task<IActionResult> EditOrder(int id, OrderDto dto)
        {
            if (!ModelState.IsValid)
            {
                return View(dto);
            }

            var exist = await _context.Orders
                .AnyAsync(x => x.Code == dto.Code && x.Id != id);

            if (exist)
            {
                TempData["Error"] = "کد وارد شده تکراری است";
                return View(dto);
            }

            await _service.Update(id, dto);

            TempData["Success"] = "سفارش با موفقیت ویرایش شد";

            return RedirectToAction("IndexOrder");
        }

        // DELETE
        [HttpPost]
        [PermissionAuthorize(RoleChecker.OrdersDelete)]

        public async Task<IActionResult> Delete(int id)
            {
                if (!_permissionService.CheckPermission(RoleChecker.OrdersDelete.ToValue(), User.GetUserId()))
                    return Json(new { success = false, Message = "شما دسترسی به این محتوا را ندارید!" });
                await _service.Delete(id);

                return Ok();
            }
        }
    
}
