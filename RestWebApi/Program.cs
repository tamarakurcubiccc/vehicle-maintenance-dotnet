using Application.Vehicles.Commands;
using FluentValidation;
using Infrastructure;
using Infrastructure.Suppliers;
using RestWebApi.ErrorHandling;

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
