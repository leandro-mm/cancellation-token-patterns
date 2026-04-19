namespace InteractiveCancellation.Presenters;

internal class PresenterView1
{
    private CancellationTokenSource _cts;
    private readonly object _ctsLock = new object();

    public PresenterView1()
    {
        ResetCancellationToken();
    }

    private void ResetCancellationToken()
    {
        lock (_ctsLock)
        {
            _cts?.Dispose();
            _cts = new CancellationTokenSource();
        }
    }
}
