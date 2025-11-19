using HallOfFame.DTOs;
using HallOfFame.Models;
using HallOfFame.Repositories;

namespace HallOfFame.Services
{
    public class PersonService : IPersonService
    {
        private readonly IPersonRepository _repository;
        private readonly ILogger<PersonService> _logger;

        public PersonService(IPersonRepository repository, ILogger<PersonService> logger)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task<IEnumerable<PersonResponseDto>> GetAllPersonsAsync()
        {
            try
            {
                _logger.LogInformation("Getting all persons");
                var persons = await _repository.GetAllPersonsAsync();
                return persons.Select(MapToResponseDto).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all persons");
                throw;
            }
        }

        public async Task<PersonResponseDto> GetPersonByIdAsync(long id)
        {
            try
            {
                _logger.LogInformation("Getting person {PersonId}", id);
                var person = await _repository.GetPersonByIdAsync(id);
                if (person == null)
                {
                    _logger.LogWarning("Person {PersonId} not found", id);
                    throw new KeyNotFoundException($"Person with ID {id} not found");
                }
                return MapToResponseDto(person);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting person {PersonId}", id);
                throw;
            }
        }

        public async Task<PersonResponseDto> CreatePersonAsync(PersonDto personDto)
        {
            try
            {
                _logger.LogInformation("Creating new person: {PersonName}", personDto.Name);
                ValidatePersonDto(personDto);

                var person = new Person
                {
                    Name = personDto.Name.Trim(),
                    DisplayName = personDto.DisplayName?.Trim() ?? personDto.Name.Trim(),
                    Skills = personDto.Skills?
                        .Select(s => new Skill { Name = s.Name.Trim(), Level = s.Level })
                        .ToList() ?? new List<Skill>()
                };

                var createdPerson = await _repository.CreatePersonAsync(person);
                _logger.LogInformation("Person created with ID: {PersonId}", createdPerson.Id);
                return MapToResponseDto(createdPerson);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating person");
                throw;
            }
        }

        public async Task<PersonResponseDto> UpdatePersonAsync(long id, PersonDto personDto)
        {
            try
            {
                _logger.LogInformation("Updating person {PersonId}", id);
                ValidatePersonDto(personDto);

                if (!await _repository.PersonExistsAsync(id))
                {
                    _logger.LogWarning("Person {PersonId} not found for update", id);
                    throw new KeyNotFoundException($"Person with ID {id} not found");
                }

                var person = new Person
                {
                    Name = personDto.Name.Trim(),
                    DisplayName = personDto.DisplayName?.Trim() ?? personDto.Name.Trim(),
                    Skills = personDto.Skills?
                        .Select(s => new Skill { Name = s.Name.Trim(), Level = s.Level })
                        .ToList() ?? new List<Skill>()
                };

                var updatedPerson = await _repository.UpdatePersonAsync(id, person);
                _logger.LogInformation("Person {PersonId} updated successfully", id);
                return MapToResponseDto(updatedPerson!);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating person {PersonId}", id);
                throw;
            }
        }

        public async Task DeletePersonAsync(long id)
        {
            try
            {
                _logger.LogInformation("Deleting person {PersonId}", id);
                var deleted = await _repository.DeletePersonAsync(id);
                if (!deleted)
                {
                    _logger.LogWarning("Person {PersonId} not found for deletion", id);
                    throw new KeyNotFoundException($"Person with ID {id} not found");
                }
                _logger.LogInformation("Person {PersonId} deleted successfully", id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting person {PersonId}", id);
                throw;
            }
        }

        private static void ValidatePersonDto(PersonDto personDto)
        {
            if (personDto == null)
                throw new ArgumentException("Person data cannot be empty");

            if (string.IsNullOrWhiteSpace(personDto.Name))
                throw new ArgumentException("Person name is required");

            if (personDto.Name.Length < 2 || personDto.Name.Length > 200)
                throw new ArgumentException("Name must be between 2 and 200 characters");

            if (personDto.Skills != null && personDto.Skills.Count > 0)
            {
                var skillNames = new HashSet<string>();
                foreach (var skill in personDto.Skills)
                {
                    if (string.IsNullOrWhiteSpace(skill.Name))
                        throw new ArgumentException("Skill name cannot be empty");
                    if (skill.Level < 1 || skill.Level > 10)
                        throw new ArgumentException("Skill level must be between 1 and 10");
                    if (!skillNames.Add(skill.Name.Trim().ToLower()))
                        throw new ArgumentException($"Skill '{skill.Name}' is specified multiple times");
                }
            }
        }

        private static PersonResponseDto MapToResponseDto(Person person)
        {
            return new PersonResponseDto
            {
                Id = person.Id,
                Name = person.Name,
                DisplayName = person.DisplayName,
                Skills = person.Skills.Select(s => new SkillDto { Name = s.Name, Level = s.Level }).ToList(),
                CreatedAt = person.CreatedAt,
                UpdatedAt = person.UpdatedAt,
                IsActive = person.IsActive
            };
        }
    }
}
