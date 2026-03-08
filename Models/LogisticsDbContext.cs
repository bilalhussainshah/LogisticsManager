using System.Data.Entity;

namespace LogisticsManager.Models
{
    public class LogisticsDbContext : DbContext
    {
        public LogisticsDbContext()
            : base("name=LogisticsDbContext")
        {
        }

        public DbSet<Customer> Customers { get; set; }
    }
}