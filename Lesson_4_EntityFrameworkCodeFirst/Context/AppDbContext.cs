using Lesson_4_EntityFrameworkCodeFirst.Configurations;
using Lesson_4_EntityFrameworkCodeFirst.Models;
using Lesson_4_EntityFrameworkCodeFirst.Models.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace Lesson_4_EntityFrameworkCodeFirst.Context;

public class AppDbContext : DbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // Konfiqurasiya faylını oxuyuruq
        var configuration = new ConfigurationManager()
            .SetBasePath(Directory.GetCurrentDirectory())  // cari qovluq
            .AddJsonFile("appsettings.json")              // json faylını əlavə et
            .Build();                                     // konfiqurasiyanı qur

        // JSON-dan bağlantı sətrini al
        var connStr = configuration.GetConnectionString("connStr");

        // SQL Server üçün istifadə et
        optionsBuilder
            .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking)
            .UseSqlServer(connStr);

        base.OnConfiguring(optionsBuilder);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        foreach (var item in ChangeTracker.Entries())
        {
            if (item.Entity is BaseEntity entity)
            {
                if (item.State == EntityState.Added)
                    entity.CreatedDate = DateTime.Now;
                else if (item.State == EntityState.Modified)
                    entity.ModifiedDate = DateTime.Now;
            }
        }

        return base.SaveChangesAsync(cancellationToken);
    }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration<AppUser>(new AppUserConfiguration());
        modelBuilder.ApplyConfiguration<AppUserDetail>(new AppUserDetailConfiguration());
        modelBuilder.ApplyConfiguration<Category>(new CategoryConfiguration());
        modelBuilder.ApplyConfiguration<Order>(new OrderConfiguration());
        modelBuilder.ApplyConfiguration<Product>(new ProductConfiguration());
        modelBuilder.ApplyConfiguration<OrdersProducts>(new OrdersProductsConfiguration());

        base.OnModelCreating(modelBuilder);
    }



    public DbSet<AppUser> AppUsers { get; set; }
    public DbSet<AppUserDetail> AppUserDetails { get; set; }
    public DbSet<Category> Categories { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<OrdersProducts> OrdersProducts { get; set; }
}
