# Understanding Cancellation Token in C#
> code examples using dotnet and C#

## The Context
When a cancellation action starts, our system needs to identify whether the cancelation can happen or terminate it quickly.
Cancelations can fall into these situations: timeouts, resource constraints, shutdown procedures.

## The Problem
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
- **None**: Represents a permanently uncancelled token for scenarios requiring a default




#### Table example 
| col1 | col2 |
| -------- | ------- | 
| data1 | data2| 

## Running the Example
- [Download .NET](https://dotnet.microsoft.com/en-us/download)
- [Download Visual Studio](https://visualstudio.microsoft.com/pt-br/downloads/)
- Clone the repository and open the solution in Visual Studio
- Build and run the application
- Observe how changes in the main form update all open views
- Plugins load automatically and respond to data changes

 ## References
 [Mastering Cancellation Token in C#](https://medium.com/@shanto462/mastering-cancellation-token-in-c-from-basics-to-advanced-scenarios-00ab7bd0be0d)
[reference](https://www.google.com)

## License
MIT
