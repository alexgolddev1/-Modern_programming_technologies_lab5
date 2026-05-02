namespace CalcServer.Services;

public static class CalculatorService
{
    public static decimal Calculate(string operation, decimal left, decimal right)
    {
        return operation.ToLowerInvariant() switch
        {
            "add" => left + right,
            "subtract" => left - right,
            "multiply" => left * right,
            "divide" when right == 0 => throw new DivideByZeroException("Division by zero is not allowed."),
            "divide" => left / right,
            "power" => Pow(left, right),
            _ => throw new ArgumentException(
                "Unsupported operation. Use add, subtract, multiply, divide or power.",
                nameof(operation))
        };
    }

    private static decimal Pow(decimal value, decimal power)
    {
        var result = Math.Pow((double)value, (double)power);
        if (double.IsInfinity(result) || double.IsNaN(result))
        {
            throw new OverflowException("The power operation produced an invalid numeric result.");
        }

        return (decimal)result;
    }
}
