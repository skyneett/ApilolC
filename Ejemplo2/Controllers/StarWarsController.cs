using Ejemplo2.Models;
using Ejemplo2.Services;
using Microsoft.AspNetCore.Mvc;

namespace Ejemplo2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StarWarsController : ControllerBase
    {
        private readonly StarWarsApiService _starWarsApiService;
        private readonly ILogger<StarWarsController> _logger;

        public StarWarsController(StarWarsApiService starWarsApiService, ILogger<StarWarsController> logger)
        {
            _starWarsApiService = starWarsApiService;
            _logger = logger;
        }

        /// <summary>
        /// Get all people from Star Wars API with pagination
        /// </summary>
        /// <param name="page">Page number (default: 1)</param>
        /// <returns>List of Star Wars characters</returns>
        [HttpGet("people")]
        public async Task<ActionResult<PersonResponse>> GetPeople(int page = 1)
        {
            try
            {
                var result = await _starWarsApiService.GetPeopleAsync(page);
                
                if (result == null)
                {
                    return NotFound("No data available from Star Wars API");
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching people");
                return StatusCode(500, "Internal server error occurred while fetching data");
            }
        }

        /// <summary>
        /// Get a specific person by ID
        /// </summary>
        /// <param name="id">Person ID</param>
        /// <returns>Star Wars character details</returns>
        [HttpGet("people/{id}")]
        public async Task<ActionResult<Person>> GetPerson(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest("Invalid person ID");
                }

                var result = await _starWarsApiService.GetPersonAsync(id);
                
                if (result == null)
                {
                    return NotFound($"Person with ID {id} not found");
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error occurred while fetching person {id}");
                return StatusCode(500, "Internal server error occurred while fetching data");
            }
        }

        /// <summary>
        /// Search for people by name or keyword
        /// </summary>
        /// <param name="query">Search term</param>
        /// <returns>List of matching Star Wars characters</returns>
        [HttpGet("people/search")]
        public async Task<ActionResult<List<Person>>> SearchPeople([FromQuery] string query)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(query))
                {
                    return BadRequest("Search query cannot be empty");
                }

                var result = await _starWarsApiService.SearchPeopleAsync(query);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error occurred while searching for '{query}'");
                return StatusCode(500, "Internal server error occurred while searching");
            }
        }
    }
}