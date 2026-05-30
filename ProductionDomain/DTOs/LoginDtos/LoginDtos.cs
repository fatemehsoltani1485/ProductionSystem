using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductionDomain.DTOs.LoginDtos
{
    public  class LoginUpdateDto
    {
        [Display(Name = "نام کاربری")]

        public string UserName { get; set; }

        [Display(Name = "رمز عبور")]
        public string Password { get; set; }
    }
}
