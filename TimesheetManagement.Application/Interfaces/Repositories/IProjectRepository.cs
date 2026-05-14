using System.Collections.Generic;
using System.Threading.Tasks;
using TimesheetManagement.Domain.Entities;

namespace TimesheetManagement.Application.Interfaces.Repositories
{
    public interface IProjectRepository
    {
        Task<Project> AddAsync(Project project);
        Task<Project?> GetByIdAsync(int id);
        Task<IEnumerable<Project>> GetAllAsync();
        Task UpdateAsync(Project project);
        Task DeleteAsync(int id);
        Task<IEnumerable<Project>> BulkUpsertAsync(IEnumerable<Project> projects);
        Task<IEnumerable<Project>> GetProjectsByUserIdAsync(string userId);
    }
}
