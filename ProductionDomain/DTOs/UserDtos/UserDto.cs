using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductionDomain.DTOs.UserDtos
{
  
        public class UserCreateDto 
        {
            [Display(Name = "نام")]
            [Required(ErrorMessage = "نام الزامی است")]
            public string Name { get; set; }

            [Display(Name = "نام کاربری")]
            [Required(ErrorMessage = "نام کاربری الزامی است")]
            public string UserName { get; set; }

            [Display(Name = "رمز عبور")]
            [Required(ErrorMessage = "رمز عبور الزامی است")]
            [DataType(DataType.Password)]
            public string Password { get; set; }

        [Required(ErrorMessage = "شماره موبایل الزامی است")]
        [RegularExpression(@"^09\d{9}$", ErrorMessage = "شماره موبایل معتبر نیست")] 
        public string Mobile { get; set; }


        [Display(Name = "نقش")]
        [Required(ErrorMessage = "انتخاب نقش الزامی است")]
            public int RoleId { get; set; }


        [Display(Name = "فعال")]
            public bool Iactive { get; set; }
        }
    

}
