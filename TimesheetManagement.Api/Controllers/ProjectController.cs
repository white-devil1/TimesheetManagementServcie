using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using TimesheetManagement.Application.DTOs;
using TimesheetManagement.Application.Interfaces;

namespace TimesheetManagement.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    // [Authorize] - Uncomment after implementing authentication scheme
    public class ProjectController : ControllerBase
    {
        private readonly IProjectsService _service;
        private readonly ILogger<ProjectController> _logger;

        public ProjectController(IProjectsService service, ILogger<ProjectController> logger)
        {
            _service = service;
            _logger = logger;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ProjectCreateDto dto)
        {
            if (!ModelState.IsValid)
            {
                _logger.LogError("Create: invalid model state {@ModelState}", ModelState);
                return BadRequest(ModelState);
            }

            try
            {
                var result = await _service.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating project");
                return StatusCode(500, new { message = "Internal server error creating project." });
            }
        }

        [HttpPost("AzureSync")]
        public async Task<IActionResult> BulkUpsert([FromBody] List<ProjectSyncDto> dtos)
        {
            if (!ModelState.IsValid)
            {
                _logger.LogError("BulkUpsert: invalid model state {@ModelState}", ModelState);
                return BadRequest(ModelState);
            }

            try
            {
                var results = await _service.BulkUpsertAsync(dtos);
                return Ok(results);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing bulk upsert projects");
                return StatusCode(500, new { message = "Internal server error processing bulk projects." });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] ProjectUpdateDto dto)
        {
            if (!ModelState.IsValid)
            {
                _logger.LogError("Update: invalid model {@ModelState}", ModelState);
                return BadRequest(ModelState);
            }

            if (id != dto.Id)
            {
                _logger.LogError("Update: id mismatch url={UrlId} body={BodyId}", id, dto.Id);
                return BadRequest(new { message = "Id in URL and body do not match" });
            }

            try
            {
                var updated = await _service.UpdateAsync(dto);
                if (updated == null) return NotFound(new { message = "Project not found." });
                return Ok(updated);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating project {Id}", id);
                return StatusCode(500, new { message = "Internal server error updating project." });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var result = await _service.GetByIdAsync(id);
                return result == null ? NotFound(new { message = "Project not found." }) : Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching project {Id}", id);
                return StatusCode(500, new { message = "Internal server error fetching project." });
            }
        }

        [HttpGet("paged")]
        [AllowAnonymous]
        public async Task<IActionResult> GetPaged([FromQuery] PaginationRequestDto request, string? searchTerm)
        {
            if (!ModelState.IsValid)
            {
                _logger.LogError("invalid model {@ModelState}", ModelState);
                return BadRequest(ModelState);
            }

            try
            {
                var result = await _service.GetPagedAsync(request, searchTerm);
                if (result == null) return NotFound(new { message = "Projects not found." });
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching paged projects");
                return StatusCode(500, new { message = "Internal server error fetching projects." });
            }
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetByUserId(string userId)
        {
            try
            {
                var result = await _service.GetByUserIdAsync(userId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching projects for user {UserId}", userId);
                return StatusCode(500, new { message = "Internal server error fetching projects for user." });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var deleted = await _service.DeleteAsync(id);
                return deleted ? Ok(new { message = "Project deleted successfully." }) : NotFound(new { message = "Project not found." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting project {Id}", id);
                return StatusCode(500, new { message = "Internal server error deleting project." });
            }
        }
    }
}
