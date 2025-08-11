using Microsoft.EntityFrameworkCore;
using TaskBackend.Models;

namespace TaskBackend.Context
{
    public class EmployeeContext : DbContext
    {
        public EmployeeContext() { }
        public EmployeeContext(DbContextOptions<EmployeeContext> options) : base(options) { }

        public virtual DbSet<Employee> Employees { get; set; }
        public virtual DbSet<AdditionalProperties> AdditionalProperties { get; set; }
        public virtual DbSet<EmployeeProperty> EmployeeProperties { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<EmployeeProperty>().HasKey(k => new { k.PropertyID, k.EmployeeID });
            base.OnModelCreating(modelBuilder);
        }
    }
}
