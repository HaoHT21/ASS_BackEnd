using Microsoft.EntityFrameworkCore;
using AssignmentGD1.Models; // Đảm bảo có using Models

namespace AssignmentGD1.Data
{
    // Kế thừa từ DbContext
    public class MinecraftDbContext : DbContext
    {
        public MinecraftDbContext(DbContextOptions<MinecraftDbContext> options) : base(options)
        {
        }

        // Định nghĩa các DbSet (Tương ứng với các bảng trong DB)
        public DbSet<Account> Accounts { get; set; } = default!;
        public DbSet<Item> Items { get; set; } = default!;
        public DbSet<Vehicle> Vehicles { get; set; } = default!;
        public DbSet<TransactionHistory> TransactionHistories { get; set; } = default!;
        public DbSet<GameMode> GameModes { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // 1. Cấu hình BẮT BUỘC đặt tên bảng số ít (SỬA LỖI 'Invalid object name Accounts')
            modelBuilder.Entity<Account>().ToTable("Account");
            modelBuilder.Entity<Item>().ToTable("Item");
            modelBuilder.Entity<Vehicle>().ToTable("Vehicle");
            modelBuilder.Entity<TransactionHistory>().ToTable("TransactionHistory");
            modelBuilder.Entity<GameMode>().ToTable("GameMode");

            // 2. Bổ sung Seed Data cho GameMode (Để CurrentModeID = 1 hợp lệ)
            modelBuilder.Entity<GameMode>().HasData(
                new GameMode { GameModeID = 1, ModeName = "Survival" },
                new GameMode { GameModeID = 2, ModeName = "Creative" },
                new GameMode { GameModeID = 3, ModeName = "Adventure" }
            );

            // 3. Bổ sung Seed Data cho Account (để có PlayerID 1)
            modelBuilder.Entity<Account>().HasData(
                new Account
                {
                    PlayerID = 1,
                    Username = "TestPlayer",
                    EXP = 100,
                    // Quan trọng: Phải sử dụng DateTime.Now.Date nếu DB không hỗ trợ chính xác DateTime.Now
                    RegistrationDate = DateTime.Now.Date,
                    Email = "test@mc.com",
                    PasswordHash = "hashed",
                    CurrentModeID = 1 // Liên kết với GameMode "Survival"
                }
            );

            // Bổ sung các cấu hình khác tại đây nếu cần...

            base.OnModelCreating(modelBuilder);
        }
    }
}