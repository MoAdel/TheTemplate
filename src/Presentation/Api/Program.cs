using Application.Extensions;
using Infrastructure.Extensions;
using Presentation.Api.Extensions;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .CreateLogger();

builder.Host.UseSerilog();

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// Add API versioning
builder.Services.AddApiVersioning();
builder.Services.AddSwaggerGen(c =>
{
    // Configure Swagger for API versioning
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "TheTemplate API",
        Version = "v1",
        Description = "A DDD Clean Architecture .NET Template API"
    });

    // Add JWT authentication to Swagger
    c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Enter 'Bearer' [space] and then your token",
        Name = "Authorization",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Add rate limiting
builder.Services.AddMemoryCache();
builder.Services.Configure<Presentation.Api.Middleware.RateLimitingOptions>(options =>
{
    options.Enabled = builder.Configuration.GetValue<bool>("RateLimiting:Enabled", true);
    options.DefaultLimit = builder.Configuration.GetValue<int>("RateLimiting:DefaultLimit", 100);
    options.DefaultWindow = TimeSpan.FromSeconds(
        builder.Configuration.GetValue<int>("RateLimiting:DefaultWindowSeconds", 60));
    
    // Configure per-endpoint limits
    builder.Configuration.GetSection("RateLimiting:EndpointLimits")
        .Bind(options.EndpointLimits);
});

// Add Application and Infrastructure layers
builder.Services.AddApplication(builder.Configuration);
builder.Services.AddInfrastructure(builder.Configuration);

// Add health checks
builder.Services.AddHealthChecks(builder.Configuration);

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        var provider = app.Services.GetRequiredService<Asp.Versioning.ApiExplorer.IApiVersionDescriptionProvider>();
        foreach (var description in provider.ApiVersionDescriptions)
        {
            c.SwaggerEndpoint(
                $"/swagger/{description.GroupName}/swagger.json",
                $"TheTemplate API {description.GroupName.ToUpperInvariant()}");
        }
    });
}

app.UseSerilogRequestLogging();

// Use exception handling middleware (should be early in pipeline)
app.UseExceptionHandling();

// Use rate limiting middleware
app.UseRateLimiting();

app.UseHttpsRedirection();

app.UseCors("AllowAll");

app.UseAuthentication();
app.UseAuthorization();

// Use Infrastructure extensions (Hangfire, etc.)
app.UseInfrastructure(builder.Configuration);

// Use health checks
app.UseHealthChecks();

app.MapControllers();

// Migrate database on startup (optional - remove in production)
try
{
    await app.MigrateDatabaseAsync();
}
catch (Exception ex)
{
    Log.Error(ex, "An error occurred while migrating the database");
}

app.Run();
