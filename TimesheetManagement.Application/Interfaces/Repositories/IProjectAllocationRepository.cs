using System.Collections.Generic;
using System.Threading.Tasks;
using TimesheetManagement.Domain.Entities;

namespace TimesheetManagement.Application.Interfaces.Repositories
{
    public interface IProjectAllocationRepository
    {
        Task<ProjectAllocation> AddAsync(ProjectAllocation allocation);
        Task<ProjectAllocation?> GetByIdAsync(int id);
        Task<IEnumerable<ProjectAllocation>> GetAllAsync();
        Task UpdateAsync(ProjectAllocation allocation);
        Task DeleteAsync(int id);
    }
}
