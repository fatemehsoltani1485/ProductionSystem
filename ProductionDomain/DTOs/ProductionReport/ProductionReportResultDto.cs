using System;
using System.ComponentModel.DataAnnotations;

namespace ProductionDomain.DTOs.ProductionReport
{
    public class ProductReportDto
    {
        public int Id { get; set; }

        [Display(Name = "ردیف")]
        public int Row { get; set; }

        [Display(Name = "نام محصول")]
        public string ProductTitle { get; set; }

        [Display(Name = "سفارش")]
        public string OrderTitle { get; set; }

        [Display(Name = "تاریخ تولید")]
        [DisplayFormat(DataFormatString = "{0:yyyy/MM/dd HH:mm}", ApplyFormatInEditMode = false)]
        public DateTime CreatedDate { get; set; }

        [Display(Name = "پارامتر")]
        public string ParameterTitle { get; set; }

        [Display(Name = "مقدار پارامتر")]
        public string ParameterValue { get; set; }
    }
}