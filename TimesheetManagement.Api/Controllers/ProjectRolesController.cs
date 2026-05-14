using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using TimesheetManagement.Application.Interfaces;
using TimesheetManagement.Domain.Entities;

namespace TimesheetManagement.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProjectRolesController : ControllerBase
    {
        private readonly IProjectRolesService _service;
        private readonly ILogger<ProjectRolesController> _logger;

        public ProjectRolesController(IProjectRolesService service, ILogger<ProjectRolesController> logger)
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
                _logger.LogError(ex, "Error fetching project roles");
                return StatusCode(500, new { message = "Internal server error fetching project roles." });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var result = await _service.GetByIdAsync(id);
                return result == null ? NotFound() : Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching project role {Id}", id);
                return StatusCode(500, new { message = "Internal server error fetching project role." });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ProjectRole role)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            try
            {
                var result = await _service.CreateAsync(role);
                return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating project role");
                return StatusCode(500, new { message = "Internal server error creating project role." });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] ProjectRole role)
        {
            if (id != role.Id) return BadRequest(new { message = "Id mismatch" });
            if (!ModelState.IsValid) return BadRequest(ModelState);

            try
            {
                var updated = await _service.UpdateAsync(role);
                return updated == null ? NotFound() : Ok(updated);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating project role {Id}", id);
                return StatusCode(500, new { message = "Internal server error updating project role." });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var success = await _service.DeleteAsync(id);
                return success ? Ok() : NotFound();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting project role {Id}", id);
                return StatusCode(500, new { message = "Internal server error deleting project role." });
            }
        }
    }
}
