using MediatR;
using safeusa.application.Contracts;
using safeusa.application.Feature.notificationFeature.request.Commands;
using safeusa.application.IRepository;
using safeusa.application.Responses;
using safeusa.application.Services;
using safeusa.domain;

namespace safeusa.application.Feature.notificationFeature.handle.Commands
{
    public class sendRecallNotificationsCommandHandler : IRequestHandler<sendRecallNotificationsCommand, baseCommandResponse>
    {
        private readonly IRecallmatchRepository _matches;
        private readonly IEmailSender _email;
        private readonly recallEmailBuilder _builder;

        public sendRecallNotificationsCommandHandler(IRecallmatchRepository matches, IEmailSender email, recallEmailBuilder builder)
        {
            _matches = matches;
            _email = email;
            _builder = builder;
        }

        public async Task<baseCommandResponse> Handle(sendRecallNotificationsCommand request, CancellationToken cancellationToken)
        {
            var response = new baseCommandResponse { Success = true };
            var now = DateTime.UtcNow;
            int alertEmails = 0, reminderEmails = 0;

            // 1. New matches the user hasn't been told about.
            var newMatches = await _matches.getUnnotified(request.MaxMatchesPerRun);
            foreach (var group in newMatches.GroupBy(m => m.Item.User))
            {
                var list = group.ToList();
                if (await TrySend(_builder.NewRecalls(group.Key, list, request.AppBaseUrl), response, cancellationToken))
                {
                    foreach (var m in list) m.NotifiedAt = now;     // rule: each alert is sent only once
                    await _matches.save();                          // save per user, so a later failure can't resend this
                    alertEmails++;
                }
            }

            // 2. "Remind me later" reminders that are due.
            var due = await _matches.getDueReminders(now, request.MaxMatchesPerRun);
            foreach (var group in due.GroupBy(m => m.Item.User))
            {
                var list = group.ToList();
                if (await TrySend(_builder.Reminders(group.Key, list, request.AppBaseUrl), response, cancellationToken))
                {
                    foreach (var m in list) m.RemindAt = null;      // one reminder per request
                    await _matches.save();
                    reminderEmails++;
                }
            }

            response.Message = $"{alertEmails} alert email(s), {reminderEmails} reminder email(s) sent.";
            return response;
        }

        // A failed email stays unsent (NotifiedAt / RemindAt unchanged), so the next run tries again.
        private async Task<bool> TrySend(emailMessage message, baseCommandResponse response, CancellationToken ct)
        {
            try
            {
                await _email.SendAsync(message, ct);
                return true;
            }
            catch (Exception e) when (e is not OperationCanceledException)
            {
                response.Errors.Add($"Email to user failed: {e.Message}");
                return false;
            }
        }
    }
}
