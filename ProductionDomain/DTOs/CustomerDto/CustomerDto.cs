#nullable enable // ✅ اضافه شد برای فعال کردن nullable context

using ProductionDomain.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductionDomain.DTOs.CustomerDto
{
    public class CustomerDto
    {
        public int? Id { get; set; }

        [Required(ErrorMessage = "عنوان مشتری الزامی است")] 
        [StringLength(100, ErrorMessage = "عنوان مشتری حداکثر ۱۰۰ کاراکتر باشد")] 
        public string Title { get; set; } = null!; 

        [Required(ErrorMessage = "کد مشتری الزامی است")] 
        public int Code { get; set; } 

        [Required(ErrorMessage = "شماره موبایل الزامی است")]
        [RegularExpression(@"^09\d{9}$", ErrorMessage = "شماره موبایل معتبر نیست (مثال: 09123456789)")]
        public string Mobile { get; set; } = null!; 

        [StringLength(300, ErrorMessage = "آدرس حداکثر ۳۰۰ کاراکتر باشد")]
        public string? Address { get; set; }

        [Required(ErrorMessage = "لطفا استان را انتخاب کنید")]
        public int? ProvinceId { get; set; } 

        [Required(ErrorMessage = "شهر را انتخاب کنید")]
        public int? CityId { get; set; } 

        public List<Province>? Provinces { get; set; }
        public List<City>? Cities { get; set; }
    }
}