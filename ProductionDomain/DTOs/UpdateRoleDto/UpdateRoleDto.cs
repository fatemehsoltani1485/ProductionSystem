using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using ProductionDomain.DTOs.PermissionDto; // فضای نام PermissionDto را اضافه کنید

namespace ProductionDomain.DTOs.UpdateRoleDto
{
    public class UpdateRoleDto
    {
        public int Id { get; set; }

        [Display(Name = "عنوان نقش")]
        [Required(ErrorMessage = "لطفاً {0} را وارد کنید.")]
        [MaxLength(100, ErrorMessage = "{0} نمی‌تواند بیشتر از ۱۰۰ کاراکتر باشد.")]
        public string Title { get; set; }

        [Display(Name = "همه دسترسی‌ها")]
        // این لیست برای نمایش در ویو است و نیازی به اعتبارسنجی ندارد
        public List<PermissionDto.PermissionDto> Permissions { get; set; } = new List<PermissionDto.PermissionDto>();

        [Display(Name = "دسترسی‌های انتخاب شده")]
        // اگر انتخاب حداقل یک دسترسی اجباری است، از [MinLength(1)] استفاده کنید
        public List<int> SelectedPermissions { get; set; } = new List<int>();
    }
}