using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TimesheetManagement.Domain.Entities
{
    [Table("project")]
    public class Project
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Required, MaxLength(50)]
        [Column("projectcode")]
        public required string ProjectCode { get; set; }

        [Required, MaxLength(200)]
        [Column("projectname")]
        public required string ProjectName { get; set; }

        [MaxLength(200)]
        [Column("ado_projectname")]
        public string? AdoProjectName { get; set; }

        [MaxLength(200)]
        [Column("ado_projectid")]
        public string? AdoProjectId { get; set; }

        [MaxLength(50)]
        [Column("projecttype")]
        public string? ProjectType { get; set; }

        [MaxLength(100)]
        [Column("customer")]
        public string? Customer { get; set; }

        [MaxLength(100)]
        [Column("projectmanager")]
        public string? ProjectManager { get; set; }

        [MaxLength(100)]
        [Column("deliverymanager")]
        public string? DeliveryManager { get; set; }

        [MaxLength(100)]
        [Column("deliveryhead")]
        public string? DeliveryHead { get; set; }

        [MaxLength(100)]
        [Column("accountmanager")]
        public string? AccountManager { get; set; }

        [Column("projectbudgetusd", TypeName = "decimal(18,2)")]
        public decimal? ProjectBudgetUSD { get; set; }

        [Column("projectapprovedcost", TypeName = "decimal(18,2)")]
        public decimal? ProjectApprovedCost { get; set; }

        [Column("projectapprovedrevenue", TypeName = "decimal(18,2)")]
        public decimal? ProjectApprovedRevenue { get; set; }

        [Column("startdate")]
        public DateTime? StartDate { get; set; }

        [Column("enddate")]
        public DateTime? EndDate { get; set; }

        [MaxLength(50)]
        [Column("status")]
        public string? Status { get; set; }

        [MaxLength(200)]
        [Column("adolink")]
        public string? AdoLink { get; set; }

        [NotMapped]
        public bool IsLinkedToAdo => !string.IsNullOrWhiteSpace(AdoLink);

        [Column("isdeleted")]
        public bool IsDeleted { get; set; } = false;

        [Column("createdat")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [Column("updatedat")]
        public DateTime? UpdatedAt { get; set; }

        public List<UserRolePermission>? UserRolePermissions { get; set; } = new();
    }
}
