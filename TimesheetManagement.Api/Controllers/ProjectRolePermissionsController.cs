using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using TimesheetManagement.Application.DTOs;
using TimesheetManagement.Application.Interfaces;

namespace TimesheetManagement.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProjectRolePermissionsController : ControllerBase
    {
        private readonly IProjectRolePermissionsService _service;
        private readonly ILogger<ProjectRolePermissionsController> _logger;

        public ProjectRolePermissionsController(IProjectRolePermissionsService service, ILogger<ProjectRolePermissionsController> logger)
        {
            _service = service;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var result = await _service.GetAllAsync();
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching role permissions");
                return StatusCode(500, new { message = "Internal server error fetching role permissions." });
            }
        }

        [HttpGet("{roleId:int}")]
        public async Task<IActionResult> GetByRoleId(int roleId)
        {
            try
            {
                var result = await _service.GetByRoleIdAsync(roleId);
                return result == null ? NotFound() : Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching permissions for role {RoleId}", roleId);
                return StatusCode(500, new { message = "Internal server error fetching permissions for role." });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] RolePermissionSaveDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            try
            {
                var result = await _service.SaveAsync(dto);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving role permissions");
                return StatusCode(500, new { message = "Internal server error saving role permissions." });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] RolePermissionSaveDto dto)
        {
            // For role permissions, update is same as save (sync)
            return await Create(dto);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var success = await _service.DeleteByIdAsync(id);
                return success ? Ok() : NotFound();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting role permissions {Id}", id);
                return StatusCode(500, new { message = "Internal server error deleting role permissions." });
            }
        }
    }
}
