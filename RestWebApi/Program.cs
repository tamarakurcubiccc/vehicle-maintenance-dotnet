
using Application.Behaviors;
using Application.Telemetry;
using Application.Vehicles.Commands;
using Domain;
using FluentValidation;
using Infrastructure;
using Infrastructure.Auth;
using Infrastructure.Suppliers;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using RestWebApi.ErrorHandling;
using RestWebApi.Identity;
using System.Diagnostics;
using System.Text;


var builder = WebApplication.CreateBuilder(args);

// database, CQRS, validation
builder.Services.AddDbContext<MaintenanceContext>();
builder.Services.AddMediatR(conf =>
{
    conf.RegisterServicesFromAssemblyContaining<CreateVehicleCommand>();
    conf.AddOpenBehavior(typeof(TracingBehavior<,>));
    conf.AddOpenBehavior(typeof(ValidationBehavior<,>));
    conf.AddOpenBehavior(typeof(HandlerTracingBehavior<,>));
});
builder.Services.AddValidatorsFromAssemblyContaining<CreateVehicleCommandValidator>();

// external supplier 
builder.Services.AddHttpClient<SupplierClient>(client =>
{
    client.BaseAddress = new Uri(
        builder.Configuration["SupplierApi:BaseUrl"]
        ?? throw new InvalidOperationException("SupplierApi:BaseUrl is missing in appsettings.json."));

    // do not wait for a slow supplier longer than 5 seconds
    client.Timeout = TimeSpan.FromSeconds(5);
});

//Identity
builder.Services.AddIdentityCore<ApplicationUser>()
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<MaintenanceContext>();

// JWT 
var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("Jwt:Key is missing (user secrets).");

builder.Services.AddScoped<IJwtService, JwtTokenService>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidateAudience = true,
            ValidAudience = builder.Configuration["Jwt:Audience"],
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

builder.Services.AddAuthorization();

// errors, controllers 
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();
builder.Services.AddControllers();
builder.Services.AddOpenApi();

//  OpenTelemetry: traces and metrics 

if (builder.Configuration.GetValue("Telemetry:Enabled", true))
{
    builder.Services.AddOpenTelemetry()
        .ConfigureResource(resource => resource.AddService("VehicleMaintenance.Api"))
        .WithTracing(tracing => tracing
            .SetSampler(new AlwaysOnSampler())
            .AddSource(ApplicationTelemetry.SourceName)
            .AddAspNetCoreInstrumentation()
            .AddHttpClientInstrumentation()
            .AddEntityFrameworkCoreInstrumentation()
            .AddOtlpExporter())
        .WithMetrics(metrics => metrics
            .AddAspNetCoreInstrumentation()
            .AddHttpClientInstrumentation()
            .AddRuntimeInstrumentation()
            .AddOtlpExporter());
}

var app = builder.Build();


// seed roles and users 
using (var scope = app.Services.CreateScope())
{
    await IdentitySeeder.SeedAsync(scope.ServiceProvider, app.Configuration);
}

// pipeline
// 1. request timing – must be first
app.Use(async (context, next) =>
{
    var stopwatch = Stopwatch.StartNew();
    await next();
    stopwatch.Stop();

    var status = context.Response.StatusCode;
    var prefix = status >= 400 ? "ERROR " : "";
    Console.WriteLine(
        $"{prefix}{context.Request.Method} {context.Request.Path}{context.Request.QueryString} " +
        $"-> {status} in {stopwatch.ElapsedMilliseconds} ms");
});

// 2. global error handling
app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

// 3. who is the user (token) -> 4. is he allowed
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();