using System;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using TimesheetManagement.Infrastructure;
using TimesheetManagement.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularDev", policy =>
        policy.WithOrigins("http://localhost:4200", "http://localhost:2004", "http://localhost:2000")
              .AllowAnyHeader()
              .AllowAnyMethod());
});

// Add Controllers and JSON formatting
builder.Services.AddControllers()
    .AddJsonOptions(opts =>
        opts.JsonSerializerOptions.Converters.Add(
            new System.Text.Json.Serialization.JsonStringEnumConverter()));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHealthChecks();

// Configure SMTP settings
builder.Services.Configure<TimesheetManagement.Infrastructure.Configuration.SmtpSettings>(builder.Configuration.GetSection("SmtpSettings"));

// Configure MySQL DbContext
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") 
    ?? "Server=localhost;Database=TimesheetDb;User=root;Password=root;";

builder.Services.AddDbContext<TimesheetDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// Add Infrastructure dependencies
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

// Auto-create DB tables if they don't exist (no migrations needed)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<TimesheetDbContext>();
    db.Database.EnsureCreated();
}

app.UseCors("AllowAngularDev");

// Enable Swagger UI locally and everywhere
app.UseSwagger();
app.UseSwaggerUI();

app.MapHealthChecks("/health");
app.MapControllers();
app.Run();
