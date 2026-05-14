using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TimesheetManagement.Domain.Entities
{
    [Table("timesheets")]
    public class Timesheet
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [Column("employee_id")]
        public string EmployeeId { get; set; } = string.Empty;

        [Required]
        [Column("week_start_date")]
        public DateTime WeekStartDate { get; set; }

        [Required]
        [Column("week_end_date")]
        public DateTime WeekEndDate { get; set; }

        [Required]
        [Column("status")]
        public TimesheetStatus Status { get; set; }

        [Column("submitted_at")]
        public DateTime? SubmittedAt { get; set; }

        [Column("submitted_by")]
        public string? SubmittedBy { get; set; }

        [Column("approved_by")]
        public string? ApprovedBy { get; set; }

        [Column("approved_at")]
        public DateTime? ApprovedAt { get; set; }

        [Column("reason")]
        public string? Reason { get; set; }

        [Required]
        [Column("total_hours", TypeName = "decimal(5,2)")]
        public decimal TotalHours { get; set; } = 0;

        [Required]
        [Column("billable_hours", TypeName = "decimal(5,2)")]
        public decimal BillableHours { get; set; } = 0;

        [Required]
        [Column("non_billable_hours", TypeName = "decimal(5,2)")]
        public decimal NonBillableHours { get; set; } = 0;

        [Required]
        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Required]
        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        [Required]
        [Column("is_deleted")]
        public bool IsDeleted { get; set; } = false;


        public virtual ICollection<TimesheetTask> TimesheetTasks { get; set; }
            = new List<TimesheetTask>();
    }

    public enum TimesheetStatus
    {
        Draft = 0,
        Submitted = 1,
        Approved = 2,
        Rejected = 3
    }
}
