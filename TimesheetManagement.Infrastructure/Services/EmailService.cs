using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using TimesheetManagement.Application.Interfaces;
using TimesheetManagement.Domain.Entities;
using TimesheetManagement.Infrastructure.Configuration;
using TimesheetManagement.Infrastructure.Persistence;

namespace TimesheetManagement.Infrastructure.Services
{
    public class EmailService : IEmailService
    {
        private readonly SmtpSettings _smtpSettings;
        private readonly TimesheetDbContext _context;
        private readonly ILogger<EmailService> _logger;

        public EmailService(
            IOptions<SmtpSettings> smtpSettings,
            TimesheetDbContext context,
            ILogger<EmailService> logger)
        {
            _smtpSettings = smtpSettings.Value;
            _context = context;
            _logger = logger;
        }

        public async Task SendEmailAsync(string to, string subject, string body)
        {
            try
            {
                using var client = new SmtpClient(_smtpSettings.SmtpServer, _smtpSettings.SmtpPort)
                {
                    UseDefaultCredentials = _smtpSettings.UseDefaultCredentials,
                    Credentials = new NetworkCredential(_smtpSettings.SmtpUsername, _smtpSettings.SmtpPassword),
                    EnableSsl = _smtpSettings.EnableSsl
                };

                var mailMessage = new MailMessage
                {
                    From = new MailAddress(_smtpSettings.FromAddress),
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true
                };
                mailMessage.To.Add(to);

                await client.SendMailAsync(mailMessage);
                _logger.LogInformation("Email sent successfully to {To}", to);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send email to {To}", to);
                throw;
            }
        }

        public async Task SendTimesheetStatusNotificationAsync(int timesheetId)
        {
            _logger.LogInformation("Preparing notification for timesheet {Id}", timesheetId);

            try
            {
                var timesheet = await _context.Timesheets
                    .Include(t => t.TimesheetTasks)
                        .ThenInclude(tk => tk.TimesheetEntries)
                    .FirstOrDefaultAsync(t => t.Id == timesheetId);

                if (timesheet == null )
                {
                    _logger.LogWarning("Timesheet or Employee not found for notification. ID: {Id}", timesheetId);
                    return;
                }

                // Gather projects for naming
                var projectIds = timesheet.TimesheetTasks
                    .Select(tk => tk.ProjectId)
                    .Where(id => id.HasValue)
                    .Distinct().ToList();

                var projects = await _context.Projects
                    .Where(p => projectIds.Contains(p.Id))
                    .ToDictionaryAsync(p => (int?)p.Id, p => p.ProjectName);

                var status = timesheet.Status.ToString();
                var weekStart = timesheet.WeekStartDate.ToString("yyyy-MM-dd");
                var weekEnd = timesheet.WeekEndDate.ToString("yyyy-MM-dd");

                var body = new StringBuilder();
                body.Append($"<div style='font-family: Arial, sans-serif; color: #333;'>");
                body.Append($"<h2 style='color: #2c3e50;'>Timesheet Status Update: {status}</h2>");
                body.Append($"<p><strong>Status:</strong> <span style='padding: 3px 8px; border-radius: 4px; background-color: #f8f9fa; font-weight: bold;'>{status}</span></p>");
                body.Append($"<p><strong>Week:</strong> {weekStart} to {weekEnd}</p>");
                
                body.Append("<table border='1' cellpadding='8' style='border-collapse: collapse; width: 100%; margin-top: 20px;'>");
                body.Append("<thead style='background-color: #f2f2f2;'>");
                body.Append("<tr><th>Project</th><th>Task</th><th>Mon</th><th>Tue</th><th>Wed</th><th>Thu</th><th>Fri</th><th>Sat</th><th>Sun</th><th style='background-color: #e9ecef;'>Total</th></tr>");
                body.Append("</thead>");
                body.Append("<tbody>");

                foreach (var task in timesheet.TimesheetTasks.Where(tk => !tk.IsDeleted))
                {
                    var taskName = task.AdoWorkItem ?? "N/A";
                    var projectName = (task.ProjectId.HasValue && projects.ContainsKey(task.ProjectId)) 
                        ? projects[task.ProjectId] 
                        : "N/A";

                    body.Append("<tr>");
                    body.Append($"<td>{projectName}</td>");
                    body.Append($"<td style='font-size: 0.9em;'>{taskName}</td>");

                    decimal rowTotal = 0;
                    for (int i = 0; i < 7; i++)
                    {
                        var date = timesheet.WeekStartDate.AddDays(i).Date;
                        var hours = task.TimesheetEntries
                            .Where(e => !e.IsDeleted && e.Date.Date == date)
                            .Sum(e => e.HoursLogged);
                        body.Append($"<td style='text-align: center;'>{(hours > 0 ? hours.ToString("N2") : "-")}</td>");
                        rowTotal += hours;
                    }

                    body.Append($"<td style='text-align: center; font-weight: bold; background-color: #f8f9fa;'>{rowTotal:N2}</td>");
                    body.Append("</tr>");
                }

                body.Append("</tbody></table>");
                body.Append($"<p style='margin-top: 15px; font-size: 1.1em;'><strong>Total Week Hours:</strong> <span style='color: #2c3e50;'>{timesheet.TotalHours:N2}</span></p>");
                
                if (!string.IsNullOrEmpty(timesheet.Reason))
                {
                    body.Append($"<div style='margin-top: 20px; padding: 15px; background-color: #fff3cd; border: 1px solid #ffeeba; border-radius: 4px;'>");
                    body.Append($"<strong>Reason:</strong><br/>{timesheet.Reason}");
                    body.Append("</div>");
                }

                body.Append("<br/><hr style='border: 0; border-top: 1px solid #eee;'/><p style='color: #777; font-size: 0.9em;'>Regards,<br/>Timesheet Team</p>");
                body.Append("</div>");

              
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending timesheet status notification for ID: {Id}", timesheetId);
            }
        }

        public async Task SendMissingTimesheetNotificationsAsync()
        {
            _logger.LogInformation("Starting SendMissingTimesheetNotificationsAsync");

            //try
            //{
            //    // Logic to identify missing timesheets for the previous week
            //    var today = DateTime.Today;
            //    int daysSinceMonday = ((int)today.DayOfWeek - (int)DayOfWeek.Monday + 7) % 7;
            //    var currentWeekStart = today.AddDays(-daysSinceMonday);
            //    var previousWeekStart = currentWeekStart.AddDays(-7);
            //    var previousWeekEnd = previousWeekStart.AddDays(6);

            //    _logger.LogInformation("Checking for missing timesheets for the week: {Start} to {End}", 
            //        previousWeekStart.ToShortDateString(), previousWeekEnd.ToShortDateString());

            //    // Get all active employees
            //    //var employees = await _context.Employees
            //    //    .Where(e => e.IsActive)
            //    //    .ToListAsync();

            //    // Get employee IDs who have already submitted or had their timesheet approved for the previous week
            //    var submittedEmployeeIds = await _context.Timesheets
            //        .Where(t => t.WeekStartDate.Date == previousWeekStart.Date && 
            //                    (t.Status == TimesheetStatus.Submitted || t.Status == TimesheetStatus.Approved) &&
            //                    !t.IsDeleted)
            //        .Select(t => t.EmployeeId)
            //        .Distinct()
            //        .ToListAsync();

            //    //var missingEmployees = employees
            //    //    .Where(e => !submittedEmployeeIds.Contains(e.Id))
            //    //    .ToList();


            //    foreach (var employee in missingEmployees)
            //    {
            //        var subject = $"Action Required: Missing Timesheet for Week {previousWeekStart:yyyy-MM-dd}";
            //        var body = new StringBuilder();
            //        body.Append("<div style='font-family: Arial, sans-serif; color: #333;'>");
            //        body.Append($"<h2 style='color: #d9534f;'>Timesheet Submission Reminder</h2>");
            //        body.Append($"<p>Hello <strong>{employee.DisplayName}</strong>,</p>");
            //        body.Append($"<p>Our records indicate that you have not yet submitted your timesheet for the week of <strong>{previousWeekStart:MMMM dd, yyyy}</strong> to <strong>{previousWeekEnd:MMMM dd, yyyy}</strong>.</p>");
            //        body.Append("<p>Please log in to the workforce portal and submit your hours to ensure accurate record-keeping and timely processing.</p>");
            //        body.Append("<br/><hr style='border: 0; border-top: 1px solid #eee;'/><p style='color: #777; font-size: 0.9em;'>Regards,<br/>NIRA Workforce Management Team</p>");
            //        body.Append("</div>");

            //        await SendEmailAsync(employee.Email, subject, body.ToString());
            //        _logger.LogInformation("Sent missing timesheet notification to {Email}", employee.Email);
            //    }
            //}
            //catch (Exception ex)
            //{
            //    _logger.LogError(ex, "Error occurred in SendMissingTimesheetNotificationsAsync");
            //}
        }
    }
}
