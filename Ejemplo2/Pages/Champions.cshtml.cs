using Ejemplo2.Models;
using Ejemplo2.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Ejemplo2.Pages
{
    public class ChampionsModel : PageModel
    {
        private readonly LeagueOfLegendsApiService _lolApiService;
        private readonly ILogger<ChampionsModel> _logger;

        public ChampionsModel(LeagueOfLegendsApiService lolApiService, ILogger<ChampionsModel> logger)
        {
            _lolApiService = lolApiService;
            _logger = logger;
        }

        public ChampionListResponse? ChampionResponse { get; set; }
        public int CurrentPage { get; set; } = 1;
        
        [BindProperty(SupportsGet = true)]
        public string? SearchTerm { get; set; }

        public async Task<IActionResult> OnGetAsync(int page = 1)
        {
            CurrentPage = page;
            
            if (!string.IsNullOrEmpty(SearchTerm))
            {
                var searchResults = await _lolApiService.SearchChampionsAsync(SearchTerm);
                ChampionResponse = new ChampionListResponse
                {
                    Champions = searchResults,
                    Count = searchResults.Count
                };
            }
            else
            {
                ChampionResponse = await _lolApiService.GetChampionsAsync(page, 12);
            }

            if (ChampionResponse == null)
            {
                _logger.LogWarning("No data received from League of Legends API");
                ChampionResponse = new ChampionListResponse();
            }

            return Page();
        }
    }
}