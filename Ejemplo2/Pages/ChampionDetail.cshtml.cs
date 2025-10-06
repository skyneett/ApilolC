using Ejemplo2.Models;
using Ejemplo2.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Ejemplo2.Pages
{
    public class ChampionDetailModel : PageModel
    {
        private readonly LeagueOfLegendsApiService _lolApiService;
        private readonly ILogger<ChampionDetailModel> _logger;

        public ChampionDetailModel(LeagueOfLegendsApiService lolApiService, ILogger<ChampionDetailModel> logger)
        {
            _lolApiService = lolApiService;
            _logger = logger;
        }

        public Champion? Champion { get; set; }
        public new bool NotFound { get; set; }

        public async Task<IActionResult> OnGetAsync(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                NotFound = true;
                return Page();
            }

            Champion = await _lolApiService.GetChampionAsync(id);
            
            if (Champion == null)
            {
                NotFound = true;
                _logger.LogWarning($"Champion with ID {id} not found");
            }

            return Page();
        }
    }
}