using System;
using System.Collections.Generic;

namespace TimesheetManagement.Application.DTOs
{
    public class UserRolePermissionDto
    {
        public int? Id { get; set; }
        public string Role { get; set; }
        public string User { get; set; }
        public int? ProjectId { get; set; }
    }
    public class ProjectCreateDto
    {
        public string ProjectCode { get; set; } = null!;
        public string ProjectName { get; set; } = null!;
        public string? AdoProjectName { get; set; }
        public string? AdoProjectId { get; set; }
        public string? ProjectType { get; set; }
        public string? Customer { get; set; }
        public string? ProjectManager { get; set; }
        public string? DeliveryManager { get; set; }
        public string? DeliveryHead { get; set; }
        public string? AccountManager { get; set; }
        public decimal? ProjectBudgetUSD { get; set; }
        public decimal? ProjectApprovedCost { get; set; }
        public decimal? ProjectApprovedRevenue { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? Status { get; set; }
        public string? AdoLink { get; set; }

        public List<UserRolePermissionDto>? UserRolePermissions { get; set; } = new();
    }

    public class ProjectUpdateDto : ProjectCreateDto
    {
        public int Id { get; set; }
    }

    public class ProjectResponseDto
    {
        public int Id { get; set; }
        public string ProjectCode { get; set; } = null!;
        public string ProjectName { get; set; } = null!;
        public string? AdoProjectId { get; set; }
        public string? AdoProjectName { get; set; }
        public string? ProjectType { get; set; }
        public string? Customer { get; set; }
        public string? ProjectManager { get; set; }
        public string? DeliveryManager { get; set; }
        public string? DeliveryHead { get; set; }
        public string? AccountManager { get; set; }
        public decimal? ProjectBudgetUSD { get; set; }
        public decimal? ProjectApprovedCost { get; set; }
        public decimal? ProjectApprovedRevenue { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? Status { get; set; }
        public string? AdoLink { get; set; }
        public bool IsLinkedToAdo { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public List<UserRolePermissionDto> UserRolePermissions { get; set; } = new();
        public List<string> UserPermissions { get; set; } = new();
    }

    public class ProjectSyncDto
    {
        public string AdoProjectId { get; set; } = null!;
        public string? AdoProjectName { get; set; }
        public string? AdoLink { get; set; }
        public string? ProjectCode { get; set; }
        public string? ProjectType { get; set; }
        public string? Customer { get; set; }
        public string? Status { get; set; }
    }  
}
