using Ejemplo2.Models;
using Ejemplo2.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Ejemplo2.Pages
{
    public class ChampionManagementModel : PageModel
    {
        private readonly LeagueOfLegendsApiService _lolApiService;
        private readonly ILogger<ChampionManagementModel> _logger;

        public ChampionManagementModel(LeagueOfLegendsApiService lolApiService, ILogger<ChampionManagementModel> logger)
        {
            _lolApiService = lolApiService;
            _logger = logger;
        }

        public List<Champion> Champions { get; set; } = new List<Champion>();
        public ChampionListResponse? ChampionResponse { get; set; }
        public int CurrentPage { get; set; } = 1;
        public int TotalPages { get; set; } = 1;
        
        [BindProperty(SupportsGet = true)]
        public string? SearchTerm { get; set; }

        [TempData]
        public string? ErrorMessage { get; set; }

        [TempData]
        public string? SuccessMessage { get; set; }

        public async Task<IActionResult> OnGetAsync(int page = 1)
        {
            CurrentPage = page;
            
            try
            {
                if (!string.IsNullOrEmpty(SearchTerm))
                {
                    var searchResults = await _lolApiService.SearchChampionsAsync(SearchTerm);
                    Champions = searchResults;
                    ChampionResponse = new ChampionListResponse
                    {
                        Champions = searchResults,
                        Count = searchResults.Count
                    };
                    SuccessMessage = $"Found {searchResults.Count} champions matching '{SearchTerm}'";
                }
                else
                {
                    ChampionResponse = await _lolApiService.GetChampionsAsync(page, 15);
                    if (ChampionResponse != null)
                    {
                        Champions = ChampionResponse.Champions;
                        TotalPages = (int)Math.Ceiling(ChampionResponse.Count / 15.0);
                        SuccessMessage = $"Loaded {Champions.Count} champions from page {page}";
                    }
                }

                if (ChampionResponse == null || !Champions.Any())
                {
                    ErrorMessage = "No data available from League of Legends API. Please try again later.";
                    _logger.LogWarning("No data received from League of Legends API");
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = "An error occurred while fetching data from the League of Legends API.";
                _logger.LogError(ex, "Error occurred while fetching champions from League of Legends API");
            }

            return Page();
        }

        public async Task<IActionResult> OnGetDetailsAsync(string id)
        {
            try
            {
                var champion = await _lolApiService.GetChampionAsync(id);
                if (champion != null)
                {
                    SuccessMessage = $"Successfully retrieved details for {champion.Name}";
                    return RedirectToPage("/ChampionDetail", new { id = id });
                }
                else
                {
                    ErrorMessage = $"Champion with ID {id} not found.";
                    return RedirectToPage();
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = "An error occurred while retrieving champion details.";
                _logger.LogError(ex, $"Error occurred while fetching champion {id}");
                return RedirectToPage();
            }
        }

        public IActionResult OnGetCreate()
        {
            ErrorMessage = "Create operation is not supported. The League of Legends API is read-only.";
            return RedirectToPage();
        }

        public IActionResult OnGetEdit(string id)
        {
            ErrorMessage = "Edit operation is not supported. The League of Legends API is read-only.";
            return RedirectToPage();
        }

        public IActionResult OnGetDelete(string id)
        {
            ErrorMessage = "Delete operation is not supported. The League of Legends API is read-only.";
            return RedirectToPage();
        }
    }
}