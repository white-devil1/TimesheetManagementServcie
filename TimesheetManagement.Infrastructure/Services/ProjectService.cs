using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using TimesheetManagement.Application.DTOs;
using TimesheetManagement.Application.Interfaces;
using TimesheetManagement.Application.Interfaces.Repositories;
using TimesheetManagement.Domain.Entities;
using TimesheetManagement.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace TimesheetManagement.Infrastructure.Services
{
    public class ProjectService : IProjectsService
    {
        private readonly IProjectRepository _repository;
        private readonly TimesheetDbContext _context;
        private readonly ILogger<ProjectService> _logger;

        public ProjectService(IProjectRepository repository, TimesheetDbContext context, ILogger<ProjectService> logger)
        {
            _repository = repository;
            _context = context;
            _logger = logger;
        }

        public async Task<ProjectResponseDto> CreateAsync(ProjectCreateDto dto)
        {
            try
            {
                var project = new Project
                {
                    ProjectCode = dto.ProjectCode,
                    ProjectName = dto.ProjectName,
                    AdoProjectName = dto.AdoProjectName,
                    AdoProjectId = dto.AdoProjectId,
                    ProjectType = dto.ProjectType,
                    Customer = dto.Customer,
                    ProjectManager = dto.ProjectManager,
                    DeliveryManager = dto.DeliveryManager,
                    DeliveryHead = dto.DeliveryHead,
                    AccountManager = dto.AccountManager,
                    ProjectBudgetUSD = dto.ProjectBudgetUSD,
                    ProjectApprovedCost = dto.ProjectApprovedCost,
                    ProjectApprovedRevenue = dto.ProjectApprovedRevenue,
                    StartDate = dto.StartDate,
                    EndDate = dto.EndDate,
                    Status = dto.Status,
                    AdoLink = dto.AdoLink
                };

                // add user role permissions if any
                if (dto.UserRolePermissions != null && dto.UserRolePermissions.Any())
                {
                    project.UserRolePermissions = dto.UserRolePermissions
                        .Select(u => new UserRolePermission { Role = u.Role, User = u.User })
                        .ToList();
                }

                var created = await _repository.AddAsync(project);
                return MapToDto(created);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create project");
                throw;
            }
        }

        public async Task<ProjectResponseDto?> UpdateAsync(ProjectUpdateDto dto)
        {
            try
            {
                var project = await _repository.GetByIdAsync(dto.Id);
                if (project == null) return null;

                project.ProjectCode = dto.ProjectCode;
                project.ProjectName = dto.ProjectName;
                project.AdoProjectName = dto.AdoProjectName;
                project.AdoProjectId = dto.AdoProjectId;
                project.ProjectType = dto.ProjectType;
                project.Customer = dto.Customer;
                project.ProjectManager = dto.ProjectManager;
                project.DeliveryManager = dto.DeliveryManager;
                project.DeliveryHead = dto.DeliveryHead;
                project.AccountManager = dto.AccountManager;
                project.ProjectBudgetUSD = dto.ProjectBudgetUSD;
                project.ProjectApprovedCost = dto.ProjectApprovedCost;
                project.ProjectApprovedRevenue = dto.ProjectApprovedRevenue;
                project.StartDate = dto.StartDate;
                project.EndDate = dto.EndDate;
                project.Status = dto.Status;
                project.AdoLink = dto.AdoLink;

                // Replace user-role-permissions: simple strategy - delete existing and add new
                project.UserRolePermissions.Clear();
                if (dto.UserRolePermissions != null && dto.UserRolePermissions.Any())
                {
                    project.UserRolePermissions = dto.UserRolePermissions
                        .Select(u => new UserRolePermission { Role = u.Role, User = u.User, ProjectId = project.Id })
                        .ToList();
                }

                await _repository.UpdateAsync(project);
                return MapToDto(project);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to update project");
                throw;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var project = await _repository.GetByIdAsync(id);
                if (project == null) return false;

                await _repository.DeleteAsync(id);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to delete project");
                throw;
            }
        }

        public async Task<ProjectResponseDto?> GetByIdAsync(int id)
        {
            try
            {
                var project = await _repository.GetByIdAsync(id);
                return project != null ? MapToDto(project) : null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to fetch project by id");
                throw;
            }
        }

        public async Task<List<ProjectResponseDto>> GetByIdsAsync(IEnumerable<int> ids)
        {
            try
            {
                var all = await _repository.GetAllAsync();
                return all.Where(p => ids.Contains(p.Id)).Select(MapToDto).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to fetch projects by ids");
                throw;
            }
        }

        public async Task<List<ProjectResponseDto>> GetByUserIdAsync(string userId)
        {
            try
            {
                var projects = await _repository.GetProjectsByUserIdAsync(userId);
                
                // Get all active allocations for the user
                var allocations = await _context.ProjectAllocations
                    .Where(pa => pa.EmployeeId == userId && pa.IsActive)
                    .ToListAsync();

                // Get all role-permission mappings
                var rolePermissions = await _context.ProjectRolePermissions
                    .Include(rp => rp.Role)
                    .Include(rp => rp.Permission)
                    .Where(rp => !rp.IsDeleted)
                    .ToListAsync();

                // Get global roles for the user (ProjectId = 0)
                var globalRoles = await _context.Set<UserRolePermission>()
                    .Where(urp => urp.User == userId && urp.ProjectId == 0)
                    .ToListAsync();

                var globalPerms = new HashSet<string>();
                foreach (var gr in globalRoles)
                {
                    var perms = rolePermissions
                        .Where(rp => rp.Role.Name.Equals(gr.Role, StringComparison.OrdinalIgnoreCase))
                        .Select(rp => rp.Permission.Name);
                    foreach (var perm in perms) globalPerms.Add(perm);
                }

                var result = new List<ProjectResponseDto>();

                foreach (var p in projects)
                {
                    var dto = MapToDto(p);
                    var userPerms = new HashSet<string>(globalPerms);

                    // 1. Permissions from UserRolePermissions (direct project-linked roles)
                    if (p.UserRolePermissions != null)
                    {
                        foreach (var urp in p.UserRolePermissions.Where(u => u.User == userId))
                        {
                            var perms = rolePermissions
                                .Where(rp => rp.Role.Name.Equals(urp.Role, StringComparison.OrdinalIgnoreCase))
                                .Select(rp => rp.Permission.Name);
                            
                            foreach (var perm in perms) userPerms.Add(perm);
                        }
                    }

                    // 2. Permissions from ProjectAllocations (role-based allocation)
                    var projectAllocations = allocations.Where(a => a.ProjectId == p.Id);
                    foreach (var pa in projectAllocations)
                    {
                        var perms = rolePermissions
                            .Where(rp => rp.Role.Name.Equals(pa.Role, StringComparison.OrdinalIgnoreCase))
                            .Select(rp => rp.Permission.Name);
                        
                        foreach (var perm in perms) userPerms.Add(perm);
                    }

                    // 3. Permissions based on Project Manager fields (implicit roles)
                    var managerRoles = new List<string>();
                    if (p.ProjectManager == userId) managerRoles.Add("Project Manager");
                    if (p.DeliveryManager == userId) managerRoles.Add("Delivery Manager");
                    if (p.DeliveryHead == userId) managerRoles.Add("Delivery Head");
                    if (p.AccountManager == userId) managerRoles.Add("Account Manager");

                    foreach (var roleName in managerRoles)
                    {
                        var perms = rolePermissions
                            .Where(rp => rp.Role.Name.Equals(roleName, StringComparison.OrdinalIgnoreCase))
                            .Select(rp => rp.Permission.Name);
                        foreach (var perm in perms) userPerms.Add(perm);
                    }

                    dto.UserPermissions = userPerms.ToList();
                    result.Add(dto);
                }

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to fetch projects for user {UserId}", userId);
                throw;
            }
        }

        public async Task<List<ProjectResponseDto>> GetByEmailAsync(string email)
        {
             // Mock implementation
             return new List<ProjectResponseDto>();
        }

        public async Task<List<ProjectResponseDto>> GetByAdoIdsAsync(IEnumerable<string> adoIds)
        {
             var all = await _repository.GetAllAsync();
             return all.Where(p => p.AdoProjectId != null && adoIds.Contains(p.AdoProjectId)).Select(MapToDto).ToList();
        }

        public async Task<List<ProjectResponseDto>> BulkUpsertAsync(List<ProjectSyncDto> dtos)
        {
             // Mock implementation
             return new List<ProjectResponseDto>();
        }

        public async Task<PaginationResponseDto<ProjectResponseDto>> GetPagedAsync(PaginationRequestDto request, string? searchTerm)
        {
            try
            {
                var projects = await _repository.GetAllAsync();
                var query = projects.AsQueryable();

                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    var term = searchTerm.Trim().ToLower();
                    query = query.Where(p => 
                        p.ProjectName.ToLower().Contains(term) || 
                        p.ProjectCode.ToLower().Contains(term) ||
                        (p.Customer != null && p.Customer.ToLower().Contains(term))
                    );
                }

                var totalItems = query.Count();
                var paged = query
                    .OrderByDescending(p => p.CreatedAt)
                    .Skip((request.PageNumber - 1) * request.PageSize)
                    .Take(request.PageSize)
                    .ToList();
                
                return new PaginationResponseDto<ProjectResponseDto>
                {
                    Items = paged.Select(MapToDto),
                    TotalItems = totalItems,
                    PageNumber = request.PageNumber,
                    PageSize = request.PageSize,
                    TotalPages = (int)Math.Ceiling((double)totalItems / request.PageSize)
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to fetch paged projects");
                throw;
            }
        }

        private static ProjectResponseDto MapToDto(Project p)
        {
            return new ProjectResponseDto
            {
                Id = p.Id,
                ProjectCode = p.ProjectCode,
                ProjectName = p.ProjectName,
                AdoProjectId = p.AdoProjectId,
                AdoProjectName = p.AdoProjectName,
                ProjectType = p.ProjectType,
                Customer = p.Customer,
                ProjectManager = p.ProjectManager,
                DeliveryManager = p.DeliveryManager,
                DeliveryHead = p.DeliveryHead,
                AccountManager = p.AccountManager,
                ProjectBudgetUSD = p.ProjectBudgetUSD,
                ProjectApprovedCost = p.ProjectApprovedCost,
                ProjectApprovedRevenue = p.ProjectApprovedRevenue,
                StartDate = p.StartDate,
                EndDate = p.EndDate,
                Status = p.Status,
                AdoLink = p.AdoLink,
                IsLinkedToAdo = p.IsLinkedToAdo,
                CreatedAt = p.CreatedAt,
                UpdatedAt = p.UpdatedAt,
                UserRolePermissions = p.UserRolePermissions?.Select(u => new UserRolePermissionDto { Role = u.Role, User = u.User, ProjectId = u.ProjectId, Id = u.Id }).ToList() ?? new List<UserRolePermissionDto>(),
            };
        }
    }
}
