using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using safeusa.application.Contracts;

namespace safeusa.Persistence.Email
{
    /// <summary>Sends email through an SMTP server with MailKit (works with Gmail, Outlook, SendGrid, Mailgun...).</summary>
    public class SmtpEmailSender : IEmailSender
    {
        private readonly emailOptions _options;

        public SmtpEmailSender(IOptions<emailOptions> options)
        {
            _options = options.Value;
        }

        public async Task SendAsync(emailMessage message, CancellationToken ct = default)
        {
            var mail = new MimeMessage();
            mail.From.Add(new MailboxAddress(_options.FromName, _options.FromAddress));
            mail.To.Add(new MailboxAddress(message.ToName, message.To));
            mail.Subject = message.Subject;
            mail.Body = new BodyBuilder { HtmlBody = message.HtmlBody, TextBody = message.TextBody }.ToMessageBody();

            var security = _options.UseSsl ? SecureSocketOptions.SslOnConnect
                         : _options.UseStartTls ? SecureSocketOptions.StartTls
                         : SecureSocketOptions.None;

            using var smtp = new SmtpClient();
            await smtp.ConnectAsync(_options.Host, _options.Port, security, ct);
            if (!string.IsNullOrEmpty(_options.UserName))
                await smtp.AuthenticateAsync(_options.UserName, _options.Password, ct);
            await smtp.SendAsync(mail, ct);
            await smtp.DisconnectAsync(true, ct);
        }
    }
}
