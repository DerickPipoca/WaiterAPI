using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using WaiterAPI.Models;
using WaiterAPI.Models.Base;
using Login = WaiterAPI.Models.Auth.Login;

namespace WaiterAPI.Data
{
    public class WaiterDbContext : DbContext
    {
        public DbSet<Dish> Dishes { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<Table> Tables { get; set; }
        public DbSet<Waiter> Waiters { get; set; }
        public DbSet<OrderDish> OrderDishes { get; set; }

        public DbSet<Login> Logins { get; set; }

        public WaiterDbContext(DbContextOptions<WaiterDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                if (typeof(BaseModel).IsAssignableFrom(entityType.ClrType))
                {
                    var parameter = Expression.Parameter(entityType.ClrType);
                    var property = Expression.Property(parameter, nameof(BaseModel.Enabled));
                    var lambda = Expression.Lambda(property, parameter);

                    modelBuilder.Entity(entityType.ClrType).HasQueryFilter(lambda);
                }
            }

            modelBuilder.Entity<Models.Auth.Login>()
                .HasOne(e => e.Waiter)
                .WithOne(e => e.Login)
                .HasForeignKey<Models.Auth.Login>(x => x.WaiterId);

            modelBuilder.Entity<OrderDish>()
                .HasKey(e => new { e.OrderId, e.DishId });

            modelBuilder.Entity<OrderDish>()
                .HasOne(e => e.Order)
                .WithMany(e => e.OrderDishes)
                .HasForeignKey(e => e.OrderId);

            modelBuilder.Entity<OrderDish>()
                .HasOne(e => e.Dish)
                .WithMany(e => e.OrderDishes)
                .HasForeignKey(e => e.DishId);
        }
    }
}