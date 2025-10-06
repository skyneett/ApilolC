using Ejemplo2.Models;
using Ejemplo2.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Ejemplo2.Pages
{
    public class PeopleModel : PageModel
    {
        private readonly StarWarsApiService _starWarsApiService;
        private readonly ILogger<PeopleModel> _logger;

        public PeopleModel(StarWarsApiService starWarsApiService, ILogger<PeopleModel> logger)
        {
            _starWarsApiService = starWarsApiService;
            _logger = logger;
        }

        public PersonResponse? PersonResponse { get; set; }
        public int CurrentPage { get; set; } = 1;
        
        [BindProperty(SupportsGet = true)]
        public string? SearchTerm { get; set; }

        public async Task<IActionResult> OnGetAsync(int page = 1)
        {
            CurrentPage = page;
            
            if (!string.IsNullOrEmpty(SearchTerm))
            {
                var searchResults = await _starWarsApiService.SearchPeopleAsync(SearchTerm);
                PersonResponse = new PersonResponse
                {
                    Results = searchResults,
                    Count = searchResults.Count
                };
            }
            else
            {
                PersonResponse = await _starWarsApiService.GetPeopleAsync(page);
            }

            if (PersonResponse == null)
            {
                _logger.LogWarning("No data received from Star Wars API");
                PersonResponse = new PersonResponse();
            }

            return Page();
        }
    }
}