using Ejemplo2.Models;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using System.Text.Json;

namespace Ejemplo2.Services
{
    public class LeagueOfLegendsApiService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<LeagueOfLegendsApiService> _logger;
        private readonly LeagueOfLegendsApiSettings _apiSettings;
        private readonly IMemoryCache _cache;
        private const string AllChampionsCacheKey = "AllChampions";

        public LeagueOfLegendsApiService(
            HttpClient httpClient, 
            ILogger<LeagueOfLegendsApiService> logger, 
            IOptions<LeagueOfLegendsApiSettings> apiSettings,
            IMemoryCache cache)
        {
            _httpClient = httpClient;
            _logger = logger;
            _apiSettings = apiSettings.Value;
            _cache = cache;
        }

        private string GetFullApiUrl()
        {
            return $"{_apiSettings.BaseUrl}{_apiSettings.Version}/data/{_apiSettings.Language}/{_apiSettings.ChampionJsonFile}";
        }

        private async Task<List<Champion>> GetAllChampionsFromCacheOrApiAsync()
        {
            if (!_cache.TryGetValue(AllChampionsCacheKey, out List<Champion>? champions))
            {
                _logger.LogInformation("Cache miss. Fetching champions from API.");
                try
                {
                    var response = await _httpClient.GetAsync(GetFullApiUrl());
                    if (response.IsSuccessStatusCode)
                    {
                        var json = await response.Content.ReadAsStringAsync();
                        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                        var championResponse = JsonSerializer.Deserialize<ChampionResponse>(json, options);

                        champions = championResponse?.Data?.Values.OrderBy(c => c.Name).ToList() ?? new List<Champion>();

                        var cacheEntryOptions = new MemoryCacheEntryOptions()
                            .SetAbsoluteExpiration(TimeSpan.FromHours(1)); // Cache for 1 hour

                        _cache.Set(AllChampionsCacheKey, champions, cacheEntryOptions);
                    }
                    else
                    {
                        _logger.LogError($"Error fetching champions from API: {response.StatusCode}");
                        champions = new List<Champion>();
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "An exception occurred while fetching champions from API.");
                    champions = new List<Champion>();
                }
            }
            else
            {
                _logger.LogInformation("Cache hit. Returning champions from cache.");
            }
            return champions ?? new List<Champion>();
        }

        public async Task<ChampionListResponse?> GetChampionsAsync(int page = 1, int pageSize = 12)
        {
            var allChampions = await GetAllChampionsFromCacheOrApiAsync();
            if (!allChampions.Any())
            {
                return null;
            }

            var totalCount = allChampions.Count;
            var skip = (page - 1) * pageSize;
            var pagedChampions = allChampions.Skip(skip).Take(pageSize).ToList();

            return new ChampionListResponse
            {
                Champions = pagedChampions,
                Count = totalCount,
                Next = skip + pageSize < totalCount ? $"page={page + 1}" : null,
                Previous = page > 1 ? $"page={page - 1}" : null
            };
        }

        public async Task<Champion?> GetChampionAsync(string championId)
        {
            var allChampions = await GetAllChampionsFromCacheOrApiAsync();
            return allChampions.FirstOrDefault(c => 
                c.Id.Equals(championId, StringComparison.OrdinalIgnoreCase) ||
                c.Key.Equals(championId, StringComparison.OrdinalIgnoreCase));
        }

        public async Task<List<Champion>> SearchChampionsAsync(string searchTerm)
        {
            var allChampions = await GetAllChampionsFromCacheOrApiAsync();
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return allChampions;
            }

            return allChampions
                .Where(c => c.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                           c.Title.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                           c.Tags.Any(tag => tag.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)))
                .ToList(); // The list is already ordered from the cache
        }

        public string GetChampionImageUrl(Champion champion)
        {
            return $"{_apiSettings.BaseUrl}{_apiSettings.Version}/img/champion/{champion.Image.Full}";
        }

        public string GetChampionSplashUrl(Champion champion)
        {
            return $"{_apiSettings.BaseUrl}img/champion/splash/{champion.Id}_0.jpg";
        }
    }
}