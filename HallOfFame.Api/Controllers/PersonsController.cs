using Microsoft.AspNetCore.Mvc;
using HallOfFame.Application.DTOs;
using HallOfFame.Application.Interfaces;

namespace HallOfFame.Api.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    [Produces("application/json")]
    public class PersonsController : ControllerBase
    {
        private readonly IPersonService _personService;

        public PersonsController(IPersonService personService)
        {
            _personService = personService;
        }

        /// <summary>
        /// Получить всех сотрудников
        /// </summary>
        /// <returns>Список сотрудников</returns>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<PersonResponseDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<PersonResponseDto>>> GetAllPersons()
        {
            var persons = await _personService.GetAllPersonsAsync();
            return Ok(persons);
        }

        /// <summary>
        /// Получить сотрудника по ID
        /// </summary>
        /// <param name="id">ID сотрудника</param>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(PersonResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PersonResponseDto>> GetPersonById(long id)
        {
            var person = await _personService.GetPersonByIdAsync(id);
            return Ok(person);
        }

        /// <summary>
        /// Создать нового сотрудника
        /// </summary>
        /// <param name="personDto">Данные сотрудника</param>
        [HttpPost]
        [ProducesResponseType(typeof(PersonResponseDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<PersonResponseDto>> CreatePerson([FromBody] PersonDto personDto)
        {
            var createdPerson = await _personService.CreatePersonAsync(personDto);
            return CreatedAtAction(nameof(GetPersonById), new { id = createdPerson.Id }, createdPerson);
        }

        /// <summary>
        /// Обновить данные сотрудника
        /// </summary>
        /// <param name="id">ID сотрудника</param>
        /// <param name="personDto">Новые данные</param>
        [HttpPut("{id}")]
        [ProducesResponseType(typeof(PersonResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<PersonResponseDto>> UpdatePerson(long id, [FromBody] PersonDto personDto)
        {
            var updatedPerson = await _personService.UpdatePersonAsync(id, personDto);
            return Ok(updatedPerson);
        }

        /// <summary>
        /// Удалить сотрудника
        /// </summary>
        /// <param name="id">ID сотрудника</param>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeletePerson(long id)
        {
            await _personService.DeletePersonAsync(id);
            return Ok();
        }
    }
}
