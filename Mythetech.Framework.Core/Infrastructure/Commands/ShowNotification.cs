namespace Mythetech.Framework.Infrastructure.Commands;

/// <summary>
/// Command message to show a notification, whichever UI the app uses.
/// </summary>
/// <param name="Message">The notification message to display</param>
/// <param name="Severity">The severity level of the notification</param>
public record ShowNotification(string Message, NotificationSeverity Severity = NotificationSeverity.Info);
