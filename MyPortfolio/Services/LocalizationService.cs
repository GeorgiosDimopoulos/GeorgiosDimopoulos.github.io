using System.Net.Http.Json;

namespace MyPortfolio.Services;

public class LocalizationService(HttpClient http) : ILocalizationService
{
    public string CurrentLanguage { get; private set; } = "en";

    public async Task LoadAsync(string language)
    {
        CurrentLanguage = language;
        var localizationData = await http.GetFromJsonAsync<Dictionary<string, string>>($"data/{language}/ui.json");
        
    }
}
