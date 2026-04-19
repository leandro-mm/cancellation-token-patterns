namespace StaticEventBased;

public class ApplicationLifetime
{
    public static CancellationToken ApplicationStopping { get; private set; }

    static ApplicationLifetime()
    {
        var cts = new CancellationTokenSource();
        ApplicationStopping = cts.Token;

        // Hook into process exit
        AppDomain.CurrentDomain.ProcessExit += (s, e) => cts.Cancel();
        Console.CancelKeyPress += (s, e) =>
        {
            cts.Cancel();
            e.Cancel = true;
        };
    }
}
