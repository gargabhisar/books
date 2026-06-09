# Chapter 15: Async and Await

I/O-bound work — HTTP calls, database queries, file reads — should not block threads. **async**/**await** lets you write asynchronous code that reads like synchronous code while freeing threads during waits.

## The problem

```csharp
// Blocks the thread until the response arrives
string html = client.GetStringAsync(url).Result;
```

`.Result` and `.Wait()` can cause **deadlocks** in UI and ASP.NET apps. Use `await` instead.

## async and Task

```csharp
static async Task<string> FetchAsync(string url)
{
    using var client = new HttpClient();
    return await client.GetStringAsync(url);
}

static async Task Main()
{
    string html = await FetchAsync("https://example.com");
    Console.WriteLine(html.Length);
}
```

| Return type | Use when |
|-------------|----------|
| `Task` | Async method with no return value |
| `Task<T>` | Async method returning `T` |
| `ValueTask<T>` | Hot path, often completed synchronously |

## How await works

1. Call an awaitable method
2. If not complete, register continuation and **return** from the async method (thread freed)
3. When operation completes, continuation runs with the result

The state machine is compiler-generated — you write linear code.

## Parallel async

```csharp
var urls = new[] { "https://a.com", "https://b.com", "https://c.com" };

Task<string>[] tasks = urls
    .Select(url => client.GetStringAsync(url))
    .ToArray();

string[] results = await Task.WhenAll(tasks);
```

`Task.WhenAny` returns when the first task completes — useful for timeouts and racing.

## Cancellation

```csharp
using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5));

try
{
    string data = await client.GetStringAsync(url, cts.Token);
}
catch (OperationCanceledException)
{
    Console.WriteLine("Request timed out.");
}
```

Pass `CancellationToken` through your async APIs for cooperative cancellation.

## IAsyncEnumerable and await foreach

```csharp
static async IAsyncEnumerable<int> GenerateAsync()
{
    for (int i = 0; i < 5; i++)
    {
        await Task.Delay(100);
        yield return i;
    }
}

await foreach (int n in GenerateAsync())
    Console.WriteLine(n);
```

## ConfigureAwait

Library code often uses:

```csharp
await SomeOperationAsync().ConfigureAwait(false);
```

This avoids capturing the synchronization context — important for library authors, less so for app code.

## Common pitfalls

| Pitfall | Fix |
|---------|-----|
| `async void` | Use `async Task` except event handlers |
| `.Result` / `.Wait()` | Use `await` |
| Blocking on async | `await` all the way up |
| No cancellation | Accept `CancellationToken` |
| `async` without await | Remove `async` or add real async work |

## Key takeaways

- **async/await** frees threads during I/O waits
- Return `Task` or `Task<T>` from async methods
- **await** all the way — avoid `.Result` and `.Wait()`
- Use `Task.WhenAll` for parallel work, `CancellationToken` for timeouts
- `await foreach` streams async sequences

> **Sample project:** [`samples/ch15-async`](../samples/ch15-async/)

## Exercises

1. Fetch two URLs in parallel and print both response lengths.
2. Add a 3-second timeout to an HTTP request with `CancellationTokenSource`.
3. Write `DelayAsync(int ms)` returning `Task` and await it in a loop.
4. Convert a synchronous `File.ReadAllText` call to `ReadAllTextAsync`.

---

**Previous:** [Chapter 14: Delegates, Events, and Lambdas](14-delegates-events-lambdas.md) · **Next:** [Chapter 16: Records, Tuples, and Pattern Matching](16-records-tuples-patterns.md)
