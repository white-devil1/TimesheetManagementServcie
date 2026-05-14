using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TimesheetManagement.Application.DTOs;
using TimesheetManagement.Application.Interfaces.Repositories;
using TimesheetManagement.Domain.Entities;
using TimesheetManagement.Infrastructure.Persistence;

namespace TimesheetManagement.Infrastructure.Repositories
{
    public class TimesheetRepository : ITimesheetRepository
    {
        private readonly TimesheetDbContext _context;
        private readonly ILogger<TimesheetRepository> _logger;

        public TimesheetRepository(TimesheetDbContext context, ILogger<TimesheetRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<Timesheet> AddAsync(Timesheet timesheet)
        {
            try
            {
                _logger.LogInformation("Adding a new timesheet for Employee ID: {EmployeeId}", timesheet.EmployeeId);
                await _context.Timesheets.AddAsync(timesheet);
                await _context.SaveChangesAsync();
                return timesheet;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while adding timesheet.");
                throw;
            }
        }

        public async Task<Timesheet?> GetByIdAsync(int id)
        {
            try
            {
                _logger.LogInformation("Fetching timesheet by id {Id}", id);
                return await _context.Timesheets
                    .Include(t => t.TimesheetTasks)
                        .ThenInclude(tk => tk.TimesheetEntries)
                    .FirstOrDefaultAsync(t => t.Id == id && !t.IsDeleted);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching timesheet by id {Id}", id);
                throw;
            }
        }

        public async Task<IEnumerable<Timesheet>> GetAllAsync()
        {
            try
            {
                _logger.LogInformation("Fetching all timesheets.");
                return await _context.Timesheets
                    .Where(t => !t.IsDeleted)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching all timesheets.");
                throw;
            }
        }

        public async Task UpdateAsync(Timesheet timesheet)
        {
            try
            {
                _logger.LogInformation("Updating timesheet with id {Id}", timesheet.Id);
                timesheet.UpdatedAt = DateTime.UtcNow;
                _context.Timesheets.Update(timesheet);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while updating timesheet {Id}", timesheet.Id);
                throw;
            }
        }

        public async Task DeleteAsync(int id)
        {
            try
            {
                _logger.LogInformation("Deleting timesheet with id {Id}", id);
                var timesheet = await _context.Timesheets.FindAsync(id);
                if (timesheet != null)
                {
                    timesheet.IsDeleted = true;
                    timesheet.UpdatedAt = DateTime.UtcNow;
                    await _context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while deleting timesheet {Id}", id);
                throw;
            }
        }

        public async Task<PaginationResponseDto<TimesheetResponseDto>> GetByFiltersAsync(
           TimesheetFilterDto filter,
           PaginationRequestDto pagination)
        {
            try
            {
                var query = _context.Timesheets
                    .Include(t => t.TimesheetTasks)
                        .ThenInclude(tk => tk.TimesheetEntries)
                    .Where(t => !t.IsDeleted)
                    .AsQueryable();

                if (!string.IsNullOrEmpty(filter.EmployeeId))
                    query = query.Where(t => t.EmployeeId == filter.EmployeeId);

                if (filter.EmployeeIds != null && filter.EmployeeIds.Length > 0)
                    query = query.Where(t => filter.EmployeeIds.Contains(t.EmployeeId));

                if (filter.Status.HasValue)
                    query = query.Where(t => t.Status == filter.Status);

                if (filter.WeekStartDate.HasValue)
                    query = query.Where(t => t.WeekEndDate >= filter.WeekStartDate.Value);

                if (filter.WeekEndDate.HasValue)
                    query = query.Where(t => t.WeekStartDate <= filter.WeekEndDate.Value);

                if (filter.IsBillable.HasValue)
                    query = query.Where(t =>
                        t.TimesheetTasks.Any(tk => tk.TimesheetEntries.Any(e => e.IsBillable == filter.IsBillable)));

                if (filter.ProjectId.HasValue)
                    query = query.Where(t =>
                        t.TimesheetTasks.Any(tk => tk.ProjectId == filter.ProjectId));

                if (filter.AdoWorkItemId.HasValue)
                    query = query.Where(t =>
                        t.TimesheetTasks.Any(tk => tk.AdoWorkItemId == filter.AdoWorkItemId));

                var total = await query.CountAsync();

                var items = await query
                    .Skip((pagination.PageNumber - 1) * pagination.PageSize)
                    .Take(pagination.PageSize)
                    .ToListAsync();
                var mappedItems = items.Select(t => MapToDto(t)).ToList();
                return new PaginationResponseDto<TimesheetResponseDto>
                {
                    Items = mappedItems,
                    TotalItems = total,
                    PageNumber = pagination.PageNumber,
                    PageSize = pagination.PageSize,
                    TotalPages = (int)Math.Ceiling(total / (double)pagination.PageSize)
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Repository GetByFiltersAsync failed");
                throw;
            }
        }

        private static TimesheetResponseDto MapToDto(Timesheet t)
        {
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
                        ApprovedBy = tk.ApprovedBy,
                        Status = tk.Status,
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
        public async Task<IEnumerable<AttendanceReportDto>> GetAttendanceReportAsync(AttendanceReportFilterDto filter)
        {
            try
            {
                var query = from entry in _context.TimesheetEntries
                            join task in _context.TimesheetTasks on entry.TimesheetTaskId equals task.Id
                            join ts in _context.Timesheets on task.TimesheetId equals ts.Id
                            join project in _context.Projects on task.ProjectId equals project.Id
                            where !entry.IsDeleted && !task.IsDeleted && !ts.IsDeleted
                                  && entry.Date >= filter.FromDate && entry.Date <= filter.ToDate
                            select new { entry, task, ts, project };

                if (!string.IsNullOrEmpty(filter.EmployeeId))
                    query = query.Where(q => q.ts.EmployeeId == filter.EmployeeId);

                if (filter.EmployeeIds != null && filter.EmployeeIds.Length > 0)
                    query = query.Where(q => filter.EmployeeIds.Contains(q.ts.EmployeeId));

                if (filter.ProjectId.HasValue)
                    query = query.Where(q => q.task.ProjectId == filter.ProjectId);

                if (filter.Status.HasValue)
                    query = query.Where(q => q.ts.Status == filter.Status);

                var aggregatedResults = await query
                    .GroupBy(q => new { q.ts.EmployeeId, q.project.Id, q.project.ProjectName, q.ts.Status })
                    .Select(g => new AttendanceReportDto
                    {
                        EmployeeId = g.Key.EmployeeId,
                        ProjectId = g.Key.Id,
                        ProjectName = g.Key.ProjectName,
                        WorkingHours = g.Sum(x => x.entry.HoursLogged),
                        Status = g.Key.Status
                    })
                    .ToListAsync();

                return aggregatedResults;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Repository GetAttendanceReportAsync failed");
                throw;
            }
        }
    }
}
