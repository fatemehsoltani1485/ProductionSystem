using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ProductionDomain.DTOs.RoleDtos
{
    public class EditRoleDto
    {
        public int Id { get; set; }

        [Display(Name = "عنوان نقش")]
        [Required(ErrorMessage = "لطفاً {0} را وارد کنید.")]
        [MaxLength(100, ErrorMessage = "{0} نمی‌تواند بیشتر از ۱۰۰ کاراکتر باشد.")]
        public string Title { get; set; }

        [Display(Name = "دسترسی‌ها")]
        public List<int> PermissionIds { get; set; } = new List<int>();
    }
}