using Microsoft.EntityFrameworkCore;
using HallOfFame.Models;

namespace HallOfFame.Data
{
    public class HallOfFameDbContext : DbContext
    {
        public HallOfFameDbContext(DbContextOptions<HallOfFameDbContext> options) 
            : base(options) { }

        public DbSet<Person> Persons { get; set; } = null!;
        public DbSet<Skill> Skills { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Person>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(200);
                entity.Property(e => e.DisplayName).HasMaxLength(200);
                entity.HasMany(e => e.Skills)
                    .WithOne(s => s.Person)
                    .HasForeignKey(s => s.PersonId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Skill>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Level).IsRequired();
            });

            SeedData(modelBuilder);
        }

        private static void SeedData(ModelBuilder modelBuilder)
        {
            var person1 = new Person { Id = 1, Name = "Иван Петров", DisplayName = "Ivan Petrov", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, IsActive = true };
            var person2 = new Person { Id = 2, Name = "Мария Сидорова", DisplayName = "Maria Sidorova", CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow, IsActive = true };

            var skills = new[]
            {
                new Skill { Id = 1, Name = "C#", Level = 9, PersonId = 1, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new Skill { Id = 2, Name = "ASP.NET Core", Level = 8, PersonId = 1, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new Skill { Id = 3, Name = "SQL Server", Level = 7, PersonId = 1, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new Skill { Id = 4, Name = "TypeScript", Level = 8, PersonId = 2, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new Skill { Id = 5, Name = "React", Level = 9, PersonId = 2, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new Skill { Id = 6, Name = "Node.js", Level = 7, PersonId = 2, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow }
            };

            modelBuilder.Entity<Person>().HasData(person1, person2);
            modelBuilder.Entity<Skill>().HasData(skills);
        }
    }
}
