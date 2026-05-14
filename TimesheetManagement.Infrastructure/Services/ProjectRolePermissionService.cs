using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TimesheetManagement.Application.DTOs;
using TimesheetManagement.Application.Interfaces;
using TimesheetManagement.Domain.Entities;
using TimesheetManagement.Infrastructure.Persistence;

namespace TimesheetManagement.Infrastructure.Services
{
    public class ProjectRolePermissionService : IProjectRolePermissionsService
    {
        private readonly TimesheetDbContext _context;

        public ProjectRolePermissionService(TimesheetDbContext context)
        {
            _context = context;
        }

        public async Task<List<RolePermissionDto>> GetAllAsync()
        {
            var roles = await _context.ProjectRoles.ToListAsync();
            var allPermissions = await _context.ProjectRolePermissions
                .Include(rp => rp.Permission)
                .Where(rp => !rp.IsDeleted)
                .ToListAsync();

            var result = new List<RolePermissionDto>();
            foreach (var role in roles)
            {
                var rolePerms = allPermissions.Where(rp => rp.RoleId == role.Id).ToList();
                if (!rolePerms.Any()) continue; // Only return roles that have permissions or we can return all roles

                result.Add(new RolePermissionDto
                {
                    Id = role.Id, // Using RoleId as ID for simple tracking
                    RoleId = role.Id,
                    RoleName = role.Name,
                    Permissions = rolePerms.Select(rp => new PermissionDto
                    {
                        Id = rp.Permission.Id,
                        Key = rp.Permission.Name,
                        Description = rp.Permission.Description,
                        Module = rp.Permission.Module,
                        Action = rp.Permission.Action
                    }).ToList()
                });
            }

            return result;
        }

        public async Task<RolePermissionDto?> GetByRoleIdAsync(int roleId)
        {
            var role = await _context.ProjectRoles.FindAsync(roleId);
            if (role == null) return null;

            var perms = await _context.ProjectRolePermissions
                .Include(rp => rp.Permission)
                .Where(rp => rp.RoleId == roleId && !rp.IsDeleted)
                .ToListAsync();

            return new RolePermissionDto
            {
                Id = role.Id,
                RoleId = role.Id,
                RoleName = role.Name,
                Permissions = perms.Select(rp => new PermissionDto
                {
                    Id = rp.Permission.Id,
                    Key = rp.Permission.Name,
                    Description = rp.Permission.Description,
                    Module = rp.Permission.Module,
                    Action = rp.Permission.Action
                }).ToList()
            };
        }

        public async Task<RolePermissionDto> SaveAsync(RolePermissionSaveDto dto)
        {
            // Sync Approach: Delete existing for this role and add new
            var existing = await _context.ProjectRolePermissions
                .Where(rp => rp.RoleId == dto.RoleId)
                .ToListAsync();
            
            _context.ProjectRolePermissions.RemoveRange(existing);

            var newPerms = dto.Permissions.Select(p => new ProjectRolePermission
            {
                RoleId = dto.RoleId,
                PermissionId = p.Id,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = "System"
            }).ToList();

            await _context.ProjectRolePermissions.AddRangeAsync(newPerms);
            await _context.SaveChangesAsync();

            return await GetByRoleIdAsync(dto.RoleId) ?? new RolePermissionDto();
        }

        public async Task<bool> DeleteByRoleIdAsync(int roleId)
        {
            var existing = await _context.ProjectRolePermissions
                .Where(rp => rp.RoleId == roleId)
                .ToListAsync();
            
            if (!existing.Any()) return false;

            _context.ProjectRolePermissions.RemoveRange(existing);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteByIdAsync(int id)
        {
            // If id is roleId, delete by roleId
            return await DeleteByRoleIdAsync(id);
        }
    }
}
