using Microsoft.EntityFrameworkCore;
using UserEmp.Models;

namespace UserEmp.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Employee> Employees { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Employee>()
                .HasOne(e => e.User)
                .WithMany(u => u.Employees)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.SetNull);

            // Seed data (example) - this is inserted automatically by migrations
            modelBuilder.Entity<User>().HasData(
                new User { Id = 1, FullName = "Admin User", Email = "admin@example.com", Phone = "1234567890" },
                new User { Id = 2, FullName = "Alice Example", Email = "alice@example.com", Phone = "9876543210" }
            );

            modelBuilder.Entity<Employee>().HasData(
                new Employee { Id = 1, Name = "James Anderson", Position = "Developer", Salary = 35000m, UserId = 1 },
                new Employee { Id = 2, Name = "Steve Smith", Position = "Tester", Salary = 30000m, UserId = 2 }
            );
        }
    }
}
