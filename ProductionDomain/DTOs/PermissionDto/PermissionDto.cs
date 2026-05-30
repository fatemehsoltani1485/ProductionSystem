using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductionDomain.DTOs.PermissionDto
{

    public class PermissionDto
    {
        public int Id { get; set; }

        [Display(Name = "عنوان دسترسی")]
        [Required(ErrorMessage = "لطفاً {0} را وارد کنید")]
        [MaxLength(200, ErrorMessage = "{0} نمی‌تواند بیشتر از ۲۰۰ کاراکتر باشد")]
        public string Title { get; set; }

        [Display(Name = "مقدار دسترسی")]
        [Required(ErrorMessage = "لطفاً {0} را وارد کنید")]
        [MaxLength(200, ErrorMessage = "{0} نمی‌تواند بیشتر از ۲۰۰ کاراکتر باشد")]
        public string Value { get; set; }

        public int? ParentId { get; set; }
    }

}
