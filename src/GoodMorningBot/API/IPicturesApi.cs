using Refit;

namespace GoodMorningBot.API;

public interface IPicturesApi
{
    [Get("/api")]
    Task<ApiResponseModel> GetImages(ApiQuery query);
}