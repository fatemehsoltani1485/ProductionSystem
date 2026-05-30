using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using ProductionDomain.Entities;

namespace ProductionDomain.DTOs.OrderDto
{
    public class OrderDto
    {
        public int Id { get; set; }

        [Display(Name = "عنوان سفارش")]
        [Required(ErrorMessage = "لطفاً {0} را وارد کنید")]
        [MaxLength(200, ErrorMessage = "{0} نمی‌تواند بیشتر از ۲۰۰ کاراکتر باشد")]
        public string Title { get; set; }


        [Display(Name = "کد سفارش")]
        [Required(ErrorMessage = "لطفاً {0} را وارد کنید")]
        [Range(1, int.MaxValue, ErrorMessage = "{0} باید یک عدد مثبت و معتبر باشد")]
        public int Code { get; set; }


        [Display(Name = "مشتری")]
        [Required(ErrorMessage = "لطفاً یک {0} انتخاب کنید")]
        [Range(1, int.MaxValue, ErrorMessage = "انتخاب {0} الزامی است")]
        public int CustomerId { get; set; }


        [Display(Name = "محصول")]
        [Required(ErrorMessage = "لطفاً یک {0} انتخاب کنید")]
        [Range(1, int.MaxValue, ErrorMessage = "انتخاب {0} الزامی است")]
        public int ProductId { get; set; }


        [Display(Name = "تاریخ تحویل")]
        [Required(ErrorMessage = "لطفاً تاریخ تحویل را تعیین کنید")]
        public string DeliveryDateShamsi { get; set; }


        // لیست‌هایی که برای پر کردن DropDown در ویو استفاده می‌شوند
        public List<Customer>? Customers { get; set; }
        public List<Product>? Products { get; set; }
    }
}