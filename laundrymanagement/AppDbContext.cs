using laundrymanagement.Model;
using Microsoft.EntityFrameworkCore;

namespace laundrymanagement
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Service> Services { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Bill> Bills { get; set; }
        protected override void  OnModelCreating( ModelBuilder  modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Customer>().HasData(
              new Customer { Id=1,Name="manoj", Phone ="9999999999"},
              new Customer { Id = 2, Name = "Sonu", Phone = "11111111" }

            );
            modelBuilder.Entity<Service>().HasData(
             
                new Service { Id=1,ServiceName="wash",Price=50},
                new Service { Id = 2, ServiceName = "Dryclean", Price = 50 },
                new Service { Id = 3, ServiceName = "Iron", Price = 50 }


            );

        }


    }
}
