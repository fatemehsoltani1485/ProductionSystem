using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using ProductionDomain.DTOs.PermissionDto; // فضای نام PermissionDto را اضافه کنید

namespace ProductionDomain.DTOs.RoleDtos
{
    public class CreateRoleDto
    {
        [Display(Name = "عنوان نقش")]
        [Required(ErrorMessage = "لطفاً {0} را وارد کنید.")]
        [MaxLength(100, ErrorMessage = "{0} نمی‌تواند بیشتر از ۱۰۰ کاراکتر باشد.")]
        public string RoleTitle { get; set; }

        [Display(Name = "دسترسی‌ها")]
        // اگر انتخاب حداقل یک دسترسی اجباری است، از [MinLength(1)] استفاده کنید
        public List<int> PermissionIds { get; set; } = new List<int>();

        public string PermissionIdsJson { get; set; }

        [Display(Name = "همه دسترسی‌ها")]
        // این لیست برای نمایش در ویو است و نیازی به اعتبارسنجی ندارد
        public List<PermissionDto.PermissionDto> AllPermissions { get; set; } = new List<PermissionDto.PermissionDto>();
    }
}