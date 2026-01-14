namespace ReminderBot.Options;

public sealed class NotificationOptions
{
    public TimeOnly Time { get; init; }
    public required string Template { get; init; }
}