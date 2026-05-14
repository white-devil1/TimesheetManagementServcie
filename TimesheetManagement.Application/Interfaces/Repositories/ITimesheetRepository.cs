using System.Collections.Generic;
using System.Threading.Tasks;
using TimesheetManagement.Application.DTOs;
using TimesheetManagement.Domain.Entities;

namespace TimesheetManagement.Application.Interfaces.Repositories
{
    public interface ITimesheetRepository
    {
        Task<Timesheet> AddAsync(Timesheet timesheet);
        Task<Timesheet?> GetByIdAsync(int id);
        Task<IEnumerable<Timesheet>> GetAllAsync();
        Task UpdateAsync(Timesheet timesheet);
        Task DeleteAsync(int id);
        Task<PaginationResponseDto<TimesheetResponseDto>> GetByFiltersAsync(
               TimesheetFilterDto filter, PaginationRequestDto pagination);
        Task<IEnumerable<AttendanceReportDto>> GetAttendanceReportAsync(AttendanceReportFilterDto filter);
    }
}
