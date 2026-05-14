using System.Collections.Generic;
using System.Threading.Tasks;
using TimesheetManagement.Application.DTOs;

namespace TimesheetManagement.Application.Interfaces
{
    public interface IProjectRolePermissionsService
    {
        Task<List<RolePermissionDto>> GetAllAsync();
        Task<RolePermissionDto?> GetByRoleIdAsync(int roleId);
        Task<RolePermissionDto> SaveAsync(RolePermissionSaveDto dto);
        Task<bool> DeleteByRoleIdAsync(int roleId);
        Task<bool> DeleteByIdAsync(int id);
    }
}
