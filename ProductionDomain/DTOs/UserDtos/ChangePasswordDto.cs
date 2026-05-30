using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductionDomain.DTOs.UserDtos
{
   
    public class ChangePasswordDto
    {
        [Required(ErrorMessage = "رمز فعلی را وارد کنید")]
        public string CurrentPassword { get; set; }

        [Required(ErrorMessage = "رمز جدید را وارد کنید")]
        public string NewPassword { get; set; }

        [Required(ErrorMessage = "تکرار رمز جدید را وارد کنید")]
        [Compare("NewPassword", ErrorMessage = "رمز جدید با تکرار آن متفاوت است")]
        public string ConfirmPassword { get; set; }
    }
}
