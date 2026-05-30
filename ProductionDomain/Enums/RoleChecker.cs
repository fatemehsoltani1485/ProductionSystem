using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductionDomain.Enums
{
    public  enum  RoleChecker
    {
        [Display(Name = "کاربر")] UsersView = 1,

        [Display(Name = "ایجاد کاربر")] UsersCreate = 2,

        [Display(Name = "ادیت کاربر")] UsersEdit = 3,

        [Display(Name = "حذف کاربر")] UsersDelete = 4,

        [Display(Name = "نقش")] RolesView = 5,

        [Display(Name = "ایجاد نقش")] RolesCreate = 6,

        [Display(Name = "ادیت نقش")] RolesEdit = 7,

        [Display(Name = "حذف نقش")] RolesDelete = 8,

        [Display(Name = "پرسنل")] PersonnelView = 9,

        [Display(Name = "ایجاد پرسنل")] PersonnelCreate = 10,

        [Display(Name = "ادیت پرسنل")] PersonnelEdit = 11,

        [Display(Name = "حذف پرسنل")] PersonnelDelete = 12,

        [Display(Name = "مشتری")] CustomersView = 13,

        [Display(Name = "ایجاد مشتری")] CustomersCreate = 14,

        [Display(Name = "ادیت مشتری")] CustomersEdit = 15,

        [Display(Name = "حذف مشتری")] CustomersDelete = 16,

        [Display(Name = "واحد")] UnitsView = 17,

        [Display(Name = "ایجاد واحد")] UnitsCreate = 18,

        [Display(Name = "ادیت واحد")] UnitsEdit = 19,

        [Display(Name = "حذف واحد")] UnitsDelete = 20,

        [Display(Name = "کالا")] ProductsView = 21,

        [Display(Name = "ایجاد کالا")] ProductsCreate = 22,

        [Display(Name = "ادیت کالا")] ProductsEdit = 23,

        [Display(Name = "حذف کالا")] ProductsDelete = 24,

        [Display(Name = "پارامتر")] ParametersView = 25,

        [Display(Name = "ایجاد پارامتر")] ParametersCreate = 26,

        [Display(Name = "ادیت پارامتر")] ParametersEdit = 27,

        [Display(Name = "حذف پارامتر")] ParametersDelete = 28,

        [Display(Name = "مقادیر")] ParameterValuesView = 29,

        [Display(Name = "ایجاد مقادیر")] ParameterValuesCreate = 30,

        [Display(Name = "ادیت مقادیر")] ParameterValuesEdit = 31,

        [Display(Name = "حذف مقادیر")] ParameterValuesDelete = 32,

        [Display(Name = "سفارش")] OrdersView = 33,

        [Display(Name = "ایجاد سفارش")] OrdersCreate = 34,

        [Display(Name = "ادیت سفارش")] OrdersEdit = 35,

        [Display(Name = "حذف سفارش")] OrdersDelete = 36,

        [Display(Name = "رسید تولید")] ProductionReceiptsView = 37,

        [Display(Name = "ایجاد رسید تولید")] ProductionReceiptsCreate = 38,

        [Display(Name = "ادیت رسید تولید")] ProductionReceiptsEdit = 39,

        [Display(Name = "حذف رسید تولید")] ProductionReceiptsDelete = 40,

        [Display(Name = " گزارش تولید")] ProductionReportsView  = 41,

    }
}
