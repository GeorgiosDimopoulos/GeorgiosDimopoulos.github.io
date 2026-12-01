using System.Net.Http.Json;
using MyPortfolio.Models;

namespace MyPortfolio.Services;

public class PortfolioService(HttpClient http, ILocalizationService localization) : IPortfolioService
{
    public async Task<IReadOnlyList<Project>> GetProjectsAsync() =>
        await http.GetFromJsonAsync<List<Project>>($"data/{localization.CurrentLanguage}/projects.json") ?? [];

    public async Task<IReadOnlyList<TechEvent>> GetTechEventsAsync() =>
        await http.GetFromJsonAsync<List<TechEvent>>($"data/{localization.CurrentLanguage}/events.json") ?? [];
}
