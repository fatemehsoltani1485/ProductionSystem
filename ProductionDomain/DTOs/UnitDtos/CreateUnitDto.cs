using ProductionDomain.Enums;
using System.ComponentModel.DataAnnotations;

namespace ProductionDomain.DTOs.UnitDtos
{
    public class CreateUnitDto
    {
        [Display(Name = "عنوان واحد")]
        [Required(ErrorMessage = "لطفاً {0} را وارد کنید.")]
        [MaxLength(100, ErrorMessage = "{0} نمی‌تواند بیشتر از ۱۰۰ کاراکتر باشد.")]
        public string Title { get; set; }

        [Display(Name = "نوع واحد")]
        [Required(ErrorMessage = "لطفاً {0} را انتخاب کنید.")]
        public UnitType Type { get; set; }

        [Display(Name = "تعداد ارقام اعشار")]
        [Range(0, 10, ErrorMessage = "{0} باید بین ۰ تا ۱۰ باشد.")]
        public int DecimalCount { get; set; }
    }
}