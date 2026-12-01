using System.Net.Http.Json;

namespace MyPortfolio.Services;

public class LocalizationService(HttpClient http) : ILocalizationService
{
    private Dictionary<string, string> _texts = [];

    public string CurrentLanguage { get; private set; } = "en";

    public event Action? LanguageChanged;

    public async Task LoadAsync(string language)
    {
        _texts = await http.GetFromJsonAsync<Dictionary<string, string>>($"data/{language}/ui.json") ?? [];
        CurrentLanguage = language;
        LanguageChanged?.Invoke();
    }

    public string GetText(string key)
    {
        return _texts.GetValueOrDefault(key, key);
    }
}
