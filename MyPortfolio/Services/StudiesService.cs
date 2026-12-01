using System.Net.Http.Json;
using MyPortfolio.Models;

namespace MyPortfolio.Services;

public class StudiesService(HttpClient http, ILocalizationService localization) : IStudiesService
{
    public async Task<IReadOnlyList<Study>> GetStudiesAsync() =>
        await http.GetFromJsonAsync<List<Study>>($"data/{localization.CurrentLanguage}/studies.json") ?? [];

    public async Task<IReadOnlyList<Language>> GetLanguagesAsync() =>
        await http.GetFromJsonAsync<List<Language>>($"data/{localization.CurrentLanguage}/languages.json") ?? [];
}
