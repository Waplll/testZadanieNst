using Microsoft.AspNetCore.Mvc;
using HallOfFame.DTOs;
using HallOfFame.Services;

namespace HallOfFame.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    [Produces("application/json")]
    public class PersonsController : ControllerBase
    {
        private readonly IPersonService _personService;
        private readonly ILogger<PersonsController> _logger;

        public PersonsController(IPersonService personService, ILogger<PersonsController> logger)
        {
            _personService = personService ?? throw new ArgumentNullException(nameof(personService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PersonResponseDto>>> GetAllPersons()
        {
            try
            {
                _logger.LogInformation("Request: Get all persons");
                var persons = await _personService.GetAllPersonsAsync();
                return Ok(persons);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all persons");
                return StatusCode(500, new ErrorResponseDto { StatusCode = 500, Message = "Error getting persons list", Details = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PersonResponseDto>> GetPersonById(long id)
        {
            try
            {
                if (id <= 0)
                {
                    _logger.LogWarning("Invalid ID: {Id}", id);
                    return BadRequest(new ErrorResponseDto { StatusCode = 400, Message = "ID must be a positive number" });
                }

                _logger.LogInformation("Request: Get person {Id}", id);
                var person = await _personService.GetPersonByIdAsync(id);
                return Ok(person);
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Person {Id} not found", id);
                return NotFound(new ErrorResponseDto { StatusCode = 404, Message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting person {Id}", id);
                return StatusCode(500, new ErrorResponseDto { StatusCode = 500, Message = "Error getting person", Details = ex.Message });
            }
        }

        [HttpPost]
        public async Task<ActionResult<PersonResponseDto>> CreatePerson([FromBody] PersonDto personDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Invalid data for creating person");
                    return BadRequest(new ErrorResponseDto { StatusCode = 400, Message = "Invalid person data" });
                }

                _logger.LogInformation("Request: Create person {Name}", personDto.Name);
                var createdPerson = await _personService.CreatePersonAsync(personDto);
                return CreatedAtAction(nameof(GetPersonById), new { id = createdPerson.Id }, createdPerson);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Validation error when creating person");
                return BadRequest(new ErrorResponseDto { StatusCode = 400, Message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating person");
                return StatusCode(500, new ErrorResponseDto { StatusCode = 500, Message = "Error creating person", Details = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<PersonResponseDto>> UpdatePerson(long id, [FromBody] PersonDto personDto)
        {
            try
            {
                if (id <= 0)
                {
                    _logger.LogWarning("Invalid ID for update: {Id}", id);
                    return BadRequest(new ErrorResponseDto { StatusCode = 400, Message = "ID must be a positive number" });
                }

                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Invalid data for updating person {Id}", id);
                    return BadRequest(new ErrorResponseDto { StatusCode = 400, Message = "Invalid person data" });
                }

                _logger.LogInformation("Request: Update person {Id}", id);
                var updatedPerson = await _personService.UpdatePersonAsync(id, personDto);
                return Ok(updatedPerson);
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Person {Id} not found for update", id);
                return NotFound(new ErrorResponseDto { StatusCode = 404, Message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning(ex, "Validation error updating person {Id}", id);
                return BadRequest(new ErrorResponseDto { StatusCode = 400, Message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating person {Id}", id);
                return StatusCode(500, new ErrorResponseDto { StatusCode = 500, Message = "Error updating person", Details = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePerson(long id)
        {
            try
            {
                if (id <= 0)
                {
                    _logger.LogWarning("Invalid ID for deletion: {Id}", id);
                    return BadRequest(new ErrorResponseDto { StatusCode = 400, Message = "ID must be a positive number" });
                }

                _logger.LogInformation("Request: Delete person {Id}", id);
                await _personService.DeletePersonAsync(id);
                return Ok(new { message = $"Person with ID {id} deleted successfully" });
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning(ex, "Person {Id} not found for deletion", id);
                return NotFound(new ErrorResponseDto { StatusCode = 404, Message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting person {Id}", id);
                return StatusCode(500, new ErrorResponseDto { StatusCode = 500, Message = "Error deleting person", Details = ex.Message });
            }
        }
    }
}
