using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using TimesheetManagement.Application.DTOs;
using TimesheetManagement.Application.Interfaces;

namespace TimesheetManagement.Api.Controllers
{
    [ApiController]
    [Route("api/project-allocations")]
    // [Authorize]
    public class ProjectAllocationController : ControllerBase
    {
        private readonly IProjectAllocationService _service;
        private readonly ILogger<ProjectAllocationController> _logger;

        public ProjectAllocationController(IProjectAllocationService service, ILogger<ProjectAllocationController> logger)
        {
            _service = service;
            _logger = logger;
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var result = await _service.GetByIdAsync(id);
                if (result == null)
                {
                    _logger.LogWarning("Project allocation with id {Id} not found", id);
                    return NotFound(new { message = $"Project allocation with id {id} not found." });
                }
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching project allocation with id {Id}", id);
                return StatusCode(500, new { message = "Internal server error occurred while fetching project allocation." });
            }
        }

        [HttpGet("paged")]
        public async Task<IActionResult> GetPaged([FromQuery] ProjectAllocationFilterRequestDto request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var result = await _service.GetPagedAsync(request);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching paged project allocations");
                return StatusCode(500, new { message = "Internal server error occurred while fetching project allocations." });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ProjectAllocationCreateDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var result = await _service.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Validation error occurred while creating project allocation");
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while creating project allocation");
                return StatusCode(500, new { message = "Internal server error occurred while creating project allocation." });
            }
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] ProjectAllocationUpdateDto dto)
        {
            if (id != dto.Id)
            {
                return BadRequest(new { message = "Id mismatch between URL and body." });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var result = await _service.UpdateAsync(dto);
                if (result == null)
                {
                    return NotFound(new { message = $"Project allocation with id {id} not found." });
                }
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Validation error occurred while updating project allocation with id {Id}", id);
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while updating project allocation with id {Id}", id);
                return StatusCode(500, new { message = "Internal server error occurred while updating project allocation." });
            }
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id, [FromQuery] string updatedBy = "System")
        {
            try
            {
                var deleted = await _service.DeleteAsync(id, updatedBy);
                if (!deleted)
                {
                    return NotFound(new { message = $"Project allocation with id {id} not found." });
                }
                return Ok(new { message = "Project allocation deleted successfully." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while deleting project allocation with id {Id}", id);
                return StatusCode(500, new { message = "Internal server error occurred while deleting project allocation." });
            }
        }
        [HttpGet("resource-utilization-report")]
        public async Task<IActionResult> GetResourceUtilizationReport([FromQuery] ResourceUtilizationReportFilterRequestDto filter)
        {
            try
            {
                var result = await _service.GetResourceUtilizationReportAsync(filter);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching resource utilization report");
                return StatusCode(500, new { message = "Internal server error occurred while fetching resource utilization report." });
            }
        }
    }
}
