using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductionDomain.DTOs.ProductionReport
{
    public class FilterProductionReportDto
    {
        [Display(Name = "شناسه محصول")]
        [Range(1, int.MaxValue, ErrorMessage = "شناسه محصول باید یک عدد مثبت باشد.")]
        public int? ProductId { get; set; }

        [Display(Name = "شناسه سفارش")]
        [Range(1, int.MaxValue, ErrorMessage = "شناسه سفارش باید یک عدد مثبت باشد.")]
        public int? OrderId { get; set; }

        [Display(Name = "شناسه پارامتر")]
        [Range(1, int.MaxValue, ErrorMessage = "شناسه پارامتر باید یک عدد مثبت باشد.")]
        public int? ParameterId { get; set; }

        [Display(Name = "شناسه‌های مقدار پارامتر")]
        // اگر نیاز است حداقل یک مقدار انتخاب شود، [MinLength(1)] را اضافه کنید
        public List<int> ParameterValueIds { get; set; } = new();

        [Display(Name = "تاریخ شروع")]
        [DataType(DataType.Date, ErrorMessage = "فرمت تاریخ شروع نامعتبر است.")]
        public DateTime? FromDate { get; set; }

        [Display(Name = "تاریخ پایان")]
        [DataType(DataType.Date, ErrorMessage = "فرمت تاریخ پایان نامعتبر است.")]
        public DateTime? ToDate { get; set; }
    }
}