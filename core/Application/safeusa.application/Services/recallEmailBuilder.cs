using System.Net;
using System.Text;
using safeusa.application.Contracts;
using safeusa.domain;
using safeusa.domain.enums;

namespace safeusa.application.Services
{
    /// <summary>Writes the recall emails (HTML + plain text). All text from the database is HTML-encoded.</summary>
    public class recallEmailBuilder
    {
        public emailMessage NewRecalls(User user, IReadOnlyList<RecallMatch> matches, string appBaseUrl) =>
            Build(user, matches, appBaseUrl,
                subject: matches.Count == 1
                    ? $"Recall alert: your {matches[0].Item.Name} may be affected"
                    : $"Recall alert: {matches.Count} of your items may be affected",
                intro: matches.Count == 1
                    ? "A safety recall was found for one of your items."
                    : $"Safety recalls were found for {matches.Count} of your items.");

        public emailMessage Reminders(User user, IReadOnlyList<RecallMatch> matches, string appBaseUrl) =>
            Build(user, matches, appBaseUrl,
                subject: matches.Count == 1
                    ? $"Reminder: open recall on your {matches[0].Item.Name}"
                    : $"Reminder: {matches.Count} open recalls on your items",
                intro: "You asked us to remind you about these recalls. They are still open.");

        private static emailMessage Build(User user, IReadOnlyList<RecallMatch> matches, string appBaseUrl,
            string subject, string intro)
        {
            var baseUrl = appBaseUrl.TrimEnd('/');
            var name = string.IsNullOrWhiteSpace(user.Name) ? "there" : user.Name;
            var html = new StringBuilder();
            var text = new StringBuilder();

            html.Append("<div style=\"font-family:Arial,sans-serif;max-width:600px;color:#222\">");
            html.Append($"<p>Hi {E(name)},</p><p>{E(intro)}</p>");
            text.AppendLine($"Hi {name},").AppendLine().AppendLine(intro).AppendLine();

            foreach (var m in matches.OrderByDescending(m => m.Recall.RiskLevel))
            {
                var r = m.Recall;
                var link = $"{baseUrl}/recalls/{m.PublicId}";
                var certainty = m.IsConfirmed ? "Your item matches this recall." : "Your item may be affected. Please check the details.";

                html.Append("<div style=\"border:1px solid #ddd;border-left:4px solid ")
                    .Append(r.RiskLevel == RiskLevel.Serious ? "#c62828" : "#ef6c00")
                    .Append(";padding:12px 16px;margin:16px 0\">");
                html.Append($"<p style=\"margin:0 0 4px\"><b>{E(m.Item.Name)}</b></p>");
                html.Append($"<p style=\"margin:0 0 8px\">{E(r.Title)}</p>");
                html.Append($"<p style=\"margin:0 0 8px;color:#555\">{E(certainty)}</p>");
                if (!string.IsNullOrWhiteSpace(r.Hazard)) html.Append($"<p style=\"margin:0 0 4px\"><b>The risk:</b> {E(r.Hazard)}</p>");
                if (!string.IsNullOrWhiteSpace(r.ConsumerAction)) html.Append($"<p style=\"margin:0 0 4px\"><b>What to do:</b> {E(r.ConsumerAction)}</p>");
                if (!string.IsNullOrWhiteSpace(r.Remedy)) html.Append($"<p style=\"margin:0 0 8px\"><b>The fix:</b> {E(r.Remedy)}</p>");
                html.Append($"<p style=\"margin:0\"><a href=\"{E(link)}\">See details</a>");
                if (!string.IsNullOrWhiteSpace(r.SourceUrl)) html.Append($" · <a href=\"{E(r.SourceUrl)}\">Official notice</a>");
                html.Append("</p></div>");

                text.AppendLine($"* {m.Item.Name}: {r.Title}").AppendLine($"  {certainty}");
                if (!string.IsNullOrWhiteSpace(r.Hazard)) text.AppendLine($"  The risk: {r.Hazard}");
                if (!string.IsNullOrWhiteSpace(r.ConsumerAction)) text.AppendLine($"  What to do: {r.ConsumerAction}");
                if (!string.IsNullOrWhiteSpace(r.Remedy)) text.AppendLine($"  The fix: {r.Remedy}");
                text.AppendLine($"  Details: {link}").AppendLine();
            }

            const string footer = "Recall repairs are free. When yours is done, mark it as fixed in the app so we stop reminding you.";
            html.Append($"<p style=\"color:#555\">{E(footer)}</p><p>SafeUSA</p></div>");
            text.AppendLine(footer).AppendLine().AppendLine("SafeUSA");

            return new emailMessage
            {
                To = user.Email!,
                ToName = $"{user.Name} {user.family}".Trim(),
                Subject = subject,
                HtmlBody = html.ToString(),
                TextBody = text.ToString()
            };
        }

        private static string E(string s) => WebUtility.HtmlEncode(s);
    }
}
