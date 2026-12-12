using MediatR;
using safeusa.application.Responses;

namespace safeusa.application.Feature.notificationFeature.request.Commands
{
    /// <summary>
    /// Email users about new recall matches (NotifiedAt is null) and due "remind me later" reminders.
    /// One email per user, listing all their recalls. Sent by the notification background job.
    /// </summary>
    public class sendRecallNotificationsCommand : IRequest<baseCommandResponse>
    {
        public string AppBaseUrl { get; set; } = "";   // for the "See details" link
        public int MaxMatchesPerRun { get; set; } = 500;
    }
}
