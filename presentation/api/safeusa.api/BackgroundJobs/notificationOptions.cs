namespace safeusa.api.BackgroundJobs
{
    /// <summary>appsettings.json → "Notifications".</summary>
    public class notificationOptions
    {
        public const string Section = "Notifications";

        public bool Enabled { get; set; } = true;

        /// <summary>How often to look for new matches and due reminders.</summary>
        public int IntervalMinutes { get; set; } = 5;

        /// <summary>Your app's address, for the "See details" link in the email.</summary>
        public string AppBaseUrl { get; set; } = "https://localhost:5001";
    }
}
