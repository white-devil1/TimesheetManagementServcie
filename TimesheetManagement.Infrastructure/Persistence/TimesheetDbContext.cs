using Microsoft.EntityFrameworkCore;
using TimesheetManagement.Domain.Entities;

namespace TimesheetManagement.Infrastructure.Persistence
{
    public class TimesheetDbContext : DbContext
    {
        public TimesheetDbContext(DbContextOptions<TimesheetDbContext> options) : base(options)
        {
        }

        public DbSet<Project> Projects { get; set; }
        public DbSet<ProjectAllocation> ProjectAllocations { get; set; }
        public DbSet<Timesheet> Timesheets { get; set; }
        public DbSet<TimesheetEntry> TimesheetEntries { get; set; }
        public DbSet<TimesheetTask> TimesheetTasks { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<ProjectRole> ProjectRoles { get; set; }
        public DbSet<ProjectRolePermission> ProjectRolePermissions { get; set; }
        public DbSet<Permission> Permissions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            // Setup Keys and relationships if not fully defined in entities via DataAnnotations
            modelBuilder.Entity<ProjectAllocation>().HasKey(p => p.Id);
            modelBuilder.Entity<Project>().HasKey(p => p.Id);
            modelBuilder.Entity<Timesheet>().HasKey(t => t.Id);
            modelBuilder.Entity<TimesheetEntry>().HasKey(e => e.Id);
            modelBuilder.Entity<TimesheetTask>().HasKey(t => t.Id);
            modelBuilder.Entity<Customer>().HasKey(c => c.Id);
            modelBuilder.Entity<ProjectRole>().HasKey(r => r.Id);
            modelBuilder.Entity<ProjectRolePermission>().HasKey(p => p.Id);
            modelBuilder.Entity<Permission>().HasKey(p => p.Id);
            
            // Link Table configuration
            modelBuilder.Entity<ProjectRolePermission>()
                .HasOne(rp => rp.Role)
                .WithMany()
                .HasForeignKey(rp => rp.RoleId);

            modelBuilder.Entity<ProjectRolePermission>()
                .HasOne(rp => rp.Permission)
                .WithMany(p => p.ProjectRolePermissions)
                .HasForeignKey(rp => rp.PermissionId);

            // Seed Static Permissions
            modelBuilder.Entity<Permission>().HasData(
                new Permission { Id = 1, Name = "ResourceAllocation.Create", Description = "Create resource allocations", Module = "Resource Allocation", Action = "Create", CreatedAt = DateTime.UtcNow, IsDeleted = false },
                new Permission { Id = 2, Name = "ResourceAllocation.Edit", Description = "Edit resource allocations", Module = "Resource Allocation", Action = "Edit", CreatedAt = DateTime.UtcNow, IsDeleted = false },
                new Permission { Id = 3, Name = "ResourceAllocation.View", Description = "View resource allocations", Module = "Resource Allocation", Action = "View", CreatedAt = DateTime.UtcNow, IsDeleted = false },
                new Permission { Id = 4, Name = "ResourceAllocation.Delete", Description = "Delete resource allocations", Module = "Resource Allocation", Action = "Delete", CreatedAt = DateTime.UtcNow, IsDeleted = false },

                new Permission { Id = 5, Name = "Project.Create", Description = "Create projects", Module = "Project", Action = "Create", CreatedAt = DateTime.UtcNow, IsDeleted = false },
                new Permission { Id = 6, Name = "Project.Edit", Description = "Edit projects", Module = "Project", Action = "Edit", CreatedAt = DateTime.UtcNow, IsDeleted = false },
                new Permission { Id = 7, Name = "Project.View", Description = "View projects", Module = "Project", Action = "View", CreatedAt = DateTime.UtcNow, IsDeleted = false },
                new Permission { Id = 8, Name = "Project.Delete", Description = "Delete projects", Module = "Project", Action = "Delete", CreatedAt = DateTime.UtcNow, IsDeleted = false },

                new Permission { Id = 9, Name = "TimesheetApproval.View", Description = "View timesheets for approval", Module = "Timesheet Approval", Action = "View", CreatedAt = DateTime.UtcNow, IsDeleted = false },
                new Permission { Id = 10, Name = "TimesheetApproval.ApproveReject", Description = "Approve or Reject timesheets", Module = "Timesheet Approval", Action = "Approve/Reject", CreatedAt = DateTime.UtcNow, IsDeleted = false },

                new Permission { Id = 11, Name = "Timesheet.View", Description = "View personal timesheets", Module = "Timesheet", Action = "View", CreatedAt = DateTime.UtcNow, IsDeleted = false },
                new Permission { Id = 12, Name = "Timesheet.Submit", Description = "Submit timesheets", Module = "Timesheet", Action = "Submit", CreatedAt = DateTime.UtcNow, IsDeleted = false },

                new Permission { Id = 13, Name = "AttendanceReport.View", Description = "View attendance report", Module = "Reports", Action = "Attendance", CreatedAt = DateTime.UtcNow, IsDeleted = false },
                new Permission { Id = 14, Name = "ResourceUtilizationReport.View", Description = "View resource utilization report", Module = "Reports", Action = "Utilization", CreatedAt = DateTime.UtcNow, IsDeleted = false }
            );
            
            // Optional DB specific configurations like max-length string handling
        }
    }
}
