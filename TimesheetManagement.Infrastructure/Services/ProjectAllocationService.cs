using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using TimesheetManagement.Application.DTOs;
using TimesheetManagement.Application.Interfaces;
using TimesheetManagement.Application.Interfaces.Repositories;
using TimesheetManagement.Domain.Entities;

namespace TimesheetManagement.Infrastructure.Services
{
    public class ProjectAllocationService : IProjectAllocationService
    {
        private readonly IProjectAllocationRepository _repository;
        private readonly ILogger<ProjectAllocationService> _logger;

        public ProjectAllocationService(IProjectAllocationRepository repository, ILogger<ProjectAllocationService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<ProjectAllocationDto?> GetByIdAsync(int id)
        {
            try
            {
                var allocation = await _repository.GetByIdAsync(id);
                return allocation != null ? MapToDto(allocation) : null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching Project Allocation {Id}", id);
                throw;
            }
        }

        public async Task<PaginationResponseDto<ProjectAllocationDto>> GetPagedAsync(ProjectAllocationFilterRequestDto request)
        {
            try
            {
                var query = await _repository.GetPagedAsync(request);
                var total = await query.CountAsync();

                var items = await query
                    .OrderByDescending(x => x.CreatedAt)
                    .Skip((request.PageNumber - 1) * request.PageSize)
                    .Take(request.PageSize)
                    .ToListAsync();

                var dtos = items.Select(MapToDto).ToList();

                return new PaginationResponseDto<ProjectAllocationDto>
                {
                    TotalItems = total,
                    TotalPages = (int)Math.Ceiling(total / (double)request.PageSize),
                    PageNumber = request.PageNumber,
                    Items = dtos
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to fetch paged project allocations");
                throw;
            }
        }

        public async Task<ProjectAllocationDto> CreateAsync(ProjectAllocationCreateDto dto)
        {
            try
            {
                var allocation = new ProjectAllocation(
                    dto.ProjectId,
                    dto.EmployeeId,
                    dto.Role,
                    dto.FromDate,
                    dto.ToDate,
                    dto.AllocationPercentage
                );

                var created = await _repository.AddAsync(allocation);
                return MapToDto(created);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to create project allocation");
                throw;
            }
        }

        public async Task<ProjectAllocationDto?> UpdateAsync(ProjectAllocationUpdateDto dto)
        {
             try
             {
                 var allocation = await _repository.GetByIdAsync(dto.Id);
                 if (allocation == null) return null;

                 allocation.Update(
                     dto.ProjectId,
                     dto.EmployeeId,
                     dto.Role,
                     dto.FromDate,
                     dto.ToDate,
                     dto.AllocationPercentage,
                     dto.UpdatedBy
                 );

                 await _repository.UpdateAsync(allocation);
                 return MapToDto(allocation);
             }
             catch (Exception ex)
             {
                 _logger.LogError(ex, "Failed to update project allocation");
                 throw;
             }
        }

        public async Task<bool> DeleteAsync(int id, string updatedBy)
        {
             try
             {
                 var allocation = await _repository.GetByIdAsync(id);
                 if (allocation == null) return false;

                 allocation.Deactivate(updatedBy);
                 await _repository.UpdateAsync(allocation);
                 return true;
             }
             catch (Exception ex)
             {
                 _logger.LogError(ex, "Failed to delete project allocation {Id}", id);
                 throw;
             }
        }

        public async Task<IEnumerable<ResourceUtilizationReportDto>> GetResourceUtilizationReportAsync(ResourceUtilizationReportFilterRequestDto filter)
        {
            try
            {
                var allocations = await _repository.GetAllAsync();

                var query = allocations.AsQueryable();

                if (filter.EmployeeIds != null && filter.EmployeeIds.Any())
                {
                    query = query.Where(a => filter.EmployeeIds.Contains(a.EmployeeId));
                }

                if (filter.ProjectId.HasValue)
                {
                    query = query.Where(a => a.ProjectId == filter.ProjectId.Value);
                }

                if (!string.IsNullOrEmpty(filter.Role))
                {
                    query = query.Where(a => a.Role.Equals(filter.Role, StringComparison.OrdinalIgnoreCase));
                }

                if (filter.FromDate.HasValue)
                {
                    query = query.Where(a => a.ToDate >= filter.FromDate.Value);
                }

                if (filter.ToDate.HasValue)
                {
                    query = query.Where(a => a.FromDate <= filter.ToDate.Value);
                }

                var data = query.ToList();

                var report = data.GroupBy(a => a.EmployeeId)
                    .Select(g => {
                        var total = g.Sum(a => a.AllocationPercentage);
                        return new ResourceUtilizationReportDto
                        {
                            EmployeeId = g.Key,
                            EmployeeName = "", // To be filled by frontend
                            Role = g.First().Role,
                            Projects = g.Select(a => new ProjectAllocationDetailDto {
                                ProjectName = a.Project?.ProjectName ?? "Unknown",
                                Allocation = a.AllocationPercentage
                            }).ToList(),
                            TotalAllocation = total,
                            PendingAllocation = total < 100 ? 100 - total : 0,
                            OverAllocation = total > 100 ? total - 100 : 0
                        };
                    });

                return report;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to generate resource utilization report");
                throw;
            }
        }

        private static ProjectAllocationDto MapToDto(ProjectAllocation p)
        {
            return new ProjectAllocationDto
            {
                Id = p.Id,
                ProjectId = p.ProjectId,
                ProjectName = p?.Project?.ProjectName,
                EmployeeId = p.EmployeeId,
                Role = p.Role,
                FromDate = p.FromDate,
                ToDate = p.ToDate,
                AllocationPercentage = p.AllocationPercentage,
                CreatedAt = p.CreatedAt,
                UpdatedAt = p.UpdatedAt
            };
        }
    }
}
