using Microsoft.EntityFrameworkCore;

namespace WorkProjectManager.Models
{
    public class ApiDbContext : DbContext
    {
        public ApiDbContext(DbContextOptions options) : base(options) 
        {
        
        }

        public DbSet<Users> Users { get; set; }

        public DbSet<Employee> Employees => Set<Employee>();
        public DbSet<Project> Projects => Set<Project>();
        public DbSet<ProjectTask> Tasks => Set<ProjectTask>();
        public DbSet<ProjectEmployee> ProjectEmployees => Set<ProjectEmployee>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ProjectEmployee>()
                .HasKey(pe => new { pe.projectId, pe.employeeId });

            modelBuilder.Entity<ProjectEmployee>()
                .HasOne(pe => pe.project)
                .WithMany(p => p.ProjectEmployees)
                .HasForeignKey(pe => pe.projectId);

            modelBuilder.Entity<ProjectEmployee>()
                .HasOne(pe => pe.employee)
                .WithMany(e => e.ProjectEmployees)
                .HasForeignKey(pe => pe.employeeId);
        }
    }
}
