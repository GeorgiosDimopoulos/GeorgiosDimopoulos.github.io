namespace MyPortfolio.Services;

public interface ILocalizationService
{
    public string CurrentLanguage { get; }
    Task LoadAsync(string language);
}
