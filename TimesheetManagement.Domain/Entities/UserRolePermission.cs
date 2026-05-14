using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TimesheetManagement.Domain.Entities
{
    [Table("user_role_permission")]
    public class UserRolePermission
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        // role id (could be enum or FK to roles table in future)
        [MaxLength(100)]
        [Column("role")]
        public required string Role { get; set; }

        // user id reference (int here; adjust if you use GUIDs)
        [MaxLength(100)]
        [Column("user")]
        public required string User { get; set; }

        // FK to project
        [Column("project_id")]
        public int ProjectId { get; set; }

        [ForeignKey("ProjectId")]
        public Project? Project { get; set; }
    }
}
