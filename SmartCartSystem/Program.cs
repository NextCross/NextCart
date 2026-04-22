using FluentValidation.AspNetCore;
using SmartCart.Application;
using SmartCart.Infrastructure;
using SmartCart.Persistence;
using SmartCart.Persistence.Initializers;
using SmartCartSystem.Extensions;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

#region Service Registration

// Layer Services
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddPersistence(builder.Configuration, builder.Environment);

// Controllers with JSON options
builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
        options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
    });

// Validation
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddFluentValidationClientsideAdapters();

// API Documentation
builder.Services.AddCustomSwagger();

// CORS
builder.Services.AddCustomCors(builder.Configuration);

// Health Checks
builder.Services.AddHealthChecks();

// HTTP Context
builder.Services.AddHttpContextAccessor();

// Endpoint Explorer
builder.Services.AddEndpointsApiExplorer();
// Swagger
builder.Services.AddSwaggerGen();

#endregion

var app = builder.Build();

#region Database Initialization

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var logger = services.GetRequiredService<ILogger<Program>>();

    try
    {
        var initializer = services.GetRequiredService<SmartCartDbContextInitializer>();
        await initializer.InitializeAsync();
        logger.LogInformation("Database initialization completed successfully.");
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "An error occurred during database initialization.");
    }
}

#endregion

#region Middleware Pipeline

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Custom Exception Handling
app.UseCustomExceptionHandler();

// HTTPS Redirect
app.UseHttpsRedirection();

// Static Files
app.UseStaticFiles();

// Routing
app.UseRouting();

// CORS
app.UseCors("AllowAll");

// Authentication & Authorization
app.UseAuthentication();
app.UseAuthorization();

// Health Checks
app.MapHealthChecks("/health");

// Endpoints
app.MapControllers();

// API Documentation
app.UseCustomSwaggerUI();

#endregion

app.Run();
