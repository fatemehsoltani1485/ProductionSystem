using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductionDomain.DTOs.ParameterValueDto
{

    public class ParameterValueDto
    {
        public int Id { get; set; }

        [Display(Name = "مقدار پارامتر")]
        [Required(ErrorMessage = "لطفاً {0} را وارد کنید")]
        [MaxLength(500, ErrorMessage = "{0} نمی‌تواند بیشتر از ۵۰۰ کاراکتر باشد")]
        public string Value { get; set; }

        [Display(Name = "پارامتر")]
        [Required(ErrorMessage = "لطفاً {0} را انتخاب کنید")]
        [Range(1, int.MaxValue, ErrorMessage = "انتخاب {0} الزامی است")]
        public int ParameterId { get; set; }
    }

}
