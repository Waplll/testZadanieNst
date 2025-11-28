using System.Text.Json;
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
        _logger.LogInformation("Getting all persons");
        var persons = await _repository.GetAllPersonsAsync();
        return persons.Select(MapToResponseDto).ToList();
    }

    public async Task<PersonResponseDto> GetPersonByIdAsync(long id)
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

    public async Task<PersonResponseDto> CreatePersonAsync(PersonDto personDto)
    {
        _logger.LogInformation("Creating new person: {PersonName}", personDto.Name);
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
        _logger.LogInformation("Person created with ID: {PersonId}", createdPerson.Id);
        return MapToResponseDto(createdPerson);
    }

    public async Task<PersonResponseDto> UpdatePersonAsync(long id, PersonDto personDto)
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
            Id = id,
            Name = personDto.Name.Trim(),
            DisplayName = string.IsNullOrWhiteSpace(personDto.DisplayName)
                ? personDto.Name.Trim()
                : personDto.DisplayName.Trim(),
            SkillsJson = SerializeSkills(personDto.Skills),
            UpdatedAt = DateTime.UtcNow
        };

        var updatedPerson = await _repository.UpdatePersonAsync(id, person);
        if (updatedPerson == null)
        {
            throw new InvalidOperationException("Failed to update person");
        }
        _logger.LogInformation("Person {PersonId} updated successfully", id);
        return MapToResponseDto(updatedPerson);
    }

    public async Task DeletePersonAsync(long id)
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

    private static void ValidatePersonDto(PersonDto personDto)
    {
        if (personDto == null)
            throw new ArgumentException("Person data cannot be empty");

        if (string.IsNullOrWhiteSpace(personDto.Name))
            throw new ArgumentException("Person name is required");

        if (personDto.Name.Length < 2 || personDto.Name.Length > 200)
            throw new ArgumentException("Name must be between 2 and 200 characters");

        if (personDto.Skills == null || personDto.Skills.Count == 0)
            throw new ArgumentException("At least one skill is required");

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

    private static PersonResponseDto MapToResponseDto(Person person)
    {
        var skills = DeserializeSkills(person.SkillsJson);
        return new PersonResponseDto
        {
            Id = person.Id,
            Name = person.Name,
            DisplayName = person.DisplayName,
            Skills = skills
        };
    }

    private static string SerializeSkills(ICollection<SkillDto> skills)
    {
        try
        {
            var options = new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };
            return JsonSerializer.Serialize(skills, options);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Failed to serialize skills", ex);
        }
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
        catch (Exception ex)
        {
            throw new InvalidOperationException("Failed to deserialize skills", ex);
        }
    }
}
}