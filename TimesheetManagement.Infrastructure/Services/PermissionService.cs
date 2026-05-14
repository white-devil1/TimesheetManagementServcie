using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TimesheetManagement.Application.DTOs;
using TimesheetManagement.Application.Interfaces;
using TimesheetManagement.Infrastructure.Persistence;

namespace TimesheetManagement.Infrastructure.Services
{
    public class PermissionService : IPermissionService
    {
        private readonly TimesheetDbContext _context;

        public PermissionService(TimesheetDbContext context)
        {
            _context = context;
        }

        public async Task<List<PermissionDto>> GetAllAsync()
        {
            var perms = await _context.Permissions
                .Where(p => !p.IsDeleted)
                .ToListAsync();

            return perms.Select(p => new PermissionDto
            {
                Id = p.Id,
                Key = p.Name,
                Description = p.Description,
                Module = p.Module,
                Action = p.Action
            }).ToList();
        }

        public async Task<PermissionDto?> GetByIdAsync(int id)
        {
            var p = await _context.Permissions.FindAsync(id);
            if (p == null || p.IsDeleted) return null;

            return new PermissionDto
            {
                Id = p.Id,
                Key = p.Name,
                Description = p.Description,
                Module = p.Module,
                Action = p.Action
            };
        }
    }
}
