using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using TimesheetManagement.Application.DTOs;
using TimesheetManagement.Application.Interfaces;

namespace TimesheetManagement.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    // [Authorize]

    public class TimesheetController : ControllerBase
    {
        private readonly ITimesheetService _service;
        private readonly IEmailService _emailService;
        private readonly ILogger<TimesheetController> _logger;

        public TimesheetController(
            ITimesheetService service,
            IEmailService emailService,
            ILogger<TimesheetController> logger)
        {
            _service = service;
            _emailService = emailService;
            _logger = logger;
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
                _logger.LogError(ex, "Controller GetById failed");
                return StatusCode(500, "Internal Server Error");
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateTimesheetDto dto)
        {
            try
            {
                var result = await _service.CreateAsync(dto);
                
                // Trigger Email Notification
                if (result != null)
                {
                    _ = Task.Run(() => _emailService.SendTimesheetStatusNotificationAsync(result.Id));
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Controller Create failed");
                return StatusCode(500, "Internal Server Error");
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateTimesheetDto dto)
        {
            try
            {
                var result = await _service.UpdateAsync(id, dto);
                
                // Trigger Email Notification
                if (result != null)
                {
                    _ = Task.Run(() => _emailService.SendTimesheetStatusNotificationAsync(result.Id));
                }

                return result == null ? NotFound() : Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Controller Update failed");
                return StatusCode(500, "Internal Server Error");
            }
        }

        [HttpPatch("status")]
        public async Task<IActionResult> UpdateStatus([FromBody] PatchTimesheetStatusDto dto)
        {
            try
            {
                var result = await _service.UpdateStatusAsync(dto);

                // Trigger Email Notification
                if (result != null)
                {
                    _ = Task.Run(() => _emailService.SendTimesheetStatusNotificationAsync(result.Id));
                }

                return result == null ? NotFound() : Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Controller UpdateStatus failed");
                return StatusCode(500, "Internal Server Error");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> SoftDelete(int id)
        {
            try
            {
                var success = await _service.SoftDeleteAsync(id);
                return success ? Ok() : NotFound();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Controller SoftDelete failed");
                return StatusCode(500, "Internal Server Error");
            }
        }

        [HttpGet("filter")]
        public async Task<IActionResult> GetByFilters([FromQuery] TimesheetFilterDto filter, [FromQuery] PaginationRequestDto pagination)
        {
            try
            {
                var result = await _service.GetByFiltersAsync(filter, pagination);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Controller GetByFilters failed");
                return StatusCode(500, "Internal Server Error");
            }
        }

        [HttpGet("attendance-report")]
        public async Task<IActionResult> GetAttendanceReport([FromQuery] AttendanceReportFilterDto filter)
        {
            try
            {
                var result = await _service.GetAttendanceReportAsync(filter);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Controller GetAttendanceReport failed");
                return StatusCode(500, "Internal Server Error");
            }
        }
    }
}
