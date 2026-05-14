using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TimesheetManagement.Domain.Entities
{
    [Table("timesheet_tasks")]
    public class TimesheetTask
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [Column("timesheet_id")]
        public int TimesheetId { get; set; }

        [Required]
        [Column("ado_work_item_id")]
        public int AdoWorkItemId { get; set; }

        [MaxLength(500)]
        [Column("ado_work_item")]
        public string AdoWorkItem { get; set; } = string.Empty;

        [MaxLength(200)]
        [Column("ado_project_id")]
        public string AdoProjectId { get; set; } = string.Empty;

        [Column("project_id")]
        public int? ProjectId { get; set; }

        [Required]
        [Column("status")]
        public TimesheetStatus Status { get; set; }

        [Column("submitted_at")]
        public DateTime? SubmittedAt { get; set; }

        [Column("submitted_by")]
        public string? SubmittedBy { get; set; }

        [Column("approved_at")]
        public DateTime? ApprovedAt { get; set; }

        [Column("approved_by")]
        public string? ApprovedBy { get; set; }

        [MaxLength(1000)]
        [Column("reason")]
        public string? Reason { get; set; }

        [Required]
        [Column("is_deleted")]
        public bool IsDeleted { get; set; } = false;

        [Required]
        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Required]
        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // 🔗 Navigation Properties
        [ForeignKey(nameof(TimesheetId))]
        public virtual Timesheet Timesheet { get; set; } = null!;

        public virtual ICollection<TimesheetEntry> TimesheetEntries { get; set; }
            = new List<TimesheetEntry>();
    }
}
