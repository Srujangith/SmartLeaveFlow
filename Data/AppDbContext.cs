using Microsoft.EntityFrameworkCore;
using SmartLeaveFlow.Models;

namespace SmartLeaveFlow.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<LeaveRequest> LeaveRequests { get; set; }
        public DbSet<LeaveSummaryView> LeaveSummaries { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<LeaveSummaryView>()
                .HasNoKey()
                .ToView("vw_LeaveSummary");
        }
    }
}