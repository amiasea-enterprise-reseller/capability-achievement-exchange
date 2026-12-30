using Microsoft.AspNetCore.Components;

namespace Amiasea.Reseller.AchievementExchange.Ui;

/// <summary>
/// Base class for read-only Achievement Exchange pages backed by the GraphQL API.
/// Data loading is deferred until the interactive circuit is established so the
/// page shell renders immediately, and transient load failures (API warming up
/// or unreachable) fall back to a polling loop instead of throwing.
/// </summary>
public abstract class AchievementExchangePageBase : ComponentBase, IDisposable
{
    private static readonly TimeSpan PollInterval = TimeSpan.FromSeconds(2);

    private CancellationTokenSource? _loadCts;

    protected bool IsLoading { get; set; } = true;
    protected string? LoadError { get; set; }

    protected override Task OnAfterRenderAsync(bool firstRender)
    {
        if (firstRender)
        {
            _loadCts = new CancellationTokenSource();
            _ = LoadWithFallbackAsync(_loadCts.Token);
        }

        return Task.CompletedTask;
    }

    protected abstract Task LoadAsync(CancellationToken cancellationToken);

    protected Task RefreshAsync()
    {
        _loadCts?.Cancel();
        _loadCts?.Dispose();
        _loadCts = new CancellationTokenSource();
        return LoadWithFallbackAsync(_loadCts.Token);
    }

    private async Task LoadWithFallbackAsync(CancellationToken cancellationToken)
    {
        try
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                try
                {
                    IsLoading = true;
                    LoadError = null;
                    await InvokeAsync(StateHasChanged);

                    await LoadAsync(cancellationToken);

                    IsLoading = false;
                    await InvokeAsync(StateHasChanged);
                    return;
                }
                catch (Exception ex) when (ex is not OperationCanceledException)
                {
                    LoadError = $"Cannot reach Achievement Exchange API yet ({ex.Message}). Retrying automatically...";
                    IsLoading = false;
                    await InvokeAsync(StateHasChanged);

                    await Task.Delay(PollInterval, cancellationToken);
                }
            }
        }
        catch (OperationCanceledException)
        {
            // Component disposed or refresh restarted.
        }
    }

    public void Dispose()
    {
        _loadCts?.Cancel();
        _loadCts?.Dispose();
    }
}
