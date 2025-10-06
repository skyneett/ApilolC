using Ejemplo2.Models;
using Ejemplo2.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Ejemplo2.Pages
{
    public class PersonDetailModel : PageModel
    {
        private readonly StarWarsApiService _starWarsApiService;
        private readonly ILogger<PersonDetailModel> _logger;

        public PersonDetailModel(StarWarsApiService starWarsApiService, ILogger<PersonDetailModel> logger)
        {
            _starWarsApiService = starWarsApiService;
            _logger = logger;
        }

        public Person? Person { get; set; }
        public new bool NotFound { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            if (id <= 0)
            {
                NotFound = true;
                return Page();
            }

            Person = await _starWarsApiService.GetPersonAsync(id);
            
            if (Person == null)
            {
                NotFound = true;
                _logger.LogWarning($"Person with ID {id} not found");
            }

            return Page();
        }
    }
}