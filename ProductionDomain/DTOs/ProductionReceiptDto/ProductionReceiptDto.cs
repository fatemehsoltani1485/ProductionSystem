using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using ProductionDomain.Entities;

namespace ProductionDomain.DTOs.ProductionReceiptDto
{
    public class ProductionReceiptDto
    {
        public int Id { get; set; }

        [Display(Name = "سفارش")]
        [Required(ErrorMessage = "لطفاً {0} را انتخاب کنید")]
        [Range(1, int.MaxValue, ErrorMessage = "انتخاب {0} الزامی است")]
        public int OrderId { get; set; }

        [Display(Name = "محصول")]
        [Required(ErrorMessage = "لطفاً {0} را انتخاب کنید")]
        [Range(1, int.MaxValue, ErrorMessage = "انتخاب {0} الزامی است")]
        public int ProductId { get; set; }

        [Display(Name = "بارکد")]
        public string Barcode { get; set; }

        [Display(Name = "تاریخ تولید")]
        [Required(ErrorMessage = "لطفاً {0} را وارد کنید")]
        [DataType(DataType.Date, ErrorMessage = "فرمت تاریخ وارد شده صحیح نیست")]
        public DateTime Date { get; set; }

        public List<Order>? Orders { get; set; }
        public List<Parameter>? Parameters { get; set; }
        public List<ParameterValue>? ParameterValues { get; set; }

        public List<int>? SelectedValueIds { get; set; }
    }
}