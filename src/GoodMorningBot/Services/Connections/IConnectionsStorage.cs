namespace GoodMorningBot.Services.Connections;

public interface IConnectionsStorage
{
    Task<IEnumerable<long>> GetConnectionsAsync();
    Task AddConnectionAsync(long chatId);
    Task RemoveConnectionAsync(long chatId);
}