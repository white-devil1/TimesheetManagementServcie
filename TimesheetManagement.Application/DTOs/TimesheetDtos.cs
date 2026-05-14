using System;
using System.Collections.Generic;
using TimesheetManagement.Domain.Entities;

namespace TimesheetManagement.Application.DTOs
{
    public class CreateTimesheetDto
    {
        public string EmployeeId { get; set; } = string.Empty;
        public DateTime WeekStartDate { get; set; }
        public DateTime WeekEndDate { get; set; }
        public string? SubmittedBy { get; set; }
        public bool IsBillable { get; set; }
        public string? Reason { get; set; }
        public decimal TotalHours { get; set; } = 0;
        public TimesheetStatus Status { get; set; }

        public ICollection<CreateTimesheetTaskDto> TimesheetTasks { get; set; } = new List<CreateTimesheetTaskDto>();
    }

    public class CreateTimesheetTaskDto
    {
        public int AdoWorkItemId { get; set; }
        public string AdoWorkItem { get; set; } = string.Empty;
        public string AdoProjectId { get; set; } = string.Empty;
        public int? ProjectId { get; set; }
        public TimesheetStatus Status { get; set; }
        public string? SubmittedBy { get; set; }
        public string? Reason { get; set; }
        public ICollection<TimesheetEntryDto> TimesheetEntries { get; set; } = new List<TimesheetEntryDto>();
    }

    public class UpdateTimesheetDto 
    {
        public string? SubmittedBy { get; set; }
        public bool IsBillable { get; set; }
        public string? Reason { get; set; }
        public decimal TotalHours { get; set; } = 0;
        public ICollection<UpdateTimesheetTaskDto> TimesheetTasks { get; set; } = new List<UpdateTimesheetTaskDto>();
        public TimesheetStatus Status { get; set; }
        public string? ApprovedBy { get; set; }
    }

    public class UpdateTimesheetTaskDto
    {
        public int? Id { get; set; }
        public int AdoWorkItemId { get; set; }
        public string AdoWorkItem { get; set; } = string.Empty;
        public string AdoProjectId { get; set; } = string.Empty;
        public int? ProjectId { get; set; }
        public TimesheetStatus Status { get; set; }
        public string? SubmittedBy { get; set; }
        public string? ApprovedBy { get; set; }
        public string? Reason { get; set; }
        public ICollection<TimesheetEntryDto> TimesheetEntries { get; set; } = new List<TimesheetEntryDto>();
    }

    public class TimesheetEntryDto
    {
        public int? Id { get; set; }
        public DateTime Date { get; set; }
        public decimal HoursLogged { get; set; }
        public string? Description { get; set; }
        public bool IsBillable { get; set; }
        public TimesheetEntryType EntryType { get; set; }
    }


    public class TimesheetFilterDto
    {
        public string? EmployeeId { get; set; }
        public string[]? EmployeeIds { get; set; }
        public TimesheetStatus? Status { get; set; }
        public bool? IsBillable { get; set; }
        public int? ProjectId { get; set; }
        public int? AdoWorkItemId { get; set; }
        public DateTime? WeekStartDate { get; set; }
        public DateTime? WeekEndDate { get; set; }
    }

    public class TimesheetResponseDto
    {
        public int Id { get; set; }
        public string EmployeeId { get; set; } = string.Empty;
        public string EmployeeName { get; set; } = string.Empty;
        public DateTime WeekStartDate { get; set; }
        public DateTime WeekEndDate { get; set; }
        public TimesheetStatus Status { get; set; }
        public decimal TotalHours { get; set; }

        public List<TimesheetTaskResponseDto> TimesheetTasks { get; set; } = new();
    }

    public class TimesheetTaskResponseDto
    {
        public int Id { get; set; }
        public int AdoWorkItemId { get; set; }
        public string AdoWorkItem { get; set; } = string.Empty;
        public string AdoProjectId { get; set; } = string.Empty;
        public int? ProjectId { get; set; }
        public string? SubmittedBy { get; set; }
        public string? ApprovedBy { get; set; }
        public TimesheetStatus Status { get; set; }
        public string? Reason { get; set; }
        public List<TimesheetEntryResponseDto> TimesheetEntries { get; set; } = new();
    }

    public class TimesheetEntryResponseDto
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public decimal HoursLogged { get; set; }
        public string? Description { get; set; }
        public bool IsBillable { get; set; }
        public TimesheetEntryType EntryType { get; set; }
    }

    public class PatchTimesheetStatusDto
    {
        public int Id { get; set; }
        public TimesheetStatus Status { get; set; }
        public string? Reason { get; set; }
        public string? ApprovedBy { get; set; }
        public ICollection<PatchTimesheetTaskStatusDto> TimesheetTasks { get; set; } = new List<PatchTimesheetTaskStatusDto>();
    }

    public class PatchTimesheetTaskStatusDto
    {
        public int Id { get; set; }
        public TimesheetStatus Status { get; set; }
        public string? ApprovedBy { get; set; }
        public string? Reason { get; set; }
    }

    public class AttendanceReportFilterDto
    {
        public string? EmployeeId { get; set; }
        public string[]? EmployeeIds { get; set; }
        public int? ProjectId { get; set; }
        public string? Role { get; set; }
        public TimesheetStatus? Status { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
    }

    public class AttendanceReportDto
    {
        public string EmployeeId { get; set; } = string.Empty;
        public string EmployeeName { get; set; } = string.Empty;
        public int ProjectId { get; set; }
        public string ProjectName { get; set; } = string.Empty;
        // public int? TaskId { get; set; }
        // public string TaskName { get; set; } = string.Empty;
        // public DateTime Date { get; set; }
        public decimal WorkingHours { get; set; }
        // public decimal CostPerHour { get; set; }
        // public string Role { get; set; } = string.Empty;
        public TimesheetStatus Status { get; set; }
    }
}
