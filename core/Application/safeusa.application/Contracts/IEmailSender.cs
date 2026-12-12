namespace safeusa.application.Contracts
{
    public class emailMessage
    {
        public string To { get; set; } = "";
        public string ToName { get; set; } = "";
        public string Subject { get; set; } = "";
        public string HtmlBody { get; set; } = "";
        public string TextBody { get; set; } = "";     // for mail apps that don't show HTML
    }

    /// <summary>Sends one email. The implementation (SMTP, or log-only in development) lives in Persistence.</summary>
    public interface IEmailSender
    {
        Task SendAsync(emailMessage message, CancellationToken ct = default);
    }
}
