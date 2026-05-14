using System;
using System.ComponentModel.DataAnnotations;

namespace TimesheetManagement.Application.DTOs
{
    public class ProjectAllocationDto
    {
        public int Id { get; set; }
        public int ProjectId { get; set; }
        public string ProjectName { get; set; } = string.Empty;
        public string AdoProjectId { get; set; } = string.Empty;
        public string EmployeeId { get; set; } = string.Empty;
        public string EmployeeName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public decimal AllocationPercentage { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class ProjectAllocationCreateDto
    {
        [Required]
        public int ProjectId { get; set; }
        [Required]
        public string EmployeeId { get; set; } = string.Empty;
        [Required]
        public string Role { get; set; } = string.Empty;
        [Required]
        public DateTime FromDate { get; set; }
        [Required]
        public DateTime ToDate { get; set; }
        [Required]
        [Range(0, 100)]
        public decimal AllocationPercentage { get; set; }
        public string? CreatedBy { get; set; }
    }

    public class ProjectAllocationUpdateDto
    {
        [Required]
        public int Id { get; set; }
        [Required]
        public int ProjectId { get; set; }
        [Required]
        public string EmployeeId { get; set; } = string.Empty;
        [Required]
        public string Role { get; set; } = string.Empty;
        [Required]
        public DateTime FromDate { get; set; }
        [Required]
        public DateTime ToDate { get; set; }
        [Required]
        [Range(0, 100)]
        public decimal AllocationPercentage { get; set; }
        public string? UpdatedBy { get; set; }
    }

    public class ProjectAllocationFilterRequestDto : PaginationRequestDto
    {
        public int? ProjectId { get; set; }
        public string? EmployeeId { get; set; }
        public string[]? EmployeeIds { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string? Search { get; set; }
    }
    public class ResourceUtilizationReportFilterRequestDto
    {
        public string[]? EmployeeIds { get; set; }
        public int? ProjectId { get; set; }
        public string? Role { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
    }

    public class ResourceUtilizationReportDto
    {
        public string EmployeeId { get; set; } = string.Empty;
        public string EmployeeName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public List<ProjectAllocationDetailDto> Projects { get; set; } = new();
        public decimal TotalAllocation { get; set; }
        public decimal PendingAllocation { get; set; }
        public decimal OverAllocation { get; set; }
    }

    public class ProjectAllocationDetailDto
    {
        public string ProjectName { get; set; } = string.Empty;
        public decimal Allocation { get; set; }
    }
}
