# C# Cancellation Tokens
> code examples using dotnet and C#

## The Context
- Cancelations can fall into these situations: timeouts, resource constraints, shutdown procedures.
- When a cancellation action starts, our system needs to identify whether the cancelation can happen or terminate it quickly.

## The Chalenge
Inadequate cancellation implementationion can lead to
- **Resource accumulation**: can gradually degrades system performance
- **Unresponsive user interfaces**: creates frustrating experiences
- **Wasted computational cycles**: can impact scalability
- Difficulty in implementing clean shutdown procedures for services and applications
- Increased complexity in error handling and resource cleanup scenarios

## Dotnet Cancellation Components

### CancellationTokenSource 
- The control mechanism
- Reference type that manages the lifecycle of cancellation requests and maintains associated resources (callback registrations and timer instances).
- Creating Cancellation Sources:
```csharp 
using var source = new CancellationTokenSource();
var token = source.Token;

using var sourceWithTimeOut = new CancellationTokenSource(TimeSpan.FromMinutes(10));
var tokenWithTimeOut = sourceWithTimeOut.Token;
```
- Using Cancellation Sources:
```csharp 
try
{
    await ExecuteLongRunningTaskAsync(token);
    await PerformDataTransferAsync(tokenWithTimeOut);
}
catch (OperationCanceledException)
{
    Console.WriteLine("Task was interrupted");
}


```
### CancellationToken
- Cancellation state information
- A value type with no allocating managed memory

#### Core Properties
- **IsCancellationRequested**: Provides immediate status without throwing exceptions
- **ThrowIfCancellationRequested()**: Converts cancellation state into exception flow
```csharp 
public async Task ProcessWorkloadAsync(CancellationToken cancellationToken = default)
{
    foreach (var item in GetWorkItems())
    {
        cancellationToken.ThrowIfCancellationRequested();
        await ProcessSingleItemAsync(item, cancellationToken);
    }
}
```
- **Register()**: Enables callback execution during cancellation events
```csharp 
public async Task ProcessWithCallBAckExecutionAsync(CancellationToken cancellationToken)
{    
    using var registration = cancellationToken.Register(() =>
    {
        // Immediate cleanup on cancellation
        databaseConnection?.Close();
        fileStream?.Close();
        _logger.LogInformation("Resources cleaned up due to cancellation");
    });
    
    try
    {
        await PerformSomeOperationAsync(databaseConnection, cancellationToken);        
    }
}
```
- **None**
- Use CancellationToken.None when you don't need cancellation
```csharp 
 var result = await DoWorkAsync(CancellationToken.None);
```
  
## Cancellation Token Patterns
| Scenario | Implementation | Considerations |
| -------- | ------- | ------- |
| Static Event-based Approach |  Hook the cancelation token into AppDomain.CurrentDomain.ProcessExit| application shutdown scenarios|
| Application-wide Token | Create a static class to hold a single token for your entire app| A common antipattern. It shares cancellation tokens across logically separate operations. A single global token means cancelling it affects everything.|
| User-Driven Operations | Create a mechanism where user can request cancellations| Scenarios where operations are interrupted by user request|
| Dependency Injection | register CancellationTokenSource as a service |  |

## Key Takeaways
- Always check token.IsCancellationRequested in long-running operations
- Dispose your CancellationTokenSource to prevent resource leaks
- on WindowsForms:
- - You must manually link it to form events
  - Cancel in OnFormClosing or Dispose to stop operations when form closes
  - Create a fresh token source after cancellation if operations can restart

## Disposing considerations
- CancellationTokenSource doesn't hold unmanaged resources - It's primarily managed memory, so not disposing isn't catastrophic
- Double dispose is safe - CancellationTokenSource.Dispose() is idempotent
- Don't dispose while tokens are in use - Ensure no operations are still using the token before disposal
- For an application-wide token that lives for the entire app lifecycle, you often don't need to dispose it because:
- - The OS will clean up resources when the app exits
  - The token is needed until the very end
  - Attempting to dispose during shutdown can cause race conditions

## Running the Example
- the examples still in development phase

 ## References
 [Mastering Cancellation Token in C#](https://medium.com/@shanto462/mastering-cancellation-token-in-c-from-basics-to-advanced-scenarios-00ab7bd0be0d)

## License
MIT
