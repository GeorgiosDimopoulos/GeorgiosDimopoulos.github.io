namespace MyPortfolio.Services;

public interface ILocalizationService
{
    string CurrentLanguage { get; }
    event Action? LanguageChanged;
    string GetText(string key);
    Task LoadAsync(string language);
}
