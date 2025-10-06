using Ejemplo2.Models;
using Ejemplo2.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Ejemplo2.Pages
{
    public class PeopleManagementModel : PageModel
    {
        private readonly StarWarsApiService _starWarsApiService;
        private readonly ILogger<PeopleManagementModel> _logger;

        public PeopleManagementModel(StarWarsApiService starWarsApiService, ILogger<PeopleManagementModel> logger)
        {
            _starWarsApiService = starWarsApiService;
            _logger = logger;
        }

        public List<Person> People { get; set; } = new List<Person>();
        public PersonResponse? PersonResponse { get; set; }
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
                    var searchResults = await _starWarsApiService.SearchPeopleAsync(SearchTerm);
                    People = searchResults;
                    PersonResponse = new PersonResponse
                    {
                        Results = searchResults,
                        Count = searchResults.Count
                    };
                    SuccessMessage = $"Found {searchResults.Count} characters matching '{SearchTerm}'";
                }
                else
                {
                    PersonResponse = await _starWarsApiService.GetPeopleAsync(page);
                    if (PersonResponse != null)
                    {
                        People = PersonResponse.Results;
                        TotalPages = (int)Math.Ceiling(PersonResponse.Count / 10.0);
                        SuccessMessage = $"Loaded {People.Count} characters from page {page}";
                    }
                }

                if (PersonResponse == null || !People.Any())
                {
                    ErrorMessage = "No data available from Star Wars API. Please try again later.";
                    _logger.LogWarning("No data received from Star Wars API");
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = "An error occurred while fetching data from the Star Wars API.";
                _logger.LogError(ex, "Error occurred while fetching people from Star Wars API");
            }

            return Page();
        }

        public async Task<IActionResult> OnGetDetailsAsync(int id)
        {
            try
            {
                var person = await _starWarsApiService.GetPersonAsync(id);
                if (person != null)
                {
                    SuccessMessage = $"Successfully retrieved details for {person.Name}";
                    return RedirectToPage("/PersonDetail", new { id = id });
                }
                else
                {
                    ErrorMessage = $"Character with ID {id} not found.";
                    return RedirectToPage();
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = "An error occurred while retrieving character details.";
                _logger.LogError(ex, $"Error occurred while fetching person {id}");
                return RedirectToPage();
            }
        }

        public IActionResult OnGetCreate()
        {
            ErrorMessage = "Create operation is not supported. The Star Wars API is read-only.";
            return RedirectToPage();
        }

        public IActionResult OnGetEdit(int id)
        {
            ErrorMessage = "Edit operation is not supported. The Star Wars API is read-only.";
            return RedirectToPage();
        }

        public IActionResult OnGetDelete(int id)
        {
            ErrorMessage = "Delete operation is not supported. The Star Wars API is read-only.";
            return RedirectToPage();
        }
    }
}