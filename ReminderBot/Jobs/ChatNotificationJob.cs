using Quartz;
using ReminderBot.Services;
using Telegram.Bot.Types;

namespace ReminderBot.Jobs;

public sealed class ChatNotificationJob : IJob
{
    private readonly ChatRegistry _chatRegistry;
    private readonly Bot _bot;
    
    public ChatNotificationJob(ChatRegistry chatRegistry, Bot bot)
    {
        _chatRegistry = chatRegistry;
        _bot = bot;
    }
    
    public async Task Execute(IJobExecutionContext context)
    {
        var chats = _chatRegistry.EnumerateChats;

        foreach (Chat chat in chats)
        {
            await _bot.SendNotification(chat, DateTime.Now.DayOfWeek);
        }
    }
}