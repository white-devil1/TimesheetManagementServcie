using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using TimesheetManagement.Application.DTOs;
using TimesheetManagement.Application.Interfaces;
using TimesheetManagement.Application.Interfaces.Repositories;
using TimesheetManagement.Domain.Entities;

namespace TimesheetManagement.Infrastructure.Services
{
    public class TimesheetService : ITimesheetService
    {
        private readonly ITimesheetRepository _repository;
        private readonly ILogger<TimesheetService> _logger;

        public TimesheetService(ITimesheetRepository repository, ILogger<TimesheetService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<TimesheetResponseDto?> GetByIdAsync(int id)
        {
            try
            {
                var timesheet = await _repository.GetByIdAsync(id);
                return timesheet != null ? MapToDto(timesheet) : null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching Timesheet {Id}", id);
                throw;
            }
        }

        public async Task<TimesheetResponseDto> CreateAsync(CreateTimesheetDto dto)
        {
            try
            {
                var entity = new Timesheet
                {
                    EmployeeId = dto.EmployeeId,
                    WeekStartDate = dto.WeekStartDate,
                    WeekEndDate = dto.WeekEndDate,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow,
                    Status = dto.Status
                };

                foreach (var tkDto in dto.TimesheetTasks)
                {
                    var task = new TimesheetTask
                    {
                        AdoWorkItemId = tkDto.AdoWorkItemId,
                        AdoWorkItem = tkDto.AdoWorkItem,
                        AdoProjectId = tkDto.AdoProjectId,
                        ProjectId = tkDto.ProjectId,
                        Status = tkDto.Status,
                        SubmittedBy = tkDto.SubmittedBy,
                        Reason = tkDto.Reason,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    };

                    foreach (var e in tkDto.TimesheetEntries)
                    {
                        task.TimesheetEntries.Add(new TimesheetEntry
                        {
                            Date = e.Date,
                            HoursLogged = e.HoursLogged,
                            Description = e.Description,
                            IsBillable = e.IsBillable,
                            EntryType = e.EntryType,
                            CreatedAt = DateTime.UtcNow,
                            UpdatedAt = DateTime.UtcNow
                        });
                    }

                    entity.TimesheetTasks.Add(task);
                }

                var result = await _repository.AddAsync(entity);
                return MapToDto(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Service CreateAsync failed");
                throw;
            }
        }

        public async Task<TimesheetResponseDto?> UpdateAsync(int id, UpdateTimesheetDto dto)
        {
            try
            {
                var entity = await _repository.GetByIdAsync(id);
                if (entity == null) return null;

                // ================= ROOT UPDATE =================
                //entity.WeekStartDate = DateTimeHelper.ToUtc(dto.WeekStartDate);
                //entity.WeekEndDate = DateTimeHelper.ToUtc(dto.WeekEndDate);
                entity.Status = dto.Status;
                entity.SubmittedBy = dto.SubmittedBy;
                entity.TotalHours = dto.TotalHours;
                entity.UpdatedAt = DateTime.UtcNow;

                foreach (var tkDto in dto.TimesheetTasks)
                {
                    if (tkDto.Id == 0 || tkDto.Id == null)
                    {
                        var newTask = new TimesheetTask
                        {
                            AdoWorkItemId = tkDto.AdoWorkItemId,
                            AdoWorkItem = tkDto.AdoWorkItem,
                            AdoProjectId = tkDto.AdoProjectId,
                            ProjectId = tkDto.ProjectId,
                            Status = tkDto.Status,
                            SubmittedBy = tkDto.SubmittedBy,
                            ApprovedBy = tkDto.ApprovedBy,
                            Reason = tkDto.Reason,
                            CreatedAt = DateTime.UtcNow,
                            UpdatedAt = DateTime.UtcNow
                        };

                        foreach (var eDto in tkDto.TimesheetEntries)
                        {
                            newTask.TimesheetEntries.Add(new TimesheetEntry
                            {
                                Date = DateTimeHelper.ToUtc(eDto.Date),
                                HoursLogged = eDto.HoursLogged,
                                Description = eDto.Description,
                                IsBillable = eDto.IsBillable,
                                EntryType = eDto.EntryType,
                                CreatedAt = DateTime.UtcNow,
                                UpdatedAt = DateTime.UtcNow
                            });
                        }
                        entity.TimesheetTasks.Add(newTask);
                    }
                    else
                    {
                        var existingTask = entity.TimesheetTasks.FirstOrDefault(x => x.Id == tkDto.Id);
                        if (existingTask != null)
                        {
                            existingTask.AdoWorkItemId = tkDto.AdoWorkItemId;
                            existingTask.AdoWorkItem = tkDto.AdoWorkItem;
                            existingTask.AdoProjectId = tkDto.AdoProjectId;
                            existingTask.ProjectId = tkDto.ProjectId;
                            existingTask.Status = tkDto.Status;
                            existingTask.SubmittedBy = tkDto.SubmittedBy;
                            existingTask.ApprovedBy = tkDto.ApprovedBy;
                            existingTask.Reason = tkDto.Reason;
                            existingTask.UpdatedAt = DateTime.UtcNow;

                            foreach (var eDto in tkDto.TimesheetEntries)
                            {
                                if (eDto.Id == 0 || eDto.Id == null)
                                {
                                    existingTask.TimesheetEntries.Add(new TimesheetEntry
                                    {
                                        Date = DateTimeHelper.ToUtc(eDto.Date),
                                        HoursLogged = eDto.HoursLogged,
                                        Description = eDto.Description,
                                        IsBillable = eDto.IsBillable,
                                        EntryType = eDto.EntryType,
                                        CreatedAt = DateTime.UtcNow,
                                        UpdatedAt = DateTime.UtcNow
                                    });
                                }
                                else
                                {
                                    var existingEntry = existingTask.TimesheetEntries.FirstOrDefault(x => x.Id == eDto.Id);
                                    if (existingEntry != null)
                                    {
                                        existingEntry.Date = DateTimeHelper.ToUtc(eDto.Date);
                                        existingEntry.HoursLogged = eDto.HoursLogged;
                                        existingEntry.Description = eDto.Description;
                                        existingEntry.IsBillable = eDto.IsBillable;
                                        existingEntry.EntryType = eDto.EntryType;
                                        existingEntry.UpdatedAt = DateTime.UtcNow;
                                    }
                                }
                            }
                        }
                    }
                }



                await _repository.UpdateAsync(entity);
                return MapToDto(entity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "UpdateAsync failed for TimesheetId {Id}", id);
                throw;
            }
        }


        public async Task<TimesheetResponseDto?> UpdateStatusAsync(PatchTimesheetStatusDto dto)
        {
            try
            {
                var entity = await _repository.GetByIdAsync(dto.Id);
                if (entity == null) return null;

                entity.Status = dto.Status;
                entity.Reason = dto.Reason;
                entity.ApprovedBy = dto.ApprovedBy;
                entity.UpdatedAt = DateTime.UtcNow;

                if (dto.Status == TimesheetStatus.Approved)
                {
                    entity.ApprovedAt = DateTime.UtcNow;
                }

                foreach (var taskDto in dto.TimesheetTasks)
                {
                    var taskEntity = entity.TimesheetTasks.FirstOrDefault(t => t.Id == taskDto.Id);
                    if (taskEntity != null)
                    {
                        taskEntity.Status = taskDto.Status;
                        taskEntity.ApprovedBy = taskDto.ApprovedBy;
                        taskEntity.Reason = taskDto.Reason;
                        taskEntity.UpdatedAt = DateTime.UtcNow;

                        if (taskDto.Status == TimesheetStatus.Approved)
                        {
                            taskEntity.ApprovedAt = DateTime.UtcNow;
                        }
                    }
                }

                await _repository.UpdateAsync(entity);
                return MapToDto(entity);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Service UpdateStatusAsync failed for TimesheetId {Id}", dto.Id);
                throw;
            }
        }


        public async Task<bool> SoftDeleteAsync(int id)
        {
             try
             {
                 var timesheet = await _repository.GetByIdAsync(id);
                 if (timesheet == null) return false;

                 timesheet.IsDeleted = true;
                 timesheet.UpdatedAt = DateTime.UtcNow;

                 await _repository.UpdateAsync(timesheet);
                 return true;
             }
             catch (Exception ex)
             {
                 _logger.LogError(ex, "Failed to delete timesheet {Id}", id);
                 throw;
             }
        }

        public async Task<PaginationResponseDto<TimesheetResponseDto>> GetByFiltersAsync(TimesheetFilterDto filter, PaginationRequestDto pagination)
        {
             try
             {
                return await _repository.GetByFiltersAsync(filter, pagination);
            }
             catch (Exception ex)
             {
                 _logger.LogError(ex, "Failed to fetch paged timesheets");
                 throw;
             }
        }

        public async Task<IEnumerable<AttendanceReportDto>> GetAttendanceReportAsync(AttendanceReportFilterDto filter)
        {
            try
            {
                return await _repository.GetAttendanceReportAsync(filter);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Service GetAttendanceReportAsync failed");
                throw;
            }
        }

        private static TimesheetResponseDto MapToDto(Timesheet t)
        {
            if (t == null) return null;

            return new TimesheetResponseDto
            {
                Id = t.Id,
                EmployeeId = t.EmployeeId,
                WeekStartDate = t.WeekStartDate,
                WeekEndDate = t.WeekEndDate,
                Status = t.Status,
                TotalHours = t.TotalHours,
                TimesheetTasks = t.TimesheetTasks
                    .Where(tk => !tk.IsDeleted)
                    .Select(tk => new TimesheetTaskResponseDto
                    {
                        Id = tk.Id,
                        AdoWorkItemId = tk.AdoWorkItemId,
                        AdoWorkItem = tk.AdoWorkItem,
                        AdoProjectId = tk.AdoProjectId,
                        ProjectId = tk.ProjectId,
                        Status = tk.Status,
                        ApprovedBy = tk.ApprovedBy,
                        Reason = tk.Reason,
                        TimesheetEntries = tk.TimesheetEntries
                            .Where(e => !e.IsDeleted)
                            .Select(e => new TimesheetEntryResponseDto
                            {
                                Id = e.Id,
                                Date = e.Date,
                                HoursLogged = e.HoursLogged,
                                Description = e.Description,
                                IsBillable = e.IsBillable,
                                EntryType = e.EntryType
                            }).ToList()
                    }).ToList()
            };
        }

        public static class DateTimeHelper
        {
            public static DateTime ToUtc(DateTime value)
            {
                if (value.Kind == DateTimeKind.Utc)
                    return value;

                if (value.Kind == DateTimeKind.Local)
                    return value.ToUniversalTime();

                // Unspecified → ASSUME it is local business time
                return DateTime.SpecifyKind(value, DateTimeKind.Local).ToUniversalTime();
            }

            public static DateTime? ToUtc(DateTime? value)
            {
                return value.HasValue ? ToUtc(value.Value) : null;
            }
        }
    }
}
