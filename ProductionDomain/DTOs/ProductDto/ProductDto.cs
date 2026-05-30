using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using ProductionDomain.Entities;

namespace ProductionDomain.DTOs.ProductDto
{
    public class ProductDto
    {
        public int Id { get; set; }

        [Display(Name = "عنوان محصول")]
        [Required(ErrorMessage = "لطفاً {0} را وارد کنید")]
        [MaxLength(250, ErrorMessage = "{0} نمی‌تواند بیشتر از ۲۵۰ کاراکتر باشد")]
        public string Title { get; set; }

        [Display(Name = "کد محصول")]
        [Required(ErrorMessage = "لطفاً {0} را وارد کنید")]
        [Range(1, int.MaxValue, ErrorMessage = "{0} باید یک عدد مثبت و معتبر باشد")]
        public int Code { get; set; }

        [Display(Name = "واحد")]
        [Required(ErrorMessage = "لطفاً یک {0} انتخاب کنید")]
        [Range(1, int.MaxValue, ErrorMessage = "انتخاب {0} الزامی است")]
        public int UnitId { get; set; }

        public List<Unit>? Units { get; set; }

        public List<Parameter>? Parameters { get; set; }

        public List<ProductParameterDto> ProductParameters { get; set; } = new List<ProductParameterDto>();
    }

    public class ProductParameterDto
    {
        [Display(Name = "شناسه پارامتر")]
        [Range(1, int.MaxValue, ErrorMessage = "انتخاب {0} الزامی است")]
        public int ParameterId { get; set; }

        [Display(Name = "شناسه مقدار")]
        [Range(1, int.MaxValue, ErrorMessage = "انتخاب {0} الزامی است")]
        public int ValueId { get; set; }

        [Display(Name = "عنوان پارامتر")]
        public string ParameterTitle { get; set; }

        [Display(Name = "مقدار پارامتر")]
        public string ValueText { get; set; }
    }
}