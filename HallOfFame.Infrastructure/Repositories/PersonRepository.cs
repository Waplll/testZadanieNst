using Microsoft.EntityFrameworkCore;
using HallOfFame.Domain.Interfaces;
using HallOfFame.Domain.Models;
using HallOfFame.Infrastructure.Data;

namespace HallOfFame.Infrastructure.Repositories
{
    /// <summary>
    /// Реализация репозитория сотрудников на EF Core
    /// </summary>
    public class PersonRepository : IPersonRepository
    {
        private readonly HallOfFameDbContext _context;

        public PersonRepository(HallOfFameDbContext context)
        {
            _context = context;
        }

        public async Task<List<Person>> GetAllPersonsAsync()
        {
            return await _context.Persons
                .AsNoTracking()
                .Where(p => p.IsActive)
                .OrderBy(p => p.Name)
                .ToListAsync();
        }

        public async Task<Person?> GetPersonByIdAsync(long id)
        {
            return await _context.Persons
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id && p.IsActive);
        }

        public async Task<Person> CreatePersonAsync(Person person)
        {

            person.CreatedAt = DateTime.UtcNow;
            person.UpdatedAt = DateTime.UtcNow;
            person.IsActive = true;
            
            _context.Persons.Add(person);
            await _context.SaveChangesAsync();
            return person;
        }

        public async Task<Person?> UpdatePersonAsync(long id, Person person)
        {
            var existing = await _context.Persons
                .FirstOrDefaultAsync(p => p.Id == id && p.IsActive);

            if (existing == null)
                return null;

            existing.Name = person.Name;
            existing.DisplayName = person.DisplayName;
            existing.SkillsJson = person.SkillsJson;
            existing.UpdatedAt = DateTime.UtcNow;

            _context.Persons.Update(existing);
            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeletePersonAsync(long id)
        {
            var person = await _context.Persons.FirstOrDefaultAsync(p => p.Id == id);

            if (person == null || !person.IsActive)
                return false;

            person.IsActive = false;
            person.UpdatedAt = DateTime.UtcNow;
            
            _context.Persons.Update(person);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> PersonExistsAsync(long id)
        {
            return await _context.Persons.AnyAsync(p => p.Id == id && p.IsActive);
        }
    }
}
