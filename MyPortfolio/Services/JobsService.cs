using System.Net.Http.Json;
using MyPortfolio.Models;

namespace MyPortfolio.Services;

public class JobsService(HttpClient http, ILocalizationService localization) : IJobsService
{
    public async Task<IReadOnlyList<Job>> GetJobsAsync() =>
        await http.GetFromJsonAsync<List<Job>>($"data/{localization.CurrentLanguage}/jobs.json") ?? [];
}
