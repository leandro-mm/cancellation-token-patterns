namespace ApplicationWideToken.Presenters;

internal class ServiceCancellationToken
{
    private static CancellationTokenSource? _cts;
    private static readonly object _lock = new object();

    public static CancellationToken Token
    {
        get
        {
            lock (_lock)
            {
                _cts ??= new CancellationTokenSource();
                return _cts.Token;
            }
        }
    }

    public static void Cancel()
    {
        lock (_lock)
        {
            if (_cts != null && !_cts.IsCancellationRequested)
            {
                _cts.Cancel();
                _cts.Dispose();
                _cts = null; // Will be recreated when Token is accessed
            }
        }
    }

    public static void CancelAfter(int millisecondsDelay)
    {
        lock (_lock)
        {
            _cts ??= new CancellationTokenSource();
            _cts.CancelAfter(millisecondsDelay);
        }
    }
}
