using System.Text.Json;
using HallOfFame.Application.DTOs;
using HallOfFame.Application.Interfaces;
using HallOfFame.Domain.Exceptions;
using HallOfFame.Domain.Interfaces;
using HallOfFame.Domain.Models;
using Microsoft.Extensions.Logging;

namespace HallOfFame.Application.Services
{
    /// <summary>
    /// Реализация сервиса управления сотрудниками
    /// </summary>
    public class PersonService : IPersonService
    {
        private readonly IPersonRepository _repository;
        private readonly ILogger<PersonService> _logger;

        public PersonService(IPersonRepository repository, ILogger<PersonService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        /// <inheritdoc />
        public async Task<IEnumerable<PersonResponseDto>> GetAllPersonsAsync()
        {
            _logger.LogInformation("Запрос всех сотрудников");
            var persons = await _repository.GetAllPersonsAsync();
            return persons.Select(MapToResponseDto).ToList();
        }

        /// <inheritdoc />
        public async Task<PersonResponseDto> GetPersonByIdAsync(long id)
        {
            _logger.LogInformation("Запрос сотрудника с ID {Id}", id);
            var person = await _repository.GetPersonByIdAsync(id);
            
            if (person == null)
            {
                _logger.LogWarning("Сотрудник {Id} не найден", id);
                throw new PersonNotFoundException(id);
            }
            
            return MapToResponseDto(person);
        }

        /// <inheritdoc />
        public async Task<PersonResponseDto> CreatePersonAsync(PersonDto personDto)
        {
            ValidatePersonDto(personDto);

            var person = new Person
            {
                Name = personDto.Name.Trim(),
                DisplayName = string.IsNullOrWhiteSpace(personDto.DisplayName)
                    ? personDto.Name.Trim()
                    : personDto.DisplayName.Trim(),
                SkillsJson = SerializeSkills(personDto.Skills),
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                IsActive = true
            };

            var createdPerson = await _repository.CreatePersonAsync(person);
            return MapToResponseDto(createdPerson);
        }

        /// <inheritdoc />
        public async Task<PersonResponseDto> UpdatePersonAsync(long id, PersonDto personDto)
        {
            ValidatePersonDto(personDto);

            if (!await _repository.PersonExistsAsync(id))
            {
                throw new PersonNotFoundException(id);
            }

            var person = new Person
            {
                Name = personDto.Name.Trim(),
                DisplayName = string.IsNullOrWhiteSpace(personDto.DisplayName)
                    ? personDto.Name.Trim()
                    : personDto.DisplayName.Trim(),
                SkillsJson = SerializeSkills(personDto.Skills),
                UpdatedAt = DateTime.UtcNow
            };

            var updatedPerson = await _repository.UpdatePersonAsync(id, person);

            if (updatedPerson == null) throw new PersonNotFoundException(id);

            return MapToResponseDto(updatedPerson);
        }

        /// <inheritdoc />
        public async Task DeletePersonAsync(long id)
        {
            var isDeleted = await _repository.DeletePersonAsync(id);
            if (!isDeleted)
            {
                throw new PersonNotFoundException(id);
            }
        }

        private static void ValidatePersonDto(PersonDto personDto)
        {
            if (personDto == null)
                throw new InvalidPersonDataException("Данные сотрудника не могут быть пустыми");

            var skillNames = new HashSet<string>();
            foreach (var skill in personDto.Skills)
            {
                if (!skillNames.Add(skill.Name.Trim().ToLower()))
                    throw new InvalidPersonDataException($"Навык '{skill.Name}' указан несколько раз");
            }
        }

        private static PersonResponseDto MapToResponseDto(Person person)
        {
            return new PersonResponseDto
            {
                Id = person.Id,
                Name = person.Name,
                DisplayName = person.DisplayName,
                Skills = DeserializeSkills(person.SkillsJson)
            };
        }

        private static string SerializeSkills(ICollection<SkillDto> skills)
        {
            var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
            return JsonSerializer.Serialize(skills, options);
        }

        private static List<SkillDto> DeserializeSkills(string skillsJson)
        {
            if (string.IsNullOrEmpty(skillsJson) || skillsJson == "[]")
                return new List<SkillDto>();

            try
            {
                var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
                return JsonSerializer.Deserialize<List<SkillDto>>(skillsJson, options) ?? new List<SkillDto>();
            }
            catch
            {
                return new List<SkillDto>();
            }
        }
    }
}
