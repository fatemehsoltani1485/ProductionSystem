using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Production.Infra.Data;
using ProductionApplication.Interface;
using ProductionApplication.Security;
using ProductionDomain.DTOs.ProductionReceiptDto;
using ProductionDomain.Enums;
using System;
using System.Threading.Tasks;
using ProductionDomain.Utilities;

namespace Presentation.Controllers
{
    
        public class ProductionReceiptController : Controller
        {
            private readonly IProductionReceiptService _service;
            private readonly IOrderService _orderService;
            private readonly IParameterService _parameterService;
            private readonly ApplicationDBContext _context;
            private readonly IPermissionService _permissionService;

            public ProductionReceiptController(IProductionReceiptService service, IOrderService orderService, IParameterService parameterService, ApplicationDBContext context, IPermissionService permissionService)
            {
                _service = service;
                _orderService = orderService;
                _parameterService = parameterService;
                _context = context;
                _permissionService = permissionService;
            }

            // INDEX
        [PermissionAuthorize(RoleChecker.ProductionReceiptsView)]

        public async Task<IActionResult> IndexProductionReceipt()
        {
            var list = await _context.ProductionReceipts
                .Include(x => x.Order)
                .Include(x => x.Product)
                .Include(x => x.Values)
                    .ThenInclude(v => v.ParameterValue)
                        .ThenInclude(p => p.Parameter)
                .ToListAsync();

            return View(list);
        }


        // CREATE GET
        [PermissionAuthorize(RoleChecker.ProductionReceiptsCreate)]

        public async Task<IActionResult> CreateProductionReceipt()
            {
                var dto = new ProductionReceiptDto
                {
                    Orders = await _orderService.GetAll(),
                    Parameters = await _parameterService.GetAll(),
                    ParameterValues = await _context.ParameterValues.ToListAsync(),
                    Date = DateTime.Now
                };

                return View(dto);
            }

            // CREATE POST
            [HttpPost]
            public async Task<IActionResult> CreateProductionReceipt(ProductionReceiptDto dto)
            {
                await _service.Create(dto);

                return RedirectToAction("IndexProductionReceipt");
            }

        // EDIT GET
        [PermissionAuthorize(RoleChecker.ProductionReceiptsEdit)]

        public async Task<IActionResult> EditProductionReceipt(int id)
            {
                var dto = await _service.GetById(id);

                dto.Orders = await _orderService.GetAll();
                dto.Parameters = await _parameterService.GetAll();
                dto.ParameterValues = await _context.ParameterValues.ToListAsync();

                return View(dto);
            }

            // EDIT POST
            [HttpPost]
            public async Task<IActionResult> EditProductionReceipt(int id, ProductionReceiptDto dto)
            {
                await _service.Update(id, dto);

                return RedirectToAction("IndexProductionReceipt");
            }

            // DELETE
            [HttpPost]
            [PermissionAuthorize(RoleChecker.ProductionReceiptsDelete)]

        public async Task<IActionResult> Delete(int id)
            {
                if (!_permissionService.CheckPermission(RoleChecker.ProductionReceiptsDelete.ToValue(), User.GetUserId()))
                    return Json(new { success = false, Message = "شما دسترسی به این محتوا را ندارید!" });
                await _service.Delete(id);

                return Ok();
            }

            // GET PRODUCT BY ORDER
            public async Task<JsonResult> GetProduct(int orderId)
            {
                var order = await _context.Orders
                    .Include(x => x.Product)
                    .FirstOrDefaultAsync(x => x.Id == orderId);

                return Json(order.Product);
            }

            // PRINT
            public async Task<IActionResult> Print(int id)
            {
                var data = await _context.ProductionReceipts
                    .Include(x => x.Order)
                    .Include(x => x.Product)
                    .Include(x => x.Values)
                    .ThenInclude(x => x.Parameter)
                    .Include(x => x.Values)
                    .ThenInclude(x => x.ParameterValue)
                    .FirstOrDefaultAsync(x => x.Id == id);

                return View(data);
            }
        }
    
}
