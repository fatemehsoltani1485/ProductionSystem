using ProductionDomain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductionDomain.DTOs.ParameterDto
{
   
    public class ParameterDto
    {
        public int Id { get; set; }

        [Display(Name = "عنوان پارامتر")]
        [Required(ErrorMessage = "لطفاً {0} را وارد کنید")]
        [MaxLength(200, ErrorMessage = "{0} نمی‌تواند بیشتر از ۲۰۰ کاراکتر باشد")]
        public string Title { get; set; }

        [Display(Name = "کد پارامتر")]
        [Required(ErrorMessage = "لطفاً {0} را وارد کنید")]
        [Range(1, int.MaxValue, ErrorMessage = "{0} باید یک عدد مثبت و معتبر باشد")]
        // اگر کد پارامتر باید یکتا باشد، چک کردن تکراری بودن در سرویس انجام شود.
        public int Code { get; set; }

        [Display(Name = "واحد اندازه‌گیری")]
        [Required(ErrorMessage = "لطفاً یک {0} انتخاب کنید")]
        [Range(1, int.MaxValue, ErrorMessage = "انتخاب {0} الزامی است")]
        public int? UnitId { get; set; }


        // برای پر کردن DropDown واحدها در ویو
        public List<Unit>? Units { get; set; }
    }

}
