using System.Net.Http.Json;
using MyPortfolio.Models;

namespace MyPortfolio.Services;

public class LifeService(HttpClient http, ILocalizationService localization) : ILifeService
{
    public async Task<IReadOnlyList<LifeChapter>> GetLifeChaptersAsync() =>
        await http.GetFromJsonAsync<List<LifeChapter>>($"data/{localization.CurrentLanguage}/life.json") ?? [];
}
