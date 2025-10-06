using Ejemplo2.Models;
using System.Text.Json;

namespace Ejemplo2.Services
{
    public class StarWarsApiService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<StarWarsApiService> _logger;

        public StarWarsApiService(HttpClient httpClient, ILogger<StarWarsApiService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<PersonResponse?> GetPeopleAsync(int page = 1)
        {
            try
            {
                var response = await _httpClient.GetAsync($"people/?page={page}");
                
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var options = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    };
                    return JsonSerializer.Deserialize<PersonResponse>(json, options);
                }
                else
                {
                    _logger.LogError($"Error fetching people: {response.StatusCode}");
                    return null;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching people from Star Wars API");
                return null;
            }
        }

        public async Task<Person?> GetPersonAsync(int id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"people/{id}/");
                
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var options = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    };
                    return JsonSerializer.Deserialize<Person>(json, options);
                }
                else
                {
                    _logger.LogError($"Error fetching person {id}: {response.StatusCode}");
                    return null;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error occurred while fetching person {id} from Star Wars API");
                return null;
            }
        }

        public async Task<List<Person>> SearchPeopleAsync(string searchTerm)
        {
            try
            {
                var response = await _httpClient.GetAsync($"people/?search={Uri.EscapeDataString(searchTerm)}");
                
                if (response.IsSuccessStatusCode)
                {
                    var json = await response.Content.ReadAsStringAsync();
                    var options = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    };
                    var result = JsonSerializer.Deserialize<PersonResponse>(json, options);
                    return result?.Results ?? new List<Person>();
                }
                else
                {
                    _logger.LogError($"Error searching people: {response.StatusCode}");
                    return new List<Person>();
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while searching people from Star Wars API");
                return new List<Person>();
            }
        }
    }
}