using Microsoft.EntityFrameworkCore;
using HallOfFame.Models;
using HallOfFame.Data;

namespace HallOfFame.Repositories
{
    public class PersonRepository : IPersonRepository
    {
        private readonly HallOfFameDbContext _context;

        public PersonRepository(HallOfFameDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        public async Task<List<Person>> GetAllPersonsAsync()
        {
            return await _context.Persons
                .AsNoTracking()
                .Where(p => p.IsActive)
                .Include(p => p.Skills)
                .OrderBy(p => p.Name)
                .ToListAsync();
        }

        public async Task<Person?> GetPersonByIdAsync(long id)
        {
            return await _context.Persons
                .AsNoTracking()
                .Include(p => p.Skills)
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
                .Include(p => p.Skills)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (existing == null) return null;

            existing.Name = person.Name;
            existing.DisplayName = person.DisplayName;
            existing.UpdatedAt = DateTime.UtcNow;
            existing.Skills.Clear();

            if (person.Skills != null)
            {
                foreach (var skill in person.Skills)
                {
                    skill.PersonId = id;
                    skill.CreatedAt = DateTime.UtcNow;
                    skill.UpdatedAt = DateTime.UtcNow;
                    existing.Skills.Add(skill);
                }
            }

            _context.Persons.Update(existing);
            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task<bool> DeletePersonAsync(long id)
        {
            var person = await _context.Persons.FindAsync(id);
            if (person == null) return false;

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
