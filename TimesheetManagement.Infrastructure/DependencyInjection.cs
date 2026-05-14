using Microsoft.Extensions.DependencyInjection;
using TimesheetManagement.Application.Interfaces;
using TimesheetManagement.Infrastructure.Repositories;
using TimesheetManagement.Infrastructure.Services;
using TimesheetManagement.Application.Interfaces.Repositories;

namespace TimesheetManagement.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, Microsoft.Extensions.Configuration.IConfiguration configuration)
        {
            // Adding Repositories
            services.AddScoped<IProjectRepository, ProjectRepository>();
            services.AddScoped<IProjectAllocationRepository, ProjectAllocationRepository>();
            services.AddScoped<ITimesheetRepository, TimesheetRepository>();

            // Adding Services
            services.AddScoped<IProjectsService, ProjectService>();
            services.AddScoped<IProjectAllocationService, ProjectAllocationService>();
            services.AddScoped<ITimesheetService, TimesheetService>();
            services.AddScoped<IEmailService, EmailService>();
            services.AddScoped<ICustomersService, CustomerService>();
            services.AddScoped<IProjectRolesService, ProjectRoleService>();
            services.AddScoped<IProjectRolePermissionsService, ProjectRolePermissionService>();
            services.AddScoped<IPermissionService, PermissionService>();

            return services;
        }
    }
}
