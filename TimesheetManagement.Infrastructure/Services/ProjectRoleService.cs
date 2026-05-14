using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TimesheetManagement.Application.Interfaces;
using TimesheetManagement.Domain.Entities;
using TimesheetManagement.Infrastructure.Persistence;

namespace TimesheetManagement.Infrastructure.Services
{
    public class ProjectRoleService : IProjectRolesService
    {
        private readonly TimesheetDbContext _context;

        public ProjectRoleService(TimesheetDbContext context)
        {
            _context = context;
        }

        public async Task<List<ProjectRole>> GetAllAsync()
        {
            return await _context.ProjectRoles.ToListAsync();
        }

        public async Task<ProjectRole?> GetByIdAsync(int id)
        {
            return await _context.ProjectRoles.FindAsync(id);
        }

        public async Task<ProjectRole> CreateAsync(ProjectRole role)
        {
            role.CreatedAt = DateTime.UtcNow;
            _context.ProjectRoles.Add(role);
            await _context.SaveChangesAsync();
            return role;
        }

        public async Task<ProjectRole?> UpdateAsync(ProjectRole role)
        {
            var existing = await _context.ProjectRoles.FindAsync(role.Id);
            if (existing == null) return null;

            existing.Name = role.Name;
            existing.Description = role.Description;
            existing.CostPerHour = role.CostPerHour;
            existing.IsActive = role.IsActive;
            existing.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var role = await _context.ProjectRoles.FindAsync(id);
            if (role == null) return false;

            _context.ProjectRoles.Remove(role);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
