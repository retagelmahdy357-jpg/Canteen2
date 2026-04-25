using Microsoft.EntityFrameworkCore;

namespace Canteen2.Models
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext>options):base(options) { }
        public DbSet<User> Users { get; set; }
        public DbSet<Staff> Staffs { get; set; }
        public DbSet<FoodItem> FoodItems { get; set; }
        public DbSet<Order> OrderItems { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Order>()
                .HasOne(x => x.User)
                .WithMany(x => x.orders)
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Order>()
               .HasOne(x => x.Staff)
               .WithMany(x => x.Orders)
               .HasForeignKey(x => x.StaffId)
               .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Order>()
               .HasOne(x => x.FoodItem)
               .WithMany(x => x.Orders)
               .HasForeignKey(x => x.FoodItemId)
               .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
