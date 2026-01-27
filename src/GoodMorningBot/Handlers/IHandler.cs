using Telegram.Bot.Types;

namespace GoodMorningBot.Handlers;

public interface IHandler
{
    Task ExecuteAsync(Message message);
}