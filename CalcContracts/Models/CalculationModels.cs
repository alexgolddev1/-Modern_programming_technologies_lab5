namespace CalcContracts.Models;

public sealed record CalculationRequest(
    string Operation,
    decimal Left,
    decimal Right);

public sealed record CalculationResponse(
    string Operation,
    decimal Left,
    decimal Right,
    decimal Result);
