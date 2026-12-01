namespace MyPortfolio.Services;

public interface ILocalizationService
{
    string CurrentLanguage { get; }
    string GetText(string key);
    Task LoadAsync(string language);
}
