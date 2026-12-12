using Microsoft.Extensions.Logging;
using safeusa.application.Contracts;

namespace safeusa.Persistence.Email
{
    /// <summary>Development: writes the email to the log instead of sending it. Used when Email:Host is empty.</summary>
    public class LogEmailSender : IEmailSender
    {
        private readonly ILogger<LogEmailSender> _log;

        public LogEmailSender(ILogger<LogEmailSender> log)
        {
            _log = log;
        }

        public Task SendAsync(emailMessage message, CancellationToken ct = default)
        {
            _log.LogInformation("EMAIL (not sent, Email:Host is empty) to {To}: {Subject}\n{Body}",
                message.To, message.Subject, message.TextBody);
            return Task.CompletedTask;
        }
    }
}
