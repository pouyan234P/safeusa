using MediatR;
using Microsoft.Extensions.Options;
using safeusa.application.Feature.recallFeature.request.Commands;

namespace safeusa.api.BackgroundJobs
{
    /// <summary>
    /// Every night: download new recalls from NHTSA (the cars our users own, plus all tire, car seat and equipment recalls), CPSC (products published
    /// in the last week), FDA (food, medicines and medical devices) and USDA FSIS (meat and poultry) in the last two weeks, save them, and match them to users' items.
    /// Runs inside the API process (registered with AddHostedService in Program.cs).
    /// </summary>
    public class recallSyncJob : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<recallSyncJob> _log;
        private readonly recallSyncOptions _options;

        public recallSyncJob(IServiceScopeFactory scopeFactory, ILogger<recallSyncJob> log, IOptions<recallSyncOptions> options)
        {
            _scopeFactory = scopeFactory;
            _log = log;
            _options = options.Value;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            if (!_options.Enabled)
            {
                _log.LogInformation("Recall sync is turned off (RecallSync:Enabled = false).");
                return;
            }

            var zone = TimeZoneInfo.FindSystemTimeZoneById(_options.TimeZoneId);

            if (_options.RunOnStartup)
                await RunOnce(stoppingToken);

            while (!stoppingToken.IsCancellationRequested)
            {
                var nextRun = NextRunUtc(DateTime.UtcNow, _options.RunAt, zone);
                _log.LogInformation("Next recall sync at {NextRun:u} (UTC).", nextRun);

                try
                {
                    await Task.Delay(nextRun - DateTime.UtcNow, stoppingToken);
                }
                catch (OperationCanceledException)
                {
                    break;                                   // the app is shutting down
                }

                await RunOnce(stoppingToken);
            }
        }

        private async Task RunOnce(CancellationToken stoppingToken)
        {
            // Each source runs on its own: if NHTSA is down, CPSC still runs (and the other way round).
            await RunSource("NHTSA", new syncVehicleRecallsCommand(), stoppingToken);
            await RunSource("NHTSA tire, car seat and equipment", new syncNhtsaEquipmentRecallsCommand(), stoppingToken);
            await RunSource("CPSC", new syncCpscRecallsCommand(), stoppingToken);
            await RunSource("FDA", new syncFdaRecallsCommand(), stoppingToken);
            await RunSource("FDA drug", new syncFdaDrugRecallsCommand(), stoppingToken);
            await RunSource("FDA device", new syncFdaDeviceRecallsCommand(), stoppingToken);
            await RunSource("FSIS", new syncFsisRecallsCommand(), stoppingToken);
        }

        private async Task RunSource(string source, IRequest<safeusa.application.Responses.baseCommandResponse> command, CancellationToken stoppingToken)
        {
            try
            {
                // BackgroundService lives for the whole app, but DbContext and repositories are scoped:
                // create a new scope for each run so every run gets a fresh DbContext.
                using var scope = _scopeFactory.CreateScope();
                var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

                _log.LogInformation("{Source} recall sync started.", source);
                var result = await mediator.Send(command, stoppingToken);
                _log.LogInformation("{Source} recall sync finished: {Message}", source, result.Message);

                foreach (var error in result.Errors)
                    _log.LogWarning("{Source} recall sync problem: {Error}", source, error);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                // shutting down in the middle of a run: fine, the next run continues
            }
            catch (Exception e)
            {
                // Never let one bad night stop the job for good.
                _log.LogError(e, "{Source} recall sync failed. It will try again at the next scheduled time.", source);
            }
        }

        /// <summary>The next time the clock in this zone shows RunAt, as UTC.</summary>
        public static DateTime NextRunUtc(DateTime nowUtc, TimeOnly runAt, TimeZoneInfo zone)
        {
            var nowLocal = TimeZoneInfo.ConvertTimeFromUtc(nowUtc, zone);
            var nextLocal = nowLocal.Date + runAt.ToTimeSpan();
            if (nextLocal <= nowLocal)
                nextLocal = nextLocal.AddDays(1);

            // If that time doesn't exist (clocks jump forward), run one hour later.
            if (zone.IsInvalidTime(nextLocal))
                nextLocal = nextLocal.AddHours(1);

            return TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(nextLocal, DateTimeKind.Unspecified), zone);
        }
    }
}
