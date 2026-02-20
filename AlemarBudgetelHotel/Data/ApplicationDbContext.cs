using Microsoft.EntityFrameworkCore;
using AlemarBudgetelHotel.Helpers;
using AlemarBudgetelHotel.Models;

namespace AlemarBudgetelHotel.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Admin> Admins { get; set; }
        public DbSet<Staff> Staffs { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Room> Rooms { get; set; }
        public DbSet<Reservation> Reservations { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<HousekeepingTask> HousekeepingTasks { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Admin>(entity =>
            {
                entity.HasKey(e => e.AdminId);
                entity.HasIndex(e => e.Email).IsUnique();
                entity.HasIndex(e => e.Username).IsUnique();
            });

            modelBuilder.Entity<Staff>(entity =>
            {
                entity.HasKey(e => e.StaffId);
                entity.HasIndex(e => e.Email).IsUnique();
                entity.HasIndex(e => e.Username).IsUnique();
            });

            modelBuilder.Entity<Customer>(entity =>
            {
                entity.HasKey(e => e.CustomerId);
            });

            modelBuilder.Entity<Room>(entity =>
            {
                entity.HasKey(e => e.RoomId);
                entity.HasIndex(e => e.RoomNumber).IsUnique();
                entity.Property(e => e.Price3Hours).HasColumnType("decimal(18,2)");
                entity.Property(e => e.Price12Hours).HasColumnType("decimal(18,2)");
                entity.Property(e => e.Price24Hours).HasColumnType("decimal(18,2)");
            });

            modelBuilder.Entity<Reservation>(entity =>
            {
                entity.HasKey(e => e.ReservationId);
                entity.Property(e => e.TotalAmount).HasColumnType("decimal(18,2)");

                entity.HasOne(e => e.Customer)
                    .WithMany(c => c.Reservations)
                    .HasForeignKey(e => e.CustomerId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Room)
                    .WithMany(r => r.Reservations)
                    .HasForeignKey(e => e.RoomId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Payment>(entity =>
            {
                entity.HasKey(e => e.PaymentId);
                entity.Property(e => e.Amount).HasColumnType("decimal(18,2)");

                entity.HasOne(e => e.Reservation)
                    .WithOne(r => r.Payment)
                    .HasForeignKey<Payment>(e => e.ReservationId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<HousekeepingTask>(entity =>
            {
                entity.HasKey(e => e.TaskId);

                entity.HasOne(e => e.Room)
                    .WithMany(r => r.HousekeepingTasks)
                    .HasForeignKey(e => e.RoomId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.AssignedTo)
                    .WithMany()
                    .HasForeignKey(e => e.AssignedToAdminId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.CreatedBy)
                    .WithMany()
                    .HasForeignKey(e => e.CreatedByAdminId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Admin>().HasData(
                new Admin
                {
                    AdminId = 1,
                    FullName = "System Administrator",
                    Email = "admin@alemarbudgetel.com",
                    Username = "admin",
                    PasswordHash = AdminPasswordHasher.HashPassword("admin123"),
                    PhoneNumber = "09123456789",
                    Role = "SuperAdmin",
                    IsActive = true,
                    CreatedAt = new DateTime(2024, 1, 1)
                }
            );

            modelBuilder.Entity<Staff>().HasData(
                new Staff
                {
                    StaffId = 1,
                    FullName = "Front Desk Staff",
                    Email = "staff@alemarbudgetel.com",
                    Username = "staff",
                    PasswordHash = StaffPasswordHasher.HashPassword("staff123"),
                    PhoneNumber = "09123456780",
                    Role = StaffRole.Receptionist,
                    IsActive = true,
                    CreatedAt = new DateTime(2024, 1, 1)
                }
            );

            // ── Direct Unsplash URLs per room type ──────────────────────────────
            const string singleUrl = "https://images.unsplash.com/photo-1631049307264-da0ec9d70304?w=800&q=85";
            const string doubleUrl = "https://images.unsplash.com/photo-1590490360182-c33d57733427?w=800&q=85";
            const string standardUrl = "https://images.unsplash.com/photo-1505692952047-1a78307da8f2?w=800&q=85";
            const string deluxeUrl = "https://images.unsplash.com/photo-1618773928121-c32242e63f39?w=800&q=85";
            const string superDeluxeUrl = "https://images.unsplash.com/photo-1582719478250-c89cae4dc85b?w=800&q=85";
            const string superDuperUrl = "https://images.unsplash.com/photo-1566073771259-6a8506099945?w=800&q=85";

            var seed = new DateTime(2024, 1, 1);

            var rooms = new[]
            {
                // ── FLOOR 1 — Single Rooms 101–112 (12 rooms) ────────────────────
                new Room { RoomId = 1,  RoomNumber = "101", Type = RoomType.Single, Price3Hours = 300M, Price12Hours = 800M,  Price24Hours = 1200M, Status = RoomStatus.Available, Description = "Cozy single room with city view",           Capacity = 1, Floor = 1, ImageUrl = singleUrl,      CreatedAt = seed },
                new Room { RoomId = 2,  RoomNumber = "102", Type = RoomType.Single, Price3Hours = 300M, Price12Hours = 800M,  Price24Hours = 1200M, Status = RoomStatus.Available, Description = "Cozy single room with city view",           Capacity = 1, Floor = 1, ImageUrl = singleUrl,      CreatedAt = seed },
                new Room { RoomId = 3,  RoomNumber = "103", Type = RoomType.Single, Price3Hours = 300M, Price12Hours = 800M,  Price24Hours = 1200M, Status = RoomStatus.Available, Description = "Cozy single room with city view",           Capacity = 1, Floor = 1, ImageUrl = singleUrl,      CreatedAt = seed },
                new Room { RoomId = 4,  RoomNumber = "104", Type = RoomType.Single, Price3Hours = 300M, Price12Hours = 800M,  Price24Hours = 1200M, Status = RoomStatus.Available, Description = "Cozy single room with garden view",        Capacity = 1, Floor = 1, ImageUrl = singleUrl,      CreatedAt = seed },
                new Room { RoomId = 5,  RoomNumber = "105", Type = RoomType.Single, Price3Hours = 300M, Price12Hours = 800M,  Price24Hours = 1200M, Status = RoomStatus.Available, Description = "Cozy single room with garden view",        Capacity = 1, Floor = 1, ImageUrl = singleUrl,      CreatedAt = seed },
                new Room { RoomId = 6,  RoomNumber = "106", Type = RoomType.Single, Price3Hours = 300M, Price12Hours = 800M,  Price24Hours = 1200M, Status = RoomStatus.Available, Description = "Cozy single room with garden view",        Capacity = 1, Floor = 1, ImageUrl = singleUrl,      CreatedAt = seed },
                new Room { RoomId = 7,  RoomNumber = "107", Type = RoomType.Single, Price3Hours = 300M, Price12Hours = 800M,  Price24Hours = 1200M, Status = RoomStatus.Available, Description = "Cozy single room, quiet corner unit",      Capacity = 1, Floor = 1, ImageUrl = singleUrl,      CreatedAt = seed },
                new Room { RoomId = 8,  RoomNumber = "108", Type = RoomType.Single, Price3Hours = 300M, Price12Hours = 800M,  Price24Hours = 1200M, Status = RoomStatus.Available, Description = "Cozy single room, quiet corner unit",      Capacity = 1, Floor = 1, ImageUrl = singleUrl,      CreatedAt = seed },
                new Room { RoomId = 9,  RoomNumber = "109", Type = RoomType.Single, Price3Hours = 300M, Price12Hours = 800M,  Price24Hours = 1200M, Status = RoomStatus.Available, Description = "Cozy single room, quiet corner unit",      Capacity = 1, Floor = 1, ImageUrl = singleUrl,      CreatedAt = seed },
                new Room { RoomId = 10, RoomNumber = "110", Type = RoomType.Single, Price3Hours = 300M, Price12Hours = 800M,  Price24Hours = 1200M, Status = RoomStatus.Available, Description = "Cozy single room with ensuite bath",       Capacity = 1, Floor = 1, ImageUrl = singleUrl,      CreatedAt = seed },
                new Room { RoomId = 11, RoomNumber = "111", Type = RoomType.Single, Price3Hours = 300M, Price12Hours = 800M,  Price24Hours = 1200M, Status = RoomStatus.Available, Description = "Cozy single room with ensuite bath",       Capacity = 1, Floor = 1, ImageUrl = singleUrl,      CreatedAt = seed },
                new Room { RoomId = 12, RoomNumber = "112", Type = RoomType.Single, Price3Hours = 300M, Price12Hours = 800M,  Price24Hours = 1200M, Status = RoomStatus.Available, Description = "Cozy single room with ensuite bath",       Capacity = 1, Floor = 1, ImageUrl = singleUrl,      CreatedAt = seed },

                // ── FLOOR 2 — Double Rooms 201–212 (12 rooms) ────────────────────
                new Room { RoomId = 13, RoomNumber = "201", Type = RoomType.Double, Price3Hours = 500M, Price12Hours = 1200M, Price24Hours = 1800M, Status = RoomStatus.Available, Description = "Comfortable double room with city view",    Capacity = 2, Floor = 2, ImageUrl = doubleUrl,      CreatedAt = seed },
                new Room { RoomId = 14, RoomNumber = "202", Type = RoomType.Double, Price3Hours = 500M, Price12Hours = 1200M, Price24Hours = 1800M, Status = RoomStatus.Available, Description = "Comfortable double room with city view",    Capacity = 2, Floor = 2, ImageUrl = doubleUrl,      CreatedAt = seed },
                new Room { RoomId = 15, RoomNumber = "203", Type = RoomType.Double, Price3Hours = 500M, Price12Hours = 1200M, Price24Hours = 1800M, Status = RoomStatus.Available, Description = "Comfortable double room with city view",    Capacity = 2, Floor = 2, ImageUrl = doubleUrl,      CreatedAt = seed },
                new Room { RoomId = 16, RoomNumber = "204", Type = RoomType.Double, Price3Hours = 500M, Price12Hours = 1200M, Price24Hours = 1800M, Status = RoomStatus.Available, Description = "Comfortable double room, garden side",      Capacity = 2, Floor = 2, ImageUrl = doubleUrl,      CreatedAt = seed },
                new Room { RoomId = 17, RoomNumber = "205", Type = RoomType.Double, Price3Hours = 500M, Price12Hours = 1200M, Price24Hours = 1800M, Status = RoomStatus.Available, Description = "Comfortable double room, garden side",      Capacity = 2, Floor = 2, ImageUrl = doubleUrl,      CreatedAt = seed },
                new Room { RoomId = 18, RoomNumber = "206", Type = RoomType.Double, Price3Hours = 500M, Price12Hours = 1200M, Price24Hours = 1800M, Status = RoomStatus.Available, Description = "Comfortable double room, garden side",      Capacity = 2, Floor = 2, ImageUrl = doubleUrl,      CreatedAt = seed },
                new Room { RoomId = 19, RoomNumber = "207", Type = RoomType.Double, Price3Hours = 500M, Price12Hours = 1200M, Price24Hours = 1800M, Status = RoomStatus.Available, Description = "Comfortable double room, corner unit",      Capacity = 2, Floor = 2, ImageUrl = doubleUrl,      CreatedAt = seed },
                new Room { RoomId = 20, RoomNumber = "208", Type = RoomType.Double, Price3Hours = 500M, Price12Hours = 1200M, Price24Hours = 1800M, Status = RoomStatus.Available, Description = "Comfortable double room, corner unit",      Capacity = 2, Floor = 2, ImageUrl = doubleUrl,      CreatedAt = seed },
                new Room { RoomId = 21, RoomNumber = "209", Type = RoomType.Double, Price3Hours = 500M, Price12Hours = 1200M, Price24Hours = 1800M, Status = RoomStatus.Available, Description = "Comfortable double room, corner unit",      Capacity = 2, Floor = 2, ImageUrl = doubleUrl,      CreatedAt = seed },
                new Room { RoomId = 22, RoomNumber = "210", Type = RoomType.Double, Price3Hours = 500M, Price12Hours = 1200M, Price24Hours = 1800M, Status = RoomStatus.Available, Description = "Comfortable double room with balcony",      Capacity = 2, Floor = 2, ImageUrl = doubleUrl,      CreatedAt = seed },
                new Room { RoomId = 23, RoomNumber = "211", Type = RoomType.Double, Price3Hours = 500M, Price12Hours = 1200M, Price24Hours = 1800M, Status = RoomStatus.Available, Description = "Comfortable double room with balcony",      Capacity = 2, Floor = 2, ImageUrl = doubleUrl,      CreatedAt = seed },
                new Room { RoomId = 24, RoomNumber = "212", Type = RoomType.Double, Price3Hours = 500M, Price12Hours = 1200M, Price24Hours = 1800M, Status = RoomStatus.Available, Description = "Comfortable double room with balcony",      Capacity = 2, Floor = 2, ImageUrl = doubleUrl,      CreatedAt = seed },

                // ── FLOOR 3 — Standard Rooms 301–312 (12 rooms) ──────────────────
                new Room { RoomId = 25, RoomNumber = "301", Type = RoomType.Standard, Price3Hours = 700M, Price12Hours = 1800M, Price24Hours = 2500M, Status = RoomStatus.Available, Description = "Standard room with modern amenities",     Capacity = 2, Floor = 3, ImageUrl = standardUrl,    CreatedAt = seed },
                new Room { RoomId = 26, RoomNumber = "302", Type = RoomType.Standard, Price3Hours = 700M, Price12Hours = 1800M, Price24Hours = 2500M, Status = RoomStatus.Available, Description = "Standard room with modern amenities",     Capacity = 2, Floor = 3, ImageUrl = standardUrl,    CreatedAt = seed },
                new Room { RoomId = 27, RoomNumber = "303", Type = RoomType.Standard, Price3Hours = 700M, Price12Hours = 1800M, Price24Hours = 2500M, Status = RoomStatus.Available, Description = "Standard room with modern amenities",     Capacity = 2, Floor = 3, ImageUrl = standardUrl,    CreatedAt = seed },
                new Room { RoomId = 28, RoomNumber = "304", Type = RoomType.Standard, Price3Hours = 700M, Price12Hours = 1800M, Price24Hours = 2500M, Status = RoomStatus.Available, Description = "Standard room, city-facing windows",      Capacity = 2, Floor = 3, ImageUrl = standardUrl,    CreatedAt = seed },
                new Room { RoomId = 29, RoomNumber = "305", Type = RoomType.Standard, Price3Hours = 700M, Price12Hours = 1800M, Price24Hours = 2500M, Status = RoomStatus.Available, Description = "Standard room, city-facing windows",      Capacity = 2, Floor = 3, ImageUrl = standardUrl,    CreatedAt = seed },
                new Room { RoomId = 30, RoomNumber = "306", Type = RoomType.Standard, Price3Hours = 700M, Price12Hours = 1800M, Price24Hours = 2500M, Status = RoomStatus.Available, Description = "Standard room, city-facing windows",      Capacity = 2, Floor = 3, ImageUrl = standardUrl,    CreatedAt = seed },
                new Room { RoomId = 31, RoomNumber = "307", Type = RoomType.Standard, Price3Hours = 700M, Price12Hours = 1800M, Price24Hours = 2500M, Status = RoomStatus.Available, Description = "Standard room with smart TV & WiFi",      Capacity = 2, Floor = 3, ImageUrl = standardUrl,    CreatedAt = seed },
                new Room { RoomId = 32, RoomNumber = "308", Type = RoomType.Standard, Price3Hours = 700M, Price12Hours = 1800M, Price24Hours = 2500M, Status = RoomStatus.Available, Description = "Standard room with smart TV & WiFi",      Capacity = 2, Floor = 3, ImageUrl = standardUrl,    CreatedAt = seed },
                new Room { RoomId = 33, RoomNumber = "309", Type = RoomType.Standard, Price3Hours = 700M, Price12Hours = 1800M, Price24Hours = 2500M, Status = RoomStatus.Available, Description = "Standard room with smart TV & WiFi",      Capacity = 2, Floor = 3, ImageUrl = standardUrl,    CreatedAt = seed },
                new Room { RoomId = 34, RoomNumber = "310", Type = RoomType.Standard, Price3Hours = 700M, Price12Hours = 1800M, Price24Hours = 2500M, Status = RoomStatus.Available, Description = "Standard room, quiet end unit",           Capacity = 2, Floor = 3, ImageUrl = standardUrl,    CreatedAt = seed },
                new Room { RoomId = 35, RoomNumber = "311", Type = RoomType.Standard, Price3Hours = 700M, Price12Hours = 1800M, Price24Hours = 2500M, Status = RoomStatus.Available, Description = "Standard room, quiet end unit",           Capacity = 2, Floor = 3, ImageUrl = standardUrl,    CreatedAt = seed },
                new Room { RoomId = 36, RoomNumber = "312", Type = RoomType.Standard, Price3Hours = 700M, Price12Hours = 1800M, Price24Hours = 2500M, Status = RoomStatus.Available, Description = "Standard room, quiet end unit",           Capacity = 2, Floor = 3, ImageUrl = standardUrl,    CreatedAt = seed },

                // ── FLOOR 4 — Deluxe Rooms 401–412 (12 rooms) ────────────────────
                new Room { RoomId = 37, RoomNumber = "401", Type = RoomType.Deluxe, Price3Hours = 1000M, Price12Hours = 2500M, Price24Hours = 3500M, Status = RoomStatus.Available, Description = "Deluxe room with premium facilities",      Capacity = 3, Floor = 4, ImageUrl = deluxeUrl,      CreatedAt = seed },
                new Room { RoomId = 38, RoomNumber = "402", Type = RoomType.Deluxe, Price3Hours = 1000M, Price12Hours = 2500M, Price24Hours = 3500M, Status = RoomStatus.Available, Description = "Deluxe room with premium facilities",      Capacity = 3, Floor = 4, ImageUrl = deluxeUrl,      CreatedAt = seed },
                new Room { RoomId = 39, RoomNumber = "403", Type = RoomType.Deluxe, Price3Hours = 1000M, Price12Hours = 2500M, Price24Hours = 3500M, Status = RoomStatus.Available, Description = "Deluxe room with premium facilities",      Capacity = 3, Floor = 4, ImageUrl = deluxeUrl,      CreatedAt = seed },
                new Room { RoomId = 40, RoomNumber = "404", Type = RoomType.Deluxe, Price3Hours = 1000M, Price12Hours = 2500M, Price24Hours = 3500M, Status = RoomStatus.Available, Description = "Deluxe room, panoramic city view",         Capacity = 3, Floor = 4, ImageUrl = deluxeUrl,      CreatedAt = seed },
                new Room { RoomId = 41, RoomNumber = "405", Type = RoomType.Deluxe, Price3Hours = 1000M, Price12Hours = 2500M, Price24Hours = 3500M, Status = RoomStatus.Available, Description = "Deluxe room, panoramic city view",         Capacity = 3, Floor = 4, ImageUrl = deluxeUrl,      CreatedAt = seed },
                new Room { RoomId = 42, RoomNumber = "406", Type = RoomType.Deluxe, Price3Hours = 1000M, Price12Hours = 2500M, Price24Hours = 3500M, Status = RoomStatus.Available, Description = "Deluxe room, panoramic city view",         Capacity = 3, Floor = 4, ImageUrl = deluxeUrl,      CreatedAt = seed },
                new Room { RoomId = 43, RoomNumber = "407", Type = RoomType.Deluxe, Price3Hours = 1000M, Price12Hours = 2500M, Price24Hours = 3500M, Status = RoomStatus.Available, Description = "Deluxe room with rain shower & bathtub",   Capacity = 3, Floor = 4, ImageUrl = deluxeUrl,      CreatedAt = seed },
                new Room { RoomId = 44, RoomNumber = "408", Type = RoomType.Deluxe, Price3Hours = 1000M, Price12Hours = 2500M, Price24Hours = 3500M, Status = RoomStatus.Available, Description = "Deluxe room with rain shower & bathtub",   Capacity = 3, Floor = 4, ImageUrl = deluxeUrl,      CreatedAt = seed },
                new Room { RoomId = 45, RoomNumber = "409", Type = RoomType.Deluxe, Price3Hours = 1000M, Price12Hours = 2500M, Price24Hours = 3500M, Status = RoomStatus.Available, Description = "Deluxe room with rain shower & bathtub",   Capacity = 3, Floor = 4, ImageUrl = deluxeUrl,      CreatedAt = seed },
                new Room { RoomId = 46, RoomNumber = "410", Type = RoomType.Deluxe, Price3Hours = 1000M, Price12Hours = 2500M, Price24Hours = 3500M, Status = RoomStatus.Available, Description = "Deluxe corner room, wrap-around view",     Capacity = 3, Floor = 4, ImageUrl = deluxeUrl,      CreatedAt = seed },
                new Room { RoomId = 47, RoomNumber = "411", Type = RoomType.Deluxe, Price3Hours = 1000M, Price12Hours = 2500M, Price24Hours = 3500M, Status = RoomStatus.Available, Description = "Deluxe corner room, wrap-around view",     Capacity = 3, Floor = 4, ImageUrl = deluxeUrl,      CreatedAt = seed },
                new Room { RoomId = 48, RoomNumber = "412", Type = RoomType.Deluxe, Price3Hours = 1000M, Price12Hours = 2500M, Price24Hours = 3500M, Status = RoomStatus.Available, Description = "Deluxe corner room, wrap-around view",     Capacity = 3, Floor = 4, ImageUrl = deluxeUrl,      CreatedAt = seed },

                // ── FLOOR 5 — Super Deluxe Rooms 501–510 (10 rooms) ──────────────
                new Room { RoomId = 49, RoomNumber = "501", Type = RoomType.SuperDeluxe, Price3Hours = 1500M, Price12Hours = 3500M, Price24Hours = 5000M, Status = RoomStatus.Available, Description = "Super deluxe with luxury amenities",   Capacity = 4, Floor = 5, ImageUrl = superDeluxeUrl, CreatedAt = seed },
                new Room { RoomId = 50, RoomNumber = "502", Type = RoomType.SuperDeluxe, Price3Hours = 1500M, Price12Hours = 3500M, Price24Hours = 5000M, Status = RoomStatus.Available, Description = "Super deluxe with luxury amenities",   Capacity = 4, Floor = 5, ImageUrl = superDeluxeUrl, CreatedAt = seed },
                new Room { RoomId = 51, RoomNumber = "503", Type = RoomType.SuperDeluxe, Price3Hours = 1500M, Price12Hours = 3500M, Price24Hours = 5000M, Status = RoomStatus.Available, Description = "Super deluxe with luxury amenities",   Capacity = 4, Floor = 5, ImageUrl = superDeluxeUrl, CreatedAt = seed },
                new Room { RoomId = 52, RoomNumber = "504", Type = RoomType.SuperDeluxe, Price3Hours = 1500M, Price12Hours = 3500M, Price24Hours = 5000M, Status = RoomStatus.Available, Description = "Super deluxe, floor-to-ceiling windows", Capacity = 4, Floor = 5, ImageUrl = superDeluxeUrl, CreatedAt = seed },
                new Room { RoomId = 53, RoomNumber = "505", Type = RoomType.SuperDeluxe, Price3Hours = 1500M, Price12Hours = 3500M, Price24Hours = 5000M, Status = RoomStatus.Available, Description = "Super deluxe, floor-to-ceiling windows", Capacity = 4, Floor = 5, ImageUrl = superDeluxeUrl, CreatedAt = seed },
                new Room { RoomId = 54, RoomNumber = "506", Type = RoomType.SuperDeluxe, Price3Hours = 1500M, Price12Hours = 3500M, Price24Hours = 5000M, Status = RoomStatus.Available, Description = "Super deluxe, floor-to-ceiling windows", Capacity = 4, Floor = 5, ImageUrl = superDeluxeUrl, CreatedAt = seed },
                new Room { RoomId = 55, RoomNumber = "507", Type = RoomType.SuperDeluxe, Price3Hours = 1500M, Price12Hours = 3500M, Price24Hours = 5000M, Status = RoomStatus.Available, Description = "Super deluxe with private lounge area",  Capacity = 4, Floor = 5, ImageUrl = superDeluxeUrl, CreatedAt = seed },
                new Room { RoomId = 56, RoomNumber = "508", Type = RoomType.SuperDeluxe, Price3Hours = 1500M, Price12Hours = 3500M, Price24Hours = 5000M, Status = RoomStatus.Available, Description = "Super deluxe with private lounge area",  Capacity = 4, Floor = 5, ImageUrl = superDeluxeUrl, CreatedAt = seed },
                new Room { RoomId = 57, RoomNumber = "509", Type = RoomType.SuperDeluxe, Price3Hours = 1500M, Price12Hours = 3500M, Price24Hours = 5000M, Status = RoomStatus.Available, Description = "Super deluxe with private lounge area",  Capacity = 4, Floor = 5, ImageUrl = superDeluxeUrl, CreatedAt = seed },
                new Room { RoomId = 58, RoomNumber = "510", Type = RoomType.SuperDeluxe, Price3Hours = 1500M, Price12Hours = 3500M, Price24Hours = 5000M, Status = RoomStatus.Available, Description = "Super deluxe corner suite",              Capacity = 4, Floor = 5, ImageUrl = superDeluxeUrl, CreatedAt = seed },

                // ── FLOOR 6 — Super Duper Suites 601–611 (11 rooms) ──────────────
                new Room { RoomId = 59, RoomNumber = "601", Type = RoomType.SuperDuper, Price3Hours = 2000M, Price12Hours = 5000M, Price24Hours = 7000M, Status = RoomStatus.Available, Description = "Premium super duper suite",               Capacity = 5, Floor = 6, ImageUrl = superDuperUrl,  CreatedAt = seed },
                new Room { RoomId = 60, RoomNumber = "602", Type = RoomType.SuperDuper, Price3Hours = 2000M, Price12Hours = 5000M, Price24Hours = 7000M, Status = RoomStatus.Available, Description = "Premium super duper suite",               Capacity = 5, Floor = 6, ImageUrl = superDuperUrl,  CreatedAt = seed },
                new Room { RoomId = 61, RoomNumber = "603", Type = RoomType.SuperDuper, Price3Hours = 2000M, Price12Hours = 5000M, Price24Hours = 7000M, Status = RoomStatus.Available, Description = "Premium super duper suite",               Capacity = 5, Floor = 6, ImageUrl = superDuperUrl,  CreatedAt = seed },
                new Room { RoomId = 62, RoomNumber = "604", Type = RoomType.SuperDuper, Price3Hours = 2000M, Price12Hours = 5000M, Price24Hours = 7000M, Status = RoomStatus.Available, Description = "Super duper suite with skyline view",     Capacity = 5, Floor = 6, ImageUrl = superDuperUrl,  CreatedAt = seed },
                new Room { RoomId = 63, RoomNumber = "605", Type = RoomType.SuperDuper, Price3Hours = 2000M, Price12Hours = 5000M, Price24Hours = 7000M, Status = RoomStatus.Available, Description = "Super duper suite with skyline view",     Capacity = 5, Floor = 6, ImageUrl = superDuperUrl,  CreatedAt = seed },
                new Room { RoomId = 64, RoomNumber = "606", Type = RoomType.SuperDuper, Price3Hours = 2000M, Price12Hours = 5000M, Price24Hours = 7000M, Status = RoomStatus.Available, Description = "Super duper suite with skyline view",     Capacity = 5, Floor = 6, ImageUrl = superDuperUrl,  CreatedAt = seed },
                new Room { RoomId = 65, RoomNumber = "607", Type = RoomType.SuperDuper, Price3Hours = 2000M, Price12Hours = 5000M, Price24Hours = 7000M, Status = RoomStatus.Available, Description = "Super duper suite, jacuzzi & kitchenette", Capacity = 5, Floor = 6, ImageUrl = superDuperUrl, CreatedAt = seed },
                new Room { RoomId = 66, RoomNumber = "608", Type = RoomType.SuperDuper, Price3Hours = 2000M, Price12Hours = 5000M, Price24Hours = 7000M, Status = RoomStatus.Available, Description = "Super duper suite, jacuzzi & kitchenette", Capacity = 5, Floor = 6, ImageUrl = superDuperUrl, CreatedAt = seed },
                new Room { RoomId = 67, RoomNumber = "609", Type = RoomType.SuperDuper, Price3Hours = 2000M, Price12Hours = 5000M, Price24Hours = 7000M, Status = RoomStatus.Available, Description = "Super duper suite, jacuzzi & kitchenette", Capacity = 5, Floor = 6, ImageUrl = superDuperUrl, CreatedAt = seed },
                new Room { RoomId = 68, RoomNumber = "610", Type = RoomType.SuperDuper, Price3Hours = 2000M, Price12Hours = 5000M, Price24Hours = 7000M, Status = RoomStatus.Available, Description = "Super duper presidential corner suite",    Capacity = 5, Floor = 6, ImageUrl = superDuperUrl,  CreatedAt = seed },
                new Room { RoomId = 69, RoomNumber = "611", Type = RoomType.SuperDuper, Price3Hours = 2000M, Price12Hours = 5000M, Price24Hours = 7000M, Status = RoomStatus.Available, Description = "Super duper presidential corner suite",    Capacity = 5, Floor = 6, ImageUrl = superDuperUrl,  CreatedAt = seed },
            };

            modelBuilder.Entity<Room>().HasData(rooms);
        }
    }
}