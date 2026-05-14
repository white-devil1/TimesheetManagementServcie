using System.Collections.Generic;
using System.Threading.Tasks;
using TimesheetManagement.Application.DTOs;

namespace TimesheetManagement.Application.Interfaces
{
    public interface IProjectsService
    {
        Task<ProjectResponseDto> CreateAsync(ProjectCreateDto dto);
        Task<ProjectResponseDto?> UpdateAsync(ProjectUpdateDto dto);
        Task<bool> DeleteAsync(int id);
        Task<ProjectResponseDto?> GetByIdAsync(int id);
        Task<List<ProjectResponseDto>> GetByIdsAsync(IEnumerable<int> ids);
        Task<List<ProjectResponseDto>> GetByUserIdAsync(string userId);
        Task<List<ProjectResponseDto>> GetByEmailAsync(string email);
        Task<List<ProjectResponseDto>> GetByAdoIdsAsync(IEnumerable<string> adoIds);
        Task<List<ProjectResponseDto>> BulkUpsertAsync(List<ProjectSyncDto> dtos);
        Task<PaginationResponseDto<ProjectResponseDto>> GetPagedAsync(PaginationRequestDto request, string? searchTerm);
    }
}
