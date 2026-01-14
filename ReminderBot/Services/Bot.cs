using Microsoft.Extensions.Options;
using ReminderBot.Options;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace ReminderBot.Services;

public sealed class Bot : IAsyncDisposable, IHostedService
{
    private readonly TelegramBotClient _botClient;
    private readonly TimeOnly _timeOfNotification;
    private readonly string _template;
    private readonly ChatRegistry _chatRegistry;
    
    public Bot(
        IOptions<BotOptions> botOptions,
        IOptions<NotificationOptions> timeOptions,
        ChatRegistry chatRegistry,
        ILogger<Bot> logger)
    {
        _botClient = new TelegramBotClient(botOptions.Value.Token);

        logger.LogInformation("Bot initialized");
        
        _timeOfNotification = timeOptions.Value.Time;
        _template = timeOptions.Value.Template;

        _chatRegistry = chatRegistry;

        _botClient.OnMessage += HandleBotMessage;
    }

    private async Task HandleBotMessage(Message message, UpdateType updateType)
    {
        switch (message.Text)
        {
            case "/startGetTime":
                await _botClient.SendMessage(message.Chat, 
                    $"Теперь в этот чат будет приходить напоминание о дне недели в {_timeOfNotification}");
                _chatRegistry.RegisterChat(message.Chat);
                break;
            
            case "/stopGetTime":
                await _botClient.SendMessage(message.Chat,
                    $"Не буду слать чату напоминания о дне недели");
                _chatRegistry.RemoveChat(message.Chat);
                break;
        }
    }

    public async Task SendNotification(Chat chat, DayOfWeek dayOfWeek)
    {
        string dayOfWeekString = dayOfWeek switch
        {
            DayOfWeek.Monday => "Понедельник",
            DayOfWeek.Tuesday => "Вторник",
            DayOfWeek.Wednesday => "Среда",
            DayOfWeek.Thursday => "Четверг",
            DayOfWeek.Friday => "Пятница",
            DayOfWeek.Saturday => "Суббота",
            DayOfWeek.Sunday => "Воскресенье",
            _ => throw new ArgumentOutOfRangeException(nameof(dayOfWeek), dayOfWeek, null)
        };
        
        string message = _template.Replace("{{dayofweek}}", dayOfWeekString);
        
        await _botClient.SendMessage(chat.Id, message);
    }

    public async ValueTask DisposeAsync()
    {
        await _botClient.Close();
    }

    public Task StartAsync(CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}