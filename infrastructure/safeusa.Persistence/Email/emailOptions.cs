namespace safeusa.Persistence.Email
{
    /// <summary>appsettings.json → "Email". Put the password in User Secrets, never in appsettings.json.</summary>
    public class emailOptions
    {
        public const string Section = "Email";

        /// <summary>SMTP server, e.g. "smtp.gmail.com" or "smtp.sendgrid.net". Empty = don't send, only log (development).</summary>
        public string Host { get; set; } = "";
        public int Port { get; set; } = 587;
        /// <summary>True for port 587 (STARTTLS). For port 465 set false and UseSsl true.</summary>
        public bool UseStartTls { get; set; } = true;
        public bool UseSsl { get; set; } = false;
        public string UserName { get; set; } = "";
        public string Password { get; set; } = "";
        public string FromAddress { get; set; } = "";
        public string FromName { get; set; } = "SafeUSA";
    }
}
