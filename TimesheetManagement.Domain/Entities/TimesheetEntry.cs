using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TimesheetManagement.Domain.Entities
{
    [Table("timesheet_entries")]
    public class TimesheetEntry
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required]
        [Column("timesheet_task_id")]
        public int TimesheetTaskId { get; set; }

        [Required]
        [Column("date")]
        public DateTime Date { get; set; }

        [Required]
        [Column("hours_logged", TypeName = "decimal(4,2)")]
        public decimal HoursLogged { get; set; }

        [Column("description")]
        public string? Description { get; set; }

        [Required]
        [Column("is_billable")]
        public bool IsBillable { get; set; }

        [Required]
        [Column("entry_type")]
        public TimesheetEntryType EntryType { get; set; }

        [Required]
        [Column("created_at")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Required]
        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        [Required]
        [Column("is_deleted")]
        public bool IsDeleted { get; set; } = false;

        // 🔗 Navigation Properties
        [ForeignKey(nameof(TimesheetTaskId))]
        public virtual TimesheetTask TimesheetTask { get; set; } = null!;
    }

    public enum TimesheetEntryType
    {
        Work = 0,
        Leave = 1,
        Holiday = 2,
        Training = 3,
        Meeting = 4,
        Other = 5
    }
}
