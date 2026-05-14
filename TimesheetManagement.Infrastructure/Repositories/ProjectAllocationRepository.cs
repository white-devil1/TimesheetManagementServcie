using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TimesheetManagement.Application.DTOs;
using TimesheetManagement.Application.Interfaces.Repositories;
using TimesheetManagement.Domain.Entities;
using TimesheetManagement.Infrastructure.Persistence;

namespace TimesheetManagement.Infrastructure.Repositories
{
    public class ProjectAllocationRepository : IProjectAllocationRepository
    {
        private readonly TimesheetDbContext _context;
        private readonly ILogger<ProjectAllocationRepository> _logger;

        public ProjectAllocationRepository(TimesheetDbContext context, ILogger<ProjectAllocationRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<ProjectAllocation> AddAsync(ProjectAllocation allocation)
        {
            try
            {
                _logger.LogInformation("Adding a new project allocation for Employee ID: {EmployeeId}", allocation.EmployeeId);
                await _context.ProjectAllocations.AddAsync(allocation);
                await _context.SaveChangesAsync();
                return allocation;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while adding project allocation.");
                throw;
            }
        }

        public async Task<ProjectAllocation?> GetByIdAsync(int id)
        {
            try
            {
                _logger.LogInformation("Fetching project allocation by id {Id}", id);
                return await _context.ProjectAllocations.Where(pa => pa.IsActive)
                    .Include(pa => pa.Project)
                    .FirstOrDefaultAsync(pa => pa.Id == id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching project allocation by id {Id}", id);
                throw;
            }
        }

        public async Task<IEnumerable<ProjectAllocation>> GetAllAsync()
        {
            try
            {
                _logger.LogInformation("Fetching all project allocations.");
                return await _context.ProjectAllocations.Where(pa => pa.IsActive)
                    .Include(pa => pa.Project)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while fetching all project allocations.");
                throw;
            }
        }
        public Task<IQueryable<ProjectAllocation>> GetPagedAsync(ProjectAllocationFilterRequestDto filter)
        {
            try
            {
                var query = _context.Set<ProjectAllocation>()
                    .Include(x => x.Project)
                    .Where(x => x.IsActive)
                    .AsQueryable();

                if (filter.ProjectId.HasValue)
                    query = query.Where(x => x.ProjectId == filter.ProjectId);


                if (filter.EmployeeIds != null && filter.EmployeeIds.Length > 0)
                    query = query.Where(x => filter.EmployeeIds.Contains(x.EmployeeId));

                if (filter.FromDate.HasValue)
                    query = query.Where(x => (x.ToDate >= filter.FromDate));

                if (filter.ToDate.HasValue)
                    query = query.Where(x => x.FromDate <= filter.ToDate);

                if (!string.IsNullOrWhiteSpace(filter.Search))
                {
                    var searchTerm = filter.Search.ToUpper();
                    query = query.Where(x =>
                        x.Project.ProjectName.ToUpper().Contains(searchTerm));
                }

                return Task.FromResult(query);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error building paged query for project allocations");
                throw;
            }
        }
        public async Task UpdateAsync(ProjectAllocation allocation)
        {
            try
            {
                _logger.LogInformation("Updating project allocation with id {Id}", allocation.Id);
                _context.ProjectAllocations.Update(allocation);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while updating project allocation {Id}", allocation.Id);
                throw;
            }
        }

        public async Task DeleteAsync(int id)
        {
            try
            {
                _logger.LogInformation("Deleting project allocation with id {Id}", id);
                var allocation = await _context.ProjectAllocations.FindAsync(id);
                if (allocation != null)
                {
                    _context.ProjectAllocations.Remove(allocation);
                    await _context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while deleting project allocation {Id}", id);
                throw;
            }
        }
    }
}
