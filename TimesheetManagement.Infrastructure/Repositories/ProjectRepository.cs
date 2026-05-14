using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TimesheetManagement.Application.Interfaces.Repositories;
using TimesheetManagement.Domain.Entities;
using TimesheetManagement.Infrastructure.Persistence;

namespace TimesheetManagement.Infrastructure.Repositories
{
    public class ProjectRepository : IProjectRepository
    {
        private readonly TimesheetDbContext _context;
        private readonly ILogger<ProjectRepository> _logger;

        public ProjectRepository(TimesheetDbContext context, ILogger<ProjectRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<Project> AddAsync(Project project)
        {
            try
            {
                _logger.LogInformation("Adding a new project: {ProjectName}", project.ProjectName);
                project.CreatedAt = DateTime.UtcNow;
                project.UpdatedAt = DateTime.UtcNow;
                await _context.Projects.AddAsync(project);
                await _context.SaveChangesAsync();
                return project;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while adding project.");
                throw;
            }
        }

        public async Task<Project?> GetByIdAsync(int id)
        {
            try
            {
                _logger.LogInformation("Fetching project by id {Id}", id);
                return await _context.Projects.Include(p => p.UserRolePermissions).FirstOrDefaultAsync(p => p.Id == id && !p.IsDeleted);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching project by id {Id}", id);
                throw;
            }
        }

        public async Task<IEnumerable<Project>> GetAllAsync()
        {
            try
            {
                _logger.LogInformation("Fetching all projects.");
                return await _context.Projects.Where(p => !p.IsDeleted).Include(p => p.UserRolePermissions).ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching all projects.");
                throw;
            }
        }

        public async Task UpdateAsync(Project project)
        {
            try
            {
                _logger.LogInformation("Updating project with id {Id}", project.Id);
                project.UpdatedAt = DateTime.UtcNow;
                _context.Projects.Update(project);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while updating project {Id}", project.Id);
                throw;
            }
        }

        public async Task DeleteAsync(int id)
        {
            try
            {
                _logger.LogInformation("Deleting project with id {Id}", id);
                var project = await _context.Projects.FindAsync(id);
                if (project != null)
                {
                    // project.IsDeleted = true; // Soft delete if preferred
                    _context.Projects.Remove(project);
                    await _context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while deleting project {Id}", id);
                throw;
            }
        }

        public async Task<IEnumerable<Project>> BulkUpsertAsync(IEnumerable<Project> projects)
        {
            try
            {
                _logger.LogInformation("Bulk upserting projects.");
                foreach (var project in projects)
                {
                    var existingProject = await _context.Projects.FirstOrDefaultAsync(p => p.ProjectCode == project.ProjectCode);
                    if (existingProject != null)
                    {
                        existingProject.ProjectName = project.ProjectName;
                        existingProject.AdoProjectName = project.AdoProjectName;
                        existingProject.AdoProjectId = project.AdoProjectId;
                        existingProject.ProjectType = project.ProjectType;
                        existingProject.Customer = project.Customer;
                        existingProject.ProjectManager = project.ProjectManager;
                        existingProject.DeliveryManager = project.DeliveryManager;
                        existingProject.DeliveryHead = project.DeliveryHead;
                        existingProject.AccountManager = project.AccountManager;
                        existingProject.Status = project.Status;
                        existingProject.AdoLink = project.AdoLink;
                        existingProject.UpdatedAt = DateTime.UtcNow;
                    }
                    else
                    {
                        project.CreatedAt = DateTime.UtcNow;
                        project.UpdatedAt = DateTime.UtcNow;
                        await _context.Projects.AddAsync(project);
                    }
                }
                await _context.SaveChangesAsync();
                return projects;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while bulk upserting projects.");
                throw;
            }
        }

        public async Task<IEnumerable<Project>> GetProjectsByUserIdAsync(string userId)
        {
            try
            {
                _logger.LogInformation("Fetching projects for user {UserId}", userId);
                return await _context.Projects
                    .Include(p => p.UserRolePermissions)
                    .Where(p => !p.IsDeleted &&
                        (_context.ProjectAllocations.Any(pa => pa.ProjectId == p.Id && pa.EmployeeId == userId) ||
                         p.UserRolePermissions.Any(urp => urp.User == userId) ||
                         p.ProjectManager == userId ||
                         p.DeliveryManager == userId ||
                         p.DeliveryHead == userId ||
                         p.AccountManager == userId))
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching projects for user {UserId}", userId);
                throw;
            }
        }
    }
}
