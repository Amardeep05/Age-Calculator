using Age_Calculator.Models;
using Microsoft.EntityFrameworkCore;

namespace Age_Calculator.Data
{
    public class AppDBContext: DbContext
    {
        public AppDBContext(DbContextOptions<AppDBContext> options) : base(options)
        {
        }
        public DbSet<Models.AgeCalculator> AgeCalculators { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<AgeCalculator>().HasNoKey();
        }
    }
}
