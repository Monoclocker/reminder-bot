using GoodMorningBot.Attributes;
using GoodMorningBot.Services.Connections;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace GoodMorningBot.Handlers;

[BotCommand("/addChatToBroadcast")]
public sealed class StartReceivingUpdateHandler : IHandler
{
    private readonly IConnectionsStorage _connectionsStorage;
    private readonly ITelegramBotClient _telegramBotClient;

    public StartReceivingUpdateHandler(
        IConnectionsStorage connectionsStorage,
        ITelegramBotClient telegramBotClient)
    {
        _connectionsStorage = connectionsStorage;
        _telegramBotClient = telegramBotClient;
    }

    public async Task ExecuteAsync(Message message)
    {
        await _connectionsStorage.AddConnectionAsync(message.Chat.Id);

        await _telegramBotClient.SendMessage(message.Chat.Id,"Chat was added");
    }
}