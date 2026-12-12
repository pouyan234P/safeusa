using MediatR;
using Microsoft.Extensions.Options;
using safeusa.application.Feature.notificationFeature.request.Commands;

namespace safeusa.api.BackgroundJobs
{
    /// <summary>
    /// Every few minutes: email users about new recall matches and due "remind me later" reminders.
    /// New matches come from the nightly sync, from admins adding recalls, and from users adding items.
    /// </summary>
    public class notificationJob : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<notificationJob> _log;
        private readonly notificationOptions _options;

        public notificationJob(IServiceScopeFactory scopeFactory, ILogger<notificationJob> log, IOptions<notificationOptions> options)
        {
            _scopeFactory = scopeFactory;
            _log = log;
            _options = options.Value;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            if (!_options.Enabled)
            {
                _log.LogInformation("Notifications are turned off (Notifications:Enabled = false).");
                return;
            }

            using var timer = new PeriodicTimer(TimeSpan.FromMinutes(Math.Max(1, _options.IntervalMinutes)));
            do
            {
                await RunOnce(stoppingToken);
            }
            while (await WaitForNext(timer, stoppingToken));
        }

        private static async Task<bool> WaitForNext(PeriodicTimer timer, CancellationToken stoppingToken)
        {
            try { return await timer.WaitForNextTickAsync(stoppingToken); }
            catch (OperationCanceledException) { return false; }      // the app is shutting down
        }

        private async Task RunOnce(CancellationToken stoppingToken)
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();      // fresh DbContext for each run
                var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

                var result = await mediator.Send(new sendRecallNotificationsCommand { AppBaseUrl = _options.AppBaseUrl }, stoppingToken);

                if (!result.Message.StartsWith("0 alert email(s), 0 reminder"))   // stay quiet when there was nothing to send
                    _log.LogInformation("Notifications: {Message}", result.Message);
                foreach (var error in result.Errors)
                    _log.LogWarning("Notification problem: {Error}", error);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
            }
            catch (Exception e)
            {
                _log.LogError(e, "Notification run failed. It will try again at the next interval.");
            }
        }
    }
}
