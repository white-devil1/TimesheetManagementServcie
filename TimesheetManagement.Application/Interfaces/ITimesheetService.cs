using System.Threading.Tasks;
using TimesheetManagement.Application.DTOs;

namespace TimesheetManagement.Application.Interfaces
{
    public interface ITimesheetService
    {
        Task<TimesheetResponseDto?> GetByIdAsync(int id);
        Task<TimesheetResponseDto> CreateAsync(CreateTimesheetDto dto);
        Task<TimesheetResponseDto?> UpdateAsync(int id, UpdateTimesheetDto dto);
        Task<TimesheetResponseDto?> UpdateStatusAsync(PatchTimesheetStatusDto dto);
        Task<bool> SoftDeleteAsync(int id);
        Task<PaginationResponseDto<TimesheetResponseDto>> GetByFiltersAsync(
            TimesheetFilterDto filter, PaginationRequestDto pagination);
        Task<IEnumerable<AttendanceReportDto>> GetAttendanceReportAsync(AttendanceReportFilterDto filter);
    }
}
