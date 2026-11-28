using GoalsCreaterAndTracker.Models;
using Microsoft.EntityFrameworkCore;

namespace GoalsCreaterAndTracker.Data
{
    public class AppDbContext : DbContext
    {
        // Create db if doesn't exit or connect to existing db
        public DbSet<Goal> Goals { get; set; }
        public DbSet<Step> Steps { get; internal set; }
        public DbSet<Settings> Settings { get; internal set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Connects to goals.db in your app's local folder (or creates it if missing)
            optionsBuilder.UseSqlite("Data Source=goals.db");
        }
    }
}
