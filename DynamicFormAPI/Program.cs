
using DynamicFormAPI.Middleware;
using DynamicFormAPI.Repositories;
using DynamicFormAPI.Services;
using DynamicFormAPI.Validators;
using Serilog;
using Serilog.Events;

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog
builder.Host.UseSerilog((context, configuration) =>
{
    configuration
        .MinimumLevel.Information()
        .Enrich.FromLogContext()
        .WriteTo.Console()

        // Step Logs: Information level
        .WriteTo.Logger(log => log
            .Filter.ByIncludingOnly(e =>
                e.Level == LogEventLevel.Information)
            .WriteTo.File(
                "Logs/StepLogs/steps-.log",
                rollingInterval: RollingInterval.Day))

        // Error Logs: Warning, Error and Critical
        .WriteTo.Logger(log => log
            .Filter.ByIncludingOnly(e =>
                e.Level >= LogEventLevel.Warning)
            .WriteTo.File(
                "Logs/ErrorLogs/errors-.log",
                rollingInterval: RollingInterval.Day));
});

// Add services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Dependency Injection
builder.Services.AddScoped<IFormRepository, InMemoryFormRepository>();



builder.Services.AddScoped<IAuditRepository, AuditRepository>();
builder.Services.AddScoped<IFormService, FormService>();

builder.Services.AddScoped<ISubmissionService, SubmissionService>();

builder.Services.AddScoped<FormSubmissionValidator>();
builder.Services.AddScoped<FileUploadValidator>();

builder.Services.AddScoped<FileStorageService>();
builder.Services.AddScoped<IAuditService, AuditService>();

builder.Services.AddScoped<ISubmissionRepository, SubmissionRepository>();
// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularApp", policy =>
    {
        policy
            .WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var app = builder.Build();

// Log HTTP requests
app.UseSerilogRequestLogging();
// Handle unhandled exceptions globally
app.UseMiddleware<GlobalExceptionMiddleware>();

// Configure HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// app.UseHttpsRedirection();

app.UseCors("AngularApp");
app.UseAuthorization();

app.MapControllers();

app.Logger.LogInformation("Dynamic Form API application started.");

app.Run();
