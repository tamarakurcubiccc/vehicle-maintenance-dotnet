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

// request timing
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

// POST /prices?delayMs=800 – prices for many parts in one call
app.MapPost("/prices", async (PriceRequest request, int? delayMs, PriceCatalog catalog) =>
{
    if (request.Codes == null || request.Codes.Count == 0)
    {
        return Results.Problem(
            title: "Invalid request",
            detail: "At least one part code is required.",
            statusCode: StatusCodes.Status400BadRequest);
    }

    // simulated slow supplier (experiment only)
    if (delayMs > 0)
    {
        await Task.Delay(delayMs.Value);
    }

    var result = catalog.GetMany(request.Codes);
    return Results.Ok(result);
});

// GET /prices/{code}?delayMs=800 – price for one part
app.MapGet("/prices/{code}", async (string code, int? delayMs, PriceCatalog catalog) =>
{
    // simulated slow supplier (experiment only)
    if (delayMs > 0)
    {
        await Task.Delay(delayMs.Value);
    }

    var price = catalog.Get(code);
    if (price == null)
    {
        return Results.NotFound();
    }
    return Results.Ok(price);
});

app.Run();

public record PriceRequest(List<string> Codes);