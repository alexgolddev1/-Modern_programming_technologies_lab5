using System.Net.Http.Json;
using CalcContracts.Models;

var serverUrl = Environment.GetEnvironmentVariable("CALC_SERVER_URL")?.TrimEnd('/')
    ?? "http://calcserver:8080";

using var httpClient = new HttpClient
{
    BaseAddress = new Uri(serverUrl)
};

await WaitForServerAsync(httpClient);

var requests = new[]
{
    new CalculationRequest("add", 10, 5),
    new CalculationRequest("subtract", 10, 5),
    new CalculationRequest("multiply", 10, 5),
    new CalculationRequest("divide", 10, 5),
    new CalculationRequest("power", 2, 8)
};

foreach (var request in requests)
{
    var response = await httpClient.PostAsJsonAsync("/api/calculate", request);
    var content = await response.Content.ReadAsStringAsync();
    Console.WriteLine($"{request.Operation}: {content}");
}

static async Task WaitForServerAsync(HttpClient httpClient)
{
    const int maxAttempts = 15;

    for (var attempt = 1; attempt <= maxAttempts; attempt++)
    {
        try
        {
            var response = await httpClient.GetAsync("/health");
            if (response.IsSuccessStatusCode)
            {
                return;
            }
        }
        catch
        {
            // The server can still be booting inside Docker.
        }

        Console.WriteLine($"Waiting for server... attempt {attempt}/{maxAttempts}");
        await Task.Delay(TimeSpan.FromSeconds(2));
    }

    throw new InvalidOperationException("The calculator server did not become ready in time.");
}
