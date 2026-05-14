using System.Collections.Generic;
using System.Threading.Tasks;
using TimesheetManagement.Application.DTOs;

namespace TimesheetManagement.Application.Interfaces
{
    public interface IPermissionService
    {
        Task<List<PermissionDto>> GetAllAsync();
        Task<PermissionDto?> GetByIdAsync(int id);
    }
}
