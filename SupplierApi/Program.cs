using OpenTelemetry.Resources;
using OpenTelemetry.Trace;
using SupplierApi;
using System.Diagnostics;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<PriceCatalog>();
builder.Services.AddProblemDetails();
builder.Services.AddOpenTelemetry()
    .ConfigureResource(resource => resource.AddService("SupplierApi"))
    .WithTracing(tracing => tracing
        .AddAspNetCoreInstrumentation()
        .AddOtlpExporter());

var app = builder.Build();

app.Use(async (context, next) =>
{
    var stopwatch = Stopwatch.StartNew();
    await next();
    stopwatch.Stop();
    Console.WriteLine(
        $"Supplier: {context.Request.Method} {context.Request.Path} " +
        $"-> {context.Response.StatusCode} in {stopwatch.ElapsedMilliseconds} ms");
});

app.UseStatusCodePages();


// POST /prices  – prices for many parts in one call
app.MapPost("/prices", (PriceRequest request, PriceCatalog catalog) =>
{
    if (request.Codes == null || request.Codes.Count == 0)
    {
        return Results.Problem(
            title: "Invalid request",
            detail: "At least one part code is required.",
            statusCode: StatusCodes.Status400BadRequest);
    }

    var result = catalog.GetMany(request.Codes);
    return Results.Ok(result);
});

// GET /prices/{code}  – price for one part
app.MapGet("/prices/{code}", (string code, PriceCatalog catalog) =>
{
    var price = catalog.Get(code);
    if (price == null)
    {
        return Results.NotFound();
    }
    return Results.Ok(price);
});

app.Run();

public record PriceRequest(List<string> Codes);