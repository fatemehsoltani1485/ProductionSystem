using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Production.Infra.Data;
using ProductionApplication.Interface;
using ProductionApplication.Security;
using ProductionDomain.DTOs.ProductionReport;
using ProductionDomain.Enums;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
//using OfficeOpenXml;
namespace Presentation.Controllers
{
    public class ProductionReportController : Controller
    {
        private readonly IProductionReportService _service;
        private readonly ApplicationDBContext _context;

        public ProductionReportController(
            IProductionReportService service,
            ApplicationDBContext context)
        {
            _service = service;
            _context = context;
        }
        [PermissionAuthorize(RoleChecker.ProductionReportsView)]

        public async Task<IActionResult> Index()
        {
            ViewBag.Products = await _context.Products.ToListAsync();
            ViewBag.Orders = await _context.Orders.ToListAsync();
            ViewBag.Parameters = await _context.Parameters.ToListAsync();
            ViewBag.ParameterValues = await _context.ParameterValues.ToListAsync();

            var reports = await _context.ProductionReports
                .Select(x => new ProductReportDto
                {
                    Id = x.Id,
                    ProductTitle = x.Product.Title,
                    OrderTitle = x.Order.Title,
                    ParameterTitle = x.Parameter.Title,
                    ParameterValue = x.ParameterValue.Value,
                    CreatedDate = x.CreatedDate
                }).ToListAsync();

            return View(reports);
        }


        [HttpPost]
        public async Task<IActionResult> Filter(FilterProductionReportDto dto)
        {
            var data = await _service.FilterAsync(dto);

            return PartialView("_ProductionReportTable", data);
        }

        [HttpGet]
        public async Task<IActionResult> Print(FilterProductionReportDto dto)
        {
            var data = await _service.FilterAsync(dto);

            ViewBag.Filter = dto;

            return View(data);
        }


        //    public async Task<IActionResult> ExportExcel(FilterProductionReportDto dto)
        //    {
        //        var data = await _service.FilterAsync(dto);

        //        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

        //        using var package = new ExcelPackage();
        //        var sheet = package.Workbook.Worksheets.Add("گزارش تولید");

        //        // RTL
        //        sheet.View.RightToLeft = true;

        //        // هدرها
        //        var headers = new[]
        //        {
        //    "ردیف", "کالا", "سفارش", "پارامتر", "مقدار", "تاریخ"
        //};

        //        for (int i = 0; i < headers.Length; i++)
        //        {
        //            var cell = sheet.Cells[1, i + 1];
        //            cell.Value = headers[i];

        //            cell.Style.Font.Bold = true;
        //            cell.Style.Font.Color.SetColor(System.Drawing.Color.White);

        //            cell.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
        //            cell.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(0, 70, 127));

        //            cell.Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
        //            cell.Style.VerticalAlignment = OfficeOpenXml.Style.ExcelVerticalAlignment.Center;
        //        }

        //        // داده‌ها
        //        for (int i = 0; i < data.Count; i++)
        //        {
        //            var r = data[i];
        //            int row = i + 2;

        //            sheet.Cells[row, 1].Value = i + 1;
        //            sheet.Cells[row, 2].Value = r.ProductTitle ?? "-";
        //            sheet.Cells[row, 3].Value = r.OrderTitle ?? "-";
        //            sheet.Cells[row, 4].Value = r.ParameterTitle ?? "-";
        //            sheet.Cells[row, 5].Value = r.ParameterValue ?? "-";
        //            sheet.Cells[row, 6].Value = r.CreatedDate.ToString("yyyy/MM/dd");

        //            // ZEBRA (یک در میان)
        //            if (i % 2 == 0)
        //            {
        //                using var range = sheet.Cells[row, 1, row, 6];
        //                range.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
        //                range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(240, 244, 250));
        //            }

        //            // وسط‌چین کردن دیتا
        //            sheet.Cells[row, 1, row, 6].Style.HorizontalAlignment =
        //                OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
        //        }

        //        // Border کل جدول
        //        using (var range = sheet.Cells[1, 1, data.Count + 1, 6])
        //        {
        //            range.Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
        //            range.Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
        //            range.Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
        //            range.Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
        //        }

        //        // AutoFit
        //        sheet.Cells[sheet.Dimension.Address].AutoFitColumns();

        //        // Freeze header
        //        sheet.View.FreezePanes(2, 1);

        //        var stream = new MemoryStream(package.GetAsByteArray());
        //        return File(stream,
        //            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
        //            "ProductionReport.xlsx");
        //    }




    }
}