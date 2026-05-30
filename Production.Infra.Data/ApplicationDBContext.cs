using Microsoft.EntityFrameworkCore;
using Production.Infra.Data.Repositories;
using Production.Infra.Data.UserSeed;
using ProductionDomain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;


namespace Production.Infra.Data
{
    public class ApplicationDBContext : DbContext
    {
        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Permission> Permissions { get; set; }
        public DbSet<RolePermission> RolePermissions { get; set; }
        public DbSet<Parameter> Parameters { get; set; }
        public DbSet<Unit> Units { get; set; }
        public DbSet<ParameterValue> ParameterValues { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Province> Provinces { get; set; }
        public DbSet<City> Cities { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Personnel> Personnels { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<ProductionReceipt> ProductionReceipts { get; set; }
        public DbSet<ProductionReceiptValue> ProductionReceiptValues { get; set; }
        public DbSet<ProductionReport> ProductionReports { get; set; }
        public DbSet<ProductParameter> ProductParameters { get; set; }

        public DbSet<UserRole> UserRoles { get; set; }
        public override int SaveChanges()
        {
            SetCreateDates();
            return base.SaveChanges();
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            SetCreateDates();
            return base.SaveChangesAsync(cancellationToken);
        }
        private void SetCreateDates()
        {
            var addedEntries = ChangeTracker.Entries()
                .Where(e => e.State == EntityState.Added);

            foreach (var entry in addedEntries)
            {
                if (entry.Entity is BaseEntities baseEntity)
                {
                    if (baseEntity.CreatData == DateTime.MinValue)
                        baseEntity.CreatData = DateTime.Now;
                }
            }
        }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<Role>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<Product>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<Customer >().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<Personnel>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<City >().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<Order >().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<ProductionReceipt>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<ProductionReport>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<ProductParameter>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<Province >().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<RolePermission>().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<Unit >().HasQueryFilter(x => !x.IsDeleted);
            modelBuilder.Entity<UserRole>().HasQueryFilter(x => !x.IsDeleted);


            modelBuilder.Entity<User>()
                .HasIndex(u => u.UserName)
                .IsUnique();
            modelBuilder.Entity<Customer>()
                .HasIndex(x => x.Code)
                .IsUnique();
            modelBuilder.Entity<Order >()
                .HasIndex(x => x.Code)
                .IsUnique();
            modelBuilder.Entity<Parameter >()
                .HasIndex(x => x.Code)
                .IsUnique();
            modelBuilder.Entity<Personnel >()
                .HasIndex(x => x.Code)
                .IsUnique();
            modelBuilder.Entity<Product>()
                .HasIndex(x => x.Code)
                .IsUnique();



            // 🔥 کلید ترکیبی جدول واسط
            modelBuilder.Entity<RolePermission>()
                .HasKey(x => new { x.RoleId, x.PermissionId });

            // 🔥 ارتباط RolePermission با Role
            modelBuilder.Entity<RolePermission>()
                .HasOne(x => x.Role)
                .WithMany(r => r.RolePermissions)
                .HasForeignKey(x => x.RoleId);

            // 🔥 ارتباط RolePermission با Permission
            modelBuilder.Entity<RolePermission>()
                .HasOne(x => x.Permission)
                .WithMany(p => p.RolePermissions)
                .HasForeignKey(x => x.PermissionId);

            // 🔥 ارتباط Parent و Child برای Permission
            modelBuilder.Entity<Permission>()
                .HasOne(x => x.Parent)
                .WithMany(x => x.Children)
                .HasForeignKey(x => x.ParentId)
                .OnDelete(DeleteBehavior.Restrict);

            // 🔥 Seed Role
            modelBuilder.Entity<Role>().HasData(
                new Role { Id = 1, Title = "Admin" },
                new Role { Id = 2, Title = "User" }
            );

            

           

           


            modelBuilder.Entity<Product>()
                .HasOne(p => p.Unit)
                .WithMany() 
                .HasForeignKey(p => p.UnitId)
                .OnDelete(DeleteBehavior.Restrict);

     
             

            modelBuilder.Entity<City>()
                .HasOne(x => x.Province)
                .WithMany(x => x.Cities)
                .HasForeignKey(x => x.ProvinceId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Customer>()
                .HasOne(x => x.Province)
                .WithMany()
                .HasForeignKey(x => x.ProvinceId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Customer>()
                .HasOne(x => x.City)
                .WithMany()
                .HasForeignKey(x => x.CityId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Personnel>()
                .HasOne(x => x.Province)
                .WithMany()
                .HasForeignKey(x => x.ProvinceId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Personnel>()
                .HasOne(x => x.City)
                .WithMany()
                .HasForeignKey(x => x.CityId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Province>().HasData(

                new Province { Id = 1, Title = "تهران" },
                new Province { Id = 2, Title = "البرز" },
                new Province { Id = 3, Title = "اصفهان" }

            );

            modelBuilder.Entity<City>().HasData(

                new City { Id = 1, Title = "تهران", ProvinceId = 1 },
                new City { Id = 2, Title = "شهریار", ProvinceId = 1 },

                new City { Id = 3, Title = "کرج", ProvinceId = 2 },
                new City { Id = 4, Title = "نظرآباد", ProvinceId = 2 },

                new City { Id = 5, Title = "اصفهان", ProvinceId = 3 }

            );
            modelBuilder.Entity<ProductionReceipt>()
                .HasOne(x => x.Order)
                .WithMany()
                .HasForeignKey(x => x.OrderId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<ProductionReceipt>()
                .HasOne(x => x.Product)
                .WithMany()
                .HasForeignKey(x => x.ProductId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<ProductionReceiptValue>()
                .HasOne(x => x.Parameter)
                .WithMany()
                .HasForeignKey(x => x.ParameterId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<ProductionReceiptValue>()
                .HasOne(x => x.ParameterValue)
                .WithMany()
                .HasForeignKey(x => x.ParameterValueId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<ProductionReceiptValue>()
                .HasOne(x => x.ProductionReceipt)
                .WithMany(x => x.Values)
                .HasForeignKey(x => x.ProductionReceiptId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<RolePermission>()
                .HasKey(x => new { x.RoleId, x.PermissionId });



            modelBuilder.Entity<ProductionReport>(builder =>
            {
                builder.HasKey(x => x.Id);

                builder.HasOne(x => x.Product)
                    .WithMany()
                    .HasForeignKey(x => x.ProductId)
                    .OnDelete(DeleteBehavior.Restrict);

                builder.HasOne(x => x.Order)
                    .WithMany()
                    .HasForeignKey(x => x.OrderId)
                    .OnDelete(DeleteBehavior.Restrict);

                builder.HasOne(x => x.Parameter)
                    .WithMany()
                    .HasForeignKey(x => x.ParameterId)
                    .OnDelete(DeleteBehavior.Restrict);

                builder.HasOne(x => x.ParameterValue)
                    .WithMany()
                    .HasForeignKey(x => x.ParameterValueId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
            modelBuilder.ApplyConfiguration(new UserSeeder());
            modelBuilder.ApplyConfiguration(new PermissionSeeder());


        }
    }
}
