namespace InteractiveCancellation;

public partial class Form1 : Form
{
    private CancellationTokenSource _cts;
    private readonly object _ctsLock = new object();
    public Form1()
    {
        InitializeComponent();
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

    private async void buttonDownload_Click(object sender, EventArgs e)
    {
        await RunTaskAsync("Download", DownloadDataAsync);
    }

    private async Task RunTaskAsync(string taskName, Func<CancellationToken, Task> taskAction)
    {
        var token = _cts.Token;

        try
        {
            buttonCancel.Enabled = true;
            buttonDownload.Enabled = false;
            labelStatus.Text = $"{taskName} started...";

            await taskAction(token);

            labelStatus.Text = $"{taskName} completed!";
        }
        catch (OperationCanceledException)
        {
            labelStatus.Text = $"{taskName} cancelled.";
        }
        catch (Exception ex)
        {
            labelStatus.Text = $"Error: {ex.Message}";
        }
        finally
        {
            buttonCancel.Enabled = false;
            buttonDownload.Enabled = true;
        }
    }

    private async Task ProcessDataAsync(CancellationToken token)
    {
        var items = Enumerable.Range(1, 1000);
        int processed = 0;

        foreach (var item in items)
        {
            token.ThrowIfCancellationRequested();
            await Task.Delay(1); // Simulate processing
            processed++;
            labelStatus.Text = $"Processed {processed}/{items.Count()}";
        }
    }

    private async Task DownloadDataAsync(CancellationToken token)
    {
        for (int i = 1; i <= 100; i++)
        {
            token.ThrowIfCancellationRequested();
            await Task.Delay(50, token);
            progressBar1.Value = i;
        }
    }

    private void buttonCancel_Click(object sender, EventArgs e)
    {
        _cts?.Cancel();
        ResetCancellationToken(); // Ready for next operation
    }

    private async void buttonProcess_Click(object sender, EventArgs e)
    {
        await RunTaskAsync("Process", ProcessDataAsync);
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        base.OnFormClosing(e);
        _cts?.Cancel();
        _cts?.Dispose();
    }
}
