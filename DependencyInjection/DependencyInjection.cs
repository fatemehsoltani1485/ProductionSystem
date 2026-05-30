using Microsoft.Extensions.DependencyInjection;
using Production.Infra.Data.Repositories;
using ProductionApplication.Interface;
using ProductionApplication.Services;
using Production.Infra.Data.Repositories.Production.Infra.Data.Repositories;
using ProductionApplication.Security;
using ProductionDomain.Interfaces;
using ProductionDomain.Interfaces.ProductionDomain.Interfaces;

namespace DependencyInjection
{
   public static  class DependencyInjection
    {
        public static IServiceCollection AddProjectServices(this IServiceCollection services)
        {
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IUserService, UserService>();

            services.AddScoped<IUnitRepository, UnitRepository>();
            services.AddScoped<IUnitService, UnitService>();

            services.AddScoped<IParameterService, ParameterService>();
           services.AddScoped<IParameterRepository, ParameterRepository>();

           services.AddScoped<IPermissionChecker, PermissionChecker>();


            services.AddScoped<IParameterValueService, ParameterValueService>();
           services .AddScoped<IParameterValueRepository, ParameterValueRepository>();

           services.AddScoped<IProductService, ProductService>();
           services.AddScoped<IProductRepository, ProductRepository>();

           services.AddScoped<ICustomerService, CustomerService>();
           services.AddScoped<ICustomerRepository, CustomerRepository>();

           services.AddScoped<IPersonnelService,PersonnelService>();
           services.AddScoped<IPersonnelRepository, PersonnelRepository>();

           services.AddScoped<IProvinceService, ProvinceService>();
           services.AddScoped<IProvinceRepository, ProvinceRepository>();

           services.AddScoped<ICityService, CityService>();
           services.AddScoped<ICityRepository, CityRepository>();

           services.AddScoped<IOrderService, OrderService>();
           services.AddScoped<IOrderRepository, OrderRepository>();

           services.AddScoped<IProductionReceiptService, ProductionReceiptService>();
           services.AddScoped<IProductionReceiptRepository, ProductionReceiptRepository>();

           services.AddScoped<IProductionReportRepository, ProductionReportRepository>();
           services.AddScoped<IProductionReportService, ProductionReportService>();


            return services;
        }
    }
}
