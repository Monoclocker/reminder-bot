using Telegram.Bot.Types;

namespace ReminderBot.Services;

public sealed class ChatRegistry
{
    private readonly List<Chat> _chats = new();
    
    public void RegisterChat(Chat chat)
    {
        _chats.Add(chat);
    }

    public void RemoveChat(Chat chat)
    {
        var chatForRemove = _chats.FirstOrDefault(x => x.Id == chat.Id);

        if (chatForRemove is not null)
        {
            _chats.Remove(chatForRemove);
        }
    }
    
    public IEnumerable<Chat> EnumerateChats => _chats;
}