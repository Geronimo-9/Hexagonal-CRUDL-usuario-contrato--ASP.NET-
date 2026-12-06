using System.Threading.Channels;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Jcaa.UsersManagement.Infrastructure.Config;

public sealed record AsyncNotificationOptions
{
    public const string SectionName = "AsyncNotification";

    public int CorePoolSize { get; init; } = 2;
    public int MaxPoolSize { get; init; } = 4;
    public int QueueCapacity { get; init; } = 100;
    public int ShutdownWaitSeconds { get; init; } = 30;
    public string WorkerNamePrefix { get; init; } = "email-notification-";
}

public interface INotificationTaskQueue
{
    ValueTask EnqueueAsync(
        Func<IServiceProvider, CancellationToken, ValueTask> workItem,
        CancellationToken cancellationToken = default);
}

public sealed class NotificationTaskQueue : INotificationTaskQueue
{
    private readonly Channel<Func<IServiceProvider, CancellationToken, ValueTask>> _queue;

    public NotificationTaskQueue(IOptions<AsyncNotificationOptions> options)
    {
        var capacity = Math.Max(1, options.Value.QueueCapacity);
        var channelOptions = new BoundedChannelOptions(capacity)
        {
            FullMode = BoundedChannelFullMode.Wait,
            SingleReader = false,
            SingleWriter = false
        };

        _queue = Channel.CreateBounded<Func<IServiceProvider, CancellationToken, ValueTask>>(channelOptions);
    }

    public async ValueTask EnqueueAsync(
        Func<IServiceProvider, CancellationToken, ValueTask> workItem,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(workItem);
        await _queue.Writer.WriteAsync(workItem, cancellationToken);
    }

    internal void Complete() => _queue.Writer.TryComplete();

    internal ChannelReader<Func<IServiceProvider, CancellationToken, ValueTask>> Reader => _queue.Reader;
}

public sealed class NotificationWorkerHostedService : IHostedService, IDisposable
{
    private readonly NotificationTaskQueue _taskQueue;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly AsyncNotificationOptions _options;
    private readonly ILogger<NotificationWorkerHostedService> _logger;
    private readonly CancellationTokenSource _shutdownCts = new();
    private Task? _workersTask;

    public NotificationWorkerHostedService(
        NotificationTaskQueue taskQueue,
        IServiceScopeFactory scopeFactory,
        IOptions<AsyncNotificationOptions> options,
        ILogger<NotificationWorkerHostedService> logger)
    {
        _taskQueue = taskQueue;
        _scopeFactory = scopeFactory;
        _options = options.Value;
        _logger = logger;
    }

    public Task StartAsync(CancellationToken cancellationToken)
    {
        var workerCount = Math.Clamp(_options.MaxPoolSize, 1, 64);

        _logger.LogInformation(
            "[AsyncNotificationConfig] Iniciando {WorkerCount} worker(s) de notificaciones (capacidad de cola: {QueueCapacity}).",
            workerCount,
            _options.QueueCapacity);

        var workers = Enumerable
            .Range(1, workerCount)
            .Select(workerId => RunWorkerAsync(workerId, _shutdownCts.Token))
            .ToArray();

        _workersTask = Task.WhenAll(workers);
        return Task.CompletedTask;
    }

    public async Task StopAsync(CancellationToken cancellationToken)
    {
        _taskQueue.Complete();

        if (_workersTask is null)
        {
            return;
        }

        var timeout = TimeSpan.FromSeconds(Math.Max(1, _options.ShutdownWaitSeconds));
        using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeoutCts.CancelAfter(timeout);

        try
        {
            await _workersTask.WaitAsync(timeoutCts.Token);
        }
        catch (OperationCanceledException)
        {
            _logger.LogWarning(
                "[AsyncNotificationConfig] Tiempo de espera de apagado ({Seconds}s) agotado; cancelando tareas restantes.",
                _options.ShutdownWaitSeconds);
            await _shutdownCts.CancelAsync();
        }
    }

    private async Task RunWorkerAsync(int workerId, CancellationToken shutdownToken)
    {
        var workerName = $"{_options.WorkerNamePrefix}{workerId}";

        try
        {
            await foreach (var workItem in _taskQueue.Reader.ReadAllAsync(shutdownToken))
            {
                try
                {
                    await using var scope = _scopeFactory.CreateAsyncScope();
                    await workItem(scope.ServiceProvider, shutdownToken);
                }
                catch (OperationCanceledException) when (shutdownToken.IsCancellationRequested)
                {
                    break;
                }
                catch (Exception exception)
                {
                    _logger.LogError(
                        exception,
                        "[{WorkerName}] Error ejecutando tarea asíncrona de notificación.",
                        workerName);
                }
            }
        }
        catch (OperationCanceledException) when (shutdownToken.IsCancellationRequested)
        {
            _logger.LogInformation("[{WorkerName}] Worker detenido.", workerName);
        }
    }

    public void Dispose() => _shutdownCts.Dispose();
}

public static class AsyncNotificationConfig
{
    public static IServiceCollection AddAsyncNotifications(
        this IServiceCollection services,
        IConfiguration? configuration = null)
    {
        if (configuration is not null)
        {
            services.Configure<AsyncNotificationOptions>(
                configuration.GetSection(AsyncNotificationOptions.SectionName));
        }
        else
        {
            services.Configure<AsyncNotificationOptions>(_ => { });
        }

        services.Configure<HostOptions>(options =>
        {
            var waitSeconds = configuration?
                .GetSection(AsyncNotificationOptions.SectionName)
                .GetValue<int?>(nameof(AsyncNotificationOptions.ShutdownWaitSeconds)) ?? 30;

            if (options.ShutdownTimeout < TimeSpan.FromSeconds(waitSeconds))
            {
                options.ShutdownTimeout = TimeSpan.FromSeconds(waitSeconds);
            }
        });

        services.AddSingleton<NotificationTaskQueue>();
        services.AddSingleton<INotificationTaskQueue>(sp => sp.GetRequiredService<NotificationTaskQueue>());
        services.AddHostedService<NotificationWorkerHostedService>();

        return services;
    }
}