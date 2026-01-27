using Telegram.Bot;

namespace GoodMorningBot;

public sealed class Worker : IHostedService
{
    private readonly TelegramBotClient _botClient;

    public Worker(TelegramBotClient botClient, I)
    {
        _botClient = botClient;
    }


    public Task StartAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    public async Task StopAsync(CancellationToken cancellationToken)
    {
        await _botClient.Close(cancellationToken: cancellationToken);
    }
}