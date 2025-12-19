using HallOfFame.Domain.Models;

namespace HallOfFame.Domain.Interfaces
{
    /// <summary>
    /// Интерфейс репозитория для работы с сотрудниками
    /// </summary>
    public interface IPersonRepository
    {
        Task<List<Person>> GetAllPersonsAsync();
        Task<Person?> GetPersonByIdAsync(long id);
        Task<Person> CreatePersonAsync(Person person);
        Task<Person?> UpdatePersonAsync(long id, Person person);
        Task<bool> DeletePersonAsync(long id);
        Task<bool> PersonExistsAsync(long id);
    }
}