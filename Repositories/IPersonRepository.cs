using HallOfFame.Models;

namespace HallOfFame.Repositories
{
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