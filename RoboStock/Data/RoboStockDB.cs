using Microsoft.EntityFrameworkCore;
using RoboStock.Models;

namespace RoboStock.Data
{
    public class RoboStockDB : DbContext
    {
        public DbSet<Box> Boxes { get; set; }
        public DbSet<Component> Components { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<Paternoster> PaternosterCabinets { get; set; }
        public DbSet<Report> Reports { get; set; }
        public DbSet<Reservation> Reservations { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<ComponentOrder> ComponentOrder { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string connection = @"Data Source=asusdrg4n\sqldrg4n;Initial Catalog=RoboStockDB;Integrated Security=True;Trust Server Certificate=True;";
            optionsBuilder.UseSqlServer(connection);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Specify Box
            // Ensures that every box belongs to a cabinet and contains one component + makes sure that there is an unique position
            modelBuilder.Entity<Box>()
                .HasIndex(b => new { b.PaternosterId, b.Position })
                .IsUnique();

            modelBuilder.Entity<Box>()
                .HasOne(v => v.Component)
                .WithMany(c => c.Boxes)
                .HasForeignKey(v => v.ComponentId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Box>()
                .HasOne(v => v.Paternoster)
                .WithMany(c => c.Boxes)
                .HasForeignKey(v => v.PaternosterId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Box>()
                .HasOne(v => v.Report)
                .WithMany(c => c.Boxes)
                .HasForeignKey(v => v.ReportId)
                .OnDelete(DeleteBehavior.Restrict);

            // Data seed Box
            Box boxEntity = new Box()
            {
                Id = 1,
                Position = 1,
                MaxCapacity = 200,
                MinCapacity = 5,
                PaternosterId = 1,
                ComponentId = 1,
                ReportId = null
            };
            modelBuilder.Entity<Box>()
                .HasData(boxEntity);

            // Specify ComponentOrder
            // Specifies on a many-to-many relationship
            modelBuilder.Entity<ComponentOrder>()
                .HasKey(v => new { v.OrderId, v.ComponentId });

            modelBuilder.Entity<ComponentOrder>()
                .HasOne(v => v.Order)
                .WithMany(c => c.Components)
                .HasForeignKey(v => v.OrderId);

            modelBuilder.Entity<ComponentOrder>()
                .HasOne(v => v.Component)
                .WithMany(c => c.Orders)
                .HasForeignKey(v => v.ComponentId);

            // Data seed ComponentOrder
            ComponentOrder componentOrderEntity = new ComponentOrder()
            {
                ComponentId = 1,
                OrderId = 1,
                Quantity = 1
            };
            modelBuilder.Entity<ComponentOrder>()
                .HasData(componentOrderEntity);

            // Specify Component
            // Specifies that each component can appear in multiple boxes and orders + category and types combo is unique
            modelBuilder.Entity<Component>()
                .Property(v => v.Type)
                .HasMaxLength(30);

            modelBuilder.Entity<Component>()
                .Property(v => v.Category)
                .HasMaxLength(30);

            modelBuilder.Entity<Component>()
                .HasIndex(c => new { c.Category, c.Type })
                .IsUnique();

            modelBuilder.Entity<Component>()
                .HasOne(v => v.Report)
                .WithMany()
                .HasForeignKey(v => v.ReportId);

            // Data seed Component
            Component componentEntity = new Component()
            {
                Id = 1,
                Type = "A",
                Category = "Schroeven",
                Amount = 1,
                ReportId = null
            };
            modelBuilder.Entity<Component>()
                .HasData(componentEntity);

            // Specify Order
            // Specifies that each order belongs to a user (the warehouse-worker in this case) + deleting a user will not delete the assigned orders
            modelBuilder.Entity<Order>()
                .HasOne(v => v.User)
                .WithMany(u => u.Orders)
                .HasForeignKey(v => v.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Data seed Order
            Order orderEntity = new Order()
            {
                Id = 1,
                UserId = 1,
                Status = "In behandeling",
                Type = "Verzamelen"
            };
            modelBuilder.Entity<Order>()
                .HasData(orderEntity);

            // Specify Paternoster
            // Specifies that a cabinet can have many boxes
            modelBuilder.Entity<Paternoster>()
                .Property(v => v.Location)
                .HasMaxLength(10);
            
            modelBuilder.Entity<Paternoster>()
                .HasOne(v => v.Report)
                .WithMany()
                .HasForeignKey(v => v.ReportId);

            // Data seed Paternoster
            Paternoster paternosterEntity = new Paternoster()
            {
                Id = 1,
                Location = "A",
                Capacity = 100,
                ReportId = null
            };
            modelBuilder.Entity<Paternoster>()
                .HasData(paternosterEntity);

            // Specify Report
            // Specifies report... for now only used for monitoring purposes (now for the dashboards and later on for generated reports of the cabinets)
            modelBuilder.Entity<Report>()
                .Property(v => v.Name)
                .HasMaxLength(30);

            // Data seed Report
            Report reportEntity = new Report()
            {
                Id = 1,
                Name = "Paternoster A, Schroeven",
                GeneratedAt = new DateTime(2025, 1, 1, 12, 0, 0)
            };
            modelBuilder.Entity<Report>()
                .HasData(reportEntity);

            // Specify Reservation
            // Specifies that reservation belongs to an order and a component
            modelBuilder.Entity<Reservation>()
                .HasOne(v => v.Order)
                .WithMany(c => c.Reservations)
                .HasForeignKey(v => v.OrderId);

            modelBuilder.Entity<Reservation>()
                .HasOne(r => r.Component)
                .WithMany(c => c.Reservations)
                .HasForeignKey(r => r.ComponentId);

            // Data seed Reservation
            Reservation reservationEntity = new Reservation()
            {
                Id = 1,
                Amount = 1,
                OrderId = 1,
                ComponentId = 1,
                Status = "Aangevraagd"
            };
            modelBuilder.Entity<Reservation>()
                .HasData(reservationEntity);

            // Specify User
            // Makes it easier to create a cookie based on a string
            modelBuilder.Entity<User>()
                .Property(v => v.Name)
                .HasMaxLength(30);

            modelBuilder.Entity<User>()
                .Property(v => v.Password)
                .HasMaxLength(30);

            modelBuilder.Entity<User>()
                .Property(u => u.AccessLevel)
                .HasConversion<string>();

            // Data seed User
            User userEntity = new User()
            {
                Id = 1,
                Name = "Admin",
                Password = "Admin",
                AccessLevel = AccessLevel.Administrator
            };
            modelBuilder.Entity<User>()
                .HasData(userEntity);
        }
    }
}
