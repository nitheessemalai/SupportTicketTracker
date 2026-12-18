using Microsoft.EntityFrameworkCore;
using TicketManagement.Models;

namespace TicketManagement.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Ticket> Tickets { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Ticket>()
                .Property(t => t.Priority)
                .HasConversion<string>();

            modelBuilder.Entity<Ticket>()
                .Property(t => t.Status)
                .HasConversion<string>();

            modelBuilder.Entity<Ticket>().HasData(
                new Ticket
                {
                    Id = 1,
                    Title = "Login not working",
                    Description = "Customer cannot log in.",
                    CustomerEmail = "john@example.com",
                    Priority = TicketPriority.High,
                    Status = TicketStatus.Open,
                    CreatedDate = new DateTime(2026, 1, 1)
                },
                new Ticket
                {
                    Id = 2,
                    Title = "Payment issue",
                    Description = "Payment transaction failed.",
                    CustomerEmail = "alice@example.com",
                    Priority = TicketPriority.High,
                    Status = TicketStatus.InProgress,
                    CreatedDate = new DateTime(2026, 1, 2)
                },
                new Ticket
                {
                    Id = 3,
                    Title = "Profile update",
                    Description = "Unable to update profile.",
                    CustomerEmail = "bob@example.com",
                    Priority = TicketPriority.Medium,
                    Status = TicketStatus.Open,
                    CreatedDate = new DateTime(2026, 1, 3)
                },
                new Ticket
                {
                    Id = 4,
                    Title = "Slow dashboard",
                    Description = "Dashboard loading slowly.",
                    CustomerEmail = "sam@example.com",
                    Priority = TicketPriority.Low,
                    Status = TicketStatus.Closed,
                    CreatedDate = new DateTime(2026, 1, 4)
                },
                new Ticket
                {
                    Id = 5,
                    Title = "Password reset",
                    Description = "Reset email not received.",
                    CustomerEmail = "mary@example.com",
                    Priority = TicketPriority.Medium,
                    Status = TicketStatus.Open,
                    CreatedDate = new DateTime(2026, 1, 5)
                },
                new Ticket
                {
                    Id = 6,
                    Title = "Incorrect invoice",
                    Description = "Invoice amount is incorrect.",
                    CustomerEmail = "tom@example.com",
                    Priority = TicketPriority.High,
                    Status = TicketStatus.InProgress,
                    CreatedDate = new DateTime(2026, 1, 6)
                },
                new Ticket
                {
                    Id = 7,
                    Title = "Notification issue",
                    Description = "Notifications are not appearing.",
                    CustomerEmail = "anna@example.com",
                    Priority = TicketPriority.Low,
                    Status = TicketStatus.Open,
                    CreatedDate = new DateTime(2026, 1, 7)
                },
                new Ticket
                {
                    Id = 8,
                    Title = "Account settings",
                    Description = "Unable to change account settings.",
                    CustomerEmail = "mark@example.com",
                    Priority = TicketPriority.Medium,
                    Status = TicketStatus.Closed,
                    CreatedDate = new DateTime(2026, 1, 8)
                }
            );
        }
    }
}