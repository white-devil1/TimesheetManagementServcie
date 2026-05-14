using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TimesheetManagement.Domain.Entities
{
    [Table("project_allocations")]
    public class ProjectAllocation
    {
        private ProjectAllocation() { }

        public ProjectAllocation(int projectId, string employeeId, string role, DateTime fromDate, DateTime toDate, decimal allocationPercentage)
        {
            if (fromDate > toDate)
                throw new ArgumentException("From date cannot be after to date");

            if (allocationPercentage < 0 || allocationPercentage > 100)
                throw new ArgumentException("Allocation percentage must be between 0 and 100");

            ProjectId = projectId;
            EmployeeId = employeeId;
            Role = role;
            FromDate = fromDate;
            ToDate = toDate;
            AllocationPercentage = allocationPercentage;
            CreatedAt = DateTime.UtcNow;
            UpdatedAt = DateTime.UtcNow;
            IsActive = true;
        }

        [Key]
        [Column("id")]
        public int Id { get; private set; }

        [Required]
        [Column("project_id")]
        public int ProjectId { get; private set; }

        [Required]
        [Column("employee_id")]
        public string EmployeeId { get; private set; } = string.Empty;
        
        [Required]
        [MaxLength(100)]
        [Column("role")]
        public string Role { get; private set; } = string.Empty; 
        
        [Required]
        [Column("from_date")]
        public DateTime FromDate { get; private set; }

        [Required]
        [Column("to_date")]
        public DateTime ToDate { get; private set; }

        [Required]
        [Column("allocation_percentage")]
        public decimal AllocationPercentage { get; private set; }

        [Required]
        [Column("is_active")]
        public bool IsActive { get; private set; }

        [Required]
        [Column("created_at")]
        public DateTime CreatedAt { get; private set; }

        [Required]
        [Column("updated_at")]
        public DateTime UpdatedAt { get; private set; }

        [MaxLength(100)]
        [Column("created_by")]
        public string? CreatedBy { get; private set; }

        [MaxLength(100)]
        [Column("updated_by")]
        public string? UpdatedBy { get; private set; }

        // Navigation properties
        [ForeignKey(nameof(ProjectId))]
        public virtual Project Project { get; private set; } = null!;

        public void Update(int projectId, string employeeId, string role, DateTime fromDate, DateTime toDate, decimal allocationPercentage, string? updatedBy)
        {
            if (fromDate > toDate)
                throw new ArgumentException("From date cannot be after to date");

            if (allocationPercentage < 0 || allocationPercentage > 100)
                throw new ArgumentException("Allocation percentage must be between 0 and 100");

            ProjectId = projectId;
            EmployeeId = employeeId;
            Role = role;
            FromDate = fromDate;
            ToDate = toDate;
            AllocationPercentage = allocationPercentage;
            UpdatedBy = updatedBy;
            UpdatedAt = DateTime.UtcNow;
        }

        public void Deactivate(string? updatedBy)
        {
            IsActive = false;
            UpdatedBy = updatedBy;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
