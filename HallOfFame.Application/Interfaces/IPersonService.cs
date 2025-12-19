using HallOfFame.Application.DTOs;

namespace HallOfFame.Application.Interfaces
{
    /// <summary>
    /// Интерфейс сервиса бизнес-логики сотрудников
    /// </summary>
    public interface IPersonService
    {
        Task<IEnumerable<PersonResponseDto>> GetAllPersonsAsync();
        Task<PersonResponseDto> GetPersonByIdAsync(long id);
        Task<PersonResponseDto> CreatePersonAsync(PersonDto personDto);
        Task<PersonResponseDto> UpdatePersonAsync(long id, PersonDto personDto);
        Task DeletePersonAsync(long id);
    }
}