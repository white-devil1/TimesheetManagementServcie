using System.Threading.Tasks;

namespace TimesheetManagement.Application.Interfaces
{
    public interface IEmailService
    {
        Task SendEmailAsync(string to, string subject, string body);
        Task SendTimesheetStatusNotificationAsync(int timesheetId);
        Task SendMissingTimesheetNotificationsAsync();
    }
}
