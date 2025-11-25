using Microsoft.EntityFrameworkCore;
using Vacations.Backend.Entities;

namespace Vacations.Backend.Data
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options)
        {
            
        }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<Period> Periods { get; set; }
        public DbSet<Holiday> Holidays { get; set; }
    }
}
