using ProductionDomain.Entities;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ProductionDomain.DTOs.PersonnelDto
{
    public class PersonnelDto
    {
        public int? Id { get; set; }

        [Required(ErrorMessage = "عنوان پرسنل الزامی است")]
        [StringLength(100, ErrorMessage = "عنوان پرسنل حداکثر ۱۰۰ کاراکتر باشد")]
        public string Title { get; set; }

        [Required(ErrorMessage = "کد پرسنلی الزامی است")]
        [Range(1, int.MaxValue, ErrorMessage = "کد باید عدد مثبت باشد")]
        public int Code { get; set; }

        [Required(ErrorMessage = "شماره موبایل الزامی است")]
        [RegularExpression(@"^09\d{9}$", ErrorMessage = "شماره موبایل معتبر نیست (مثال: 09123456789)")]
        public string Mobile { get; set; }

        [StringLength(300, ErrorMessage = "آدرس حداکثر ۳۰۰ کاراکتر باشد")]
        public string? Address { get; set; }

        [Required(ErrorMessage = "لطفا استان را انتخاب کنید")]
        public int? ProvinceId { get; set; } 


        [Required(ErrorMessage = "شهر را انتخاب کنید")]
        [Range(1, int.MaxValue, ErrorMessage = "شهر معتبر نیست")]
        public int CityId { get; set; }

        public List<Province>? Provinces { get; set; }
        public List<City>? Cities { get; set; }
    }
}