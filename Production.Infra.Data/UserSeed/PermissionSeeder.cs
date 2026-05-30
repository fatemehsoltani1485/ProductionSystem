using Microsoft.EntityFrameworkCore;
using ProductionDomain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProductionDomain.Enums;
using ProductionDomain.Utilities;

namespace Production.Infra.Data.UserSeed
{

        public class PermissionSeeder : IEntityTypeConfiguration<Permission>
        {
            public void Configure(EntityTypeBuilder<Permission> builder)
            {
                builder.HasData(

                    // Users
                    new Permission { Id = RoleChecker.UsersView.ToValue(), Title = RoleChecker.UsersView.ToDisplay(), ParentId = null},
                    new Permission { Id = RoleChecker .UsersCreate.ToValue(), Title = RoleChecker .UsersCreate.ToDisplay(), ParentId =  RoleChecker.UsersView.ToValue() },
                    new Permission { Id = RoleChecker.UsersEdit.ToValue(), Title = RoleChecker.UsersEdit.ToDisplay(), ParentId = RoleChecker.UsersView.ToValue() },
                    new Permission { Id = RoleChecker.UsersDelete.ToValue(), Title = RoleChecker.UsersDelete.ToDisplay(), ParentId = RoleChecker.UsersView.ToValue() },

                    // Roles
                    new Permission { Id = RoleChecker.RolesView.ToValue(), Title = RoleChecker.RolesView.ToDisplay(), ParentId = null },
                    new Permission { Id = RoleChecker.RolesCreate.ToValue(), Title = RoleChecker.RolesCreate.ToDisplay(), ParentId = RoleChecker.RolesView.ToValue() },
                    new Permission { Id = RoleChecker.RolesEdit.ToValue(), Title = RoleChecker.RolesEdit.ToDisplay(), ParentId = RoleChecker.RolesView.ToValue() },
                    new Permission { Id = RoleChecker.RolesDelete.ToValue(), Title = RoleChecker.RolesDelete.ToDisplay(), ParentId = RoleChecker.RolesView.ToValue() },

                    // Personnel
                    new Permission { Id = RoleChecker.PersonnelView.ToValue(), Title = RoleChecker.PersonnelView.ToDisplay(), ParentId = null },
                    new Permission { Id = RoleChecker.PersonnelCreate.ToValue(), Title = RoleChecker.PersonnelCreate.ToDisplay(), ParentId = RoleChecker.PersonnelView.ToValue() },
                    new Permission { Id = RoleChecker.PersonnelEdit.ToValue(), Title = RoleChecker.PersonnelEdit.ToDisplay(), ParentId = RoleChecker.PersonnelView.ToValue() },
                    new Permission { Id = RoleChecker.PersonnelDelete.ToValue(), Title = RoleChecker.PersonnelDelete.ToDisplay(), ParentId = RoleChecker.PersonnelView.ToValue() },

                    // Customers
                    new Permission { Id = RoleChecker.CustomersView.ToValue(), Title = RoleChecker.CustomersView.ToDisplay(), ParentId = null },
                    new Permission { Id = RoleChecker.CustomersCreate.ToValue(), Title = RoleChecker.CustomersCreate.ToDisplay(), ParentId = RoleChecker.CustomersView.ToValue() },
                    new Permission { Id = RoleChecker.CustomersEdit.ToValue(), Title = RoleChecker.CustomersEdit.ToDisplay(), ParentId = RoleChecker.CustomersView.ToValue() },
                    new Permission { Id = RoleChecker.CustomersDelete.ToValue(), Title = RoleChecker.CustomersDelete.ToDisplay(), ParentId = RoleChecker.CustomersView.ToValue() },

                    // Units
                    new Permission { Id = RoleChecker.UnitsView.ToValue(), Title = RoleChecker.UnitsView.ToDisplay(), ParentId = null },
                    new Permission { Id = RoleChecker.UnitsCreate.ToValue(), Title = RoleChecker.UnitsCreate.ToDisplay(), ParentId = RoleChecker.UnitsView.ToValue() },
                    new Permission { Id = RoleChecker.UnitsEdit.ToValue(), Title = RoleChecker.UnitsEdit.ToDisplay(), ParentId = RoleChecker.UnitsView.ToValue() },
                    new Permission { Id = RoleChecker.UnitsDelete.ToValue(), Title = RoleChecker.UnitsDelete.ToDisplay(), ParentId = RoleChecker.UnitsView.ToValue() },

                    // Products
                    new Permission { Id = RoleChecker.ProductsView.ToValue(), Title = RoleChecker.ProductsView.ToDisplay(), ParentId = null },
                    new Permission { Id = RoleChecker.ProductsCreate.ToValue(), Title = RoleChecker.ProductsCreate.ToDisplay(), ParentId = RoleChecker.ProductsView.ToValue() },
                    new Permission { Id = RoleChecker.ProductsEdit.ToValue(), Title = RoleChecker.ProductsEdit.ToDisplay(), ParentId = RoleChecker.ProductsView.ToValue() },
                    new Permission { Id = RoleChecker.ProductsDelete.ToValue(), Title = RoleChecker.ProductsDelete.ToDisplay(), ParentId = RoleChecker.ProductsView.ToValue() },

                    // Parameters
                    new Permission { Id = RoleChecker.ParametersView.ToValue(), Title = RoleChecker.ParametersView.ToDisplay(), ParentId = null },
                    new Permission { Id = RoleChecker.ParametersCreate.ToValue(), Title = RoleChecker.ParametersCreate.ToDisplay(), ParentId = RoleChecker.ParametersView.ToValue() },
                    new Permission { Id = RoleChecker.ParametersEdit.ToValue(), Title = RoleChecker.ParametersEdit.ToDisplay(), ParentId = RoleChecker.ParametersView.ToValue() },
                    new Permission { Id = RoleChecker.ParametersDelete.ToValue(), Title = RoleChecker.ParametersDelete.ToDisplay(), ParentId = RoleChecker.ParametersView.ToValue() },

                    // ParameterValues
                    new Permission { Id = RoleChecker.ParameterValuesView.ToValue(), Title = RoleChecker.ParameterValuesView.ToDisplay(), ParentId = null },
                    new Permission { Id = RoleChecker.ParameterValuesCreate.ToValue(), Title = RoleChecker.ParameterValuesCreate.ToDisplay(), ParentId = RoleChecker.ParameterValuesView.ToValue() },
                    new Permission { Id = RoleChecker.ParameterValuesEdit.ToValue(), Title = RoleChecker.ParameterValuesEdit.ToDisplay(), ParentId = RoleChecker.ParameterValuesView.ToValue() },
                    new Permission { Id = RoleChecker.ParameterValuesDelete.ToValue(), Title = RoleChecker.ParameterValuesDelete.ToDisplay(), ParentId = RoleChecker.ParameterValuesView.ToValue() },

                    // Orders
                    new Permission { Id = RoleChecker.OrdersView.ToValue(), Title = RoleChecker.OrdersView.ToDisplay(), ParentId = null },
                    new Permission { Id = RoleChecker.OrdersCreate.ToValue(), Title = RoleChecker.OrdersCreate.ToDisplay(), ParentId = RoleChecker.OrdersView.ToValue() },
                    new Permission { Id = RoleChecker.OrdersEdit.ToValue(), Title = RoleChecker.OrdersEdit.ToDisplay(), ParentId = RoleChecker.OrdersView.ToValue() },
                    new Permission { Id = RoleChecker.OrdersDelete.ToValue(), Title = RoleChecker.OrdersDelete.ToDisplay(), ParentId = RoleChecker.OrdersView.ToValue() },

                    // ProductionReceipts
                    new Permission { Id = RoleChecker.ProductionReceiptsView.ToValue(), Title = RoleChecker.ProductionReceiptsView.ToDisplay(), ParentId = null },
                    new Permission { Id = RoleChecker.ProductionReceiptsCreate.ToValue(), Title = RoleChecker.ProductionReceiptsCreate.ToDisplay(), ParentId = RoleChecker.ProductionReceiptsView.ToValue() },
                    new Permission { Id = RoleChecker.ProductionReceiptsEdit.ToValue(), Title = RoleChecker.ProductionReceiptsEdit.ToDisplay(), ParentId = RoleChecker.ProductionReceiptsView.ToValue() },
                    new Permission { Id = RoleChecker.ProductionReceiptsDelete.ToValue(), Title = RoleChecker.ProductionReceiptsDelete.ToDisplay(), ParentId = RoleChecker.ProductionReceiptsView.ToValue() },

                    new Permission { Id = RoleChecker.ProductionReportsView.ToValue(), Title = RoleChecker.ProductionReportsView.ToDisplay(), ParentId = null }

                );
            }
        }
    }





