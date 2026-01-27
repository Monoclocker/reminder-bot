using Refit;

namespace GoodMorningBot.API;

public class ApiQuery
{
    [AliasAs("q")]
    public string QueryText { get; init; }
    
    [AliasAs("key")]
    public string ApiKey { get; init; }
}