namespace GoodMorningBot.Attributes;

public sealed class BotCommandAttribute : Attribute
{
    public string CommandName { get; }

    public BotCommandAttribute(string commandName)
    {
        CommandName = commandName;
    }
}