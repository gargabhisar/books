// Chapter 15: Async and Await
// Run: dotnet run --project ch15-async

Console.WriteLine("=== Parallel async work ===");
var sw = System.Diagnostics.Stopwatch.StartNew();

Task<int>[] tasks =
[
    SimulateWorkAsync("Task A", 300),
    SimulateWorkAsync("Task B", 500),
    SimulateWorkAsync("Task C", 200),
];

int[] results = await Task.WhenAll(tasks);
sw.Stop();
Console.WriteLine($"Results: {string.Join(", ", results)} in {sw.ElapsedMilliseconds}ms");

Console.WriteLine();

Console.WriteLine("=== Cancellation (2s timeout) ===");
using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(2));
try
{
    await LongRunningAsync(cts.Token);
}
catch (OperationCanceledException)
{
    Console.WriteLine("Operation was cancelled (timed out).");
}

Console.WriteLine();

Console.WriteLine("=== await foreach async stream ===");
await foreach (int n in GenerateAsync(5))
    Console.Write($" {n}");
Console.WriteLine();

static async Task<int> SimulateWorkAsync(string name, int delayMs)
{
    Console.WriteLine($"  {name} started");
    await Task.Delay(delayMs);
    Console.WriteLine($"  {name} finished");
    return delayMs;
}

static async Task LongRunningAsync(CancellationToken token)
{
    for (int i = 0; i < 10; i++)
    {
        await Task.Delay(500, token);
        Console.WriteLine($"  tick {i + 1}");
    }
}

static async IAsyncEnumerable<int> GenerateAsync(int count)
{
    for (int i = 0; i < count; i++)
    {
        await Task.Delay(100);
        yield return i;
    }
}
