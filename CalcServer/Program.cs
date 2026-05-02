using CalcContracts.Models;
using CalcServer.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.PropertyNamingPolicy = null;
});

var app = builder.Build();

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.MapGet("/api/operations", () => Results.Ok(new[]
{
    "add",
    "subtract",
    "multiply",
    "divide",
    "power"
}));

app.MapPost("/api/calculate", (CalculationRequest request) =>
{
    if (string.IsNullOrWhiteSpace(request.Operation))
    {
        return Results.BadRequest(new { error = "Operation is required." });
    }

    try
    {
        var result = CalculatorService.Calculate(request.Operation, request.Left, request.Right);
        var response = new CalculationResponse(request.Operation, request.Left, request.Right, result);
        return Results.Ok(response);
    }
    catch (Exception ex) when (
        ex is DivideByZeroException
        || ex is ArgumentException
        || ex is OverflowException)
    {
        return Results.BadRequest(new { error = ex.Message });
    }
});

app.Run();
