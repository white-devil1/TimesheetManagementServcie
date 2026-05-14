using System.Collections.Generic;
using System.Threading.Tasks;
using TimesheetManagement.Domain.Entities;

namespace TimesheetManagement.Application.Interfaces
{
    public interface IProjectRolesService
    {
        Task<List<ProjectRole>> GetAllAsync();
        Task<ProjectRole?> GetByIdAsync(int id);
        Task<ProjectRole> CreateAsync(ProjectRole role);
        Task<ProjectRole?> UpdateAsync(ProjectRole role);
        Task<bool> DeleteAsync(int id);
    }
}
