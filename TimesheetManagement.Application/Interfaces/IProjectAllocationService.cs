using System.Threading.Tasks;
using TimesheetManagement.Application.DTOs;

namespace TimesheetManagement.Application.Interfaces
{
    public interface IProjectAllocationService
    {
        Task<ProjectAllocationDto?> GetByIdAsync(int id);
        Task<PaginationResponseDto<ProjectAllocationDto>> GetPagedAsync(ProjectAllocationFilterRequestDto request);
        Task<ProjectAllocationDto> CreateAsync(ProjectAllocationCreateDto dto);
        Task<ProjectAllocationDto?> UpdateAsync(ProjectAllocationUpdateDto dto);
        Task<bool> DeleteAsync(int id, string updatedBy);
        Task<IEnumerable<ResourceUtilizationReportDto>> GetResourceUtilizationReportAsync(ResourceUtilizationReportFilterRequestDto filter);
    }
}
