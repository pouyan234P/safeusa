namespace safeusa.api.BackgroundJobs
{
    /// <summary>Settings from appsettings.json, section "RecallSync".</summary>
    public class recallSyncOptions
    {
        public const string Section = "RecallSync";

        /// <summary>Turn the nightly job on or off.</summary>
        public bool Enabled { get; set; } = true;

        /// <summary>Time of day to run, in TimeZoneId. "03:00" = 3 AM.</summary>
        public TimeOnly RunAt { get; set; } = new(3, 0);

        /// <summary>For example "America/New_York" or "UTC".</summary>
        public string TimeZoneId { get; set; } = "UTC";

        /// <summary>Also run once right after the app starts (handy while testing).</summary>
        public bool RunOnStartup { get; set; } = false;
    }
}
