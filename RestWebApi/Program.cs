using Application.Vehicles.Commands;
using FluentValidation;
using Infrastructure;
using Infrastructure.Suppliers;
using RestWebApi.ErrorHandling;
using System.Diagnostics;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<MaintenanceContext>();

builder.Services.AddMediatR(conf =>
{
    conf.RegisterServicesFromAssemblyContaining<CreateVehicleCommand>();
});

builder.Services.AddValidatorsFromAssemblyContaining<CreateVehicleCommandValidator>();

builder.Services.AddHttpClient<SupplierClient>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["SupplierApi:BaseUrl"]!);
});

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();


builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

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


app.UseExceptionHandler();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
