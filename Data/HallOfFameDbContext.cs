using Microsoft.EntityFrameworkCore;
using HallOfFame.Models;

namespace HallOfFame.Data
{
public class HallOfFameDbContext : DbContext
{
public HallOfFameDbContext(DbContextOptions<HallOfFameDbContext> options)
: base(options) { }

    public DbSet<Person> Persons { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Person>(entity =>
        {
            entity.HasKey(e => e.Id);
            
            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(200);
            
            entity.Property(e => e.DisplayName)
                .HasMaxLength(200);

            entity.Property(e => e.SkillsJson)
                .HasDefaultValue("[]")
                .HasMaxLength(5000);

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            // Индексы для быстрого поиска
            entity.HasIndex(e => e.IsActive);
            entity.HasIndex(e => e.Name);
        });

        SeedData(modelBuilder);
    }

    private static void SeedData(ModelBuilder modelBuilder)
    {
        var person1 = new Person
        {
            Id = 1,
            Name = "Иван Петров",
            DisplayName = "Ivan Petrov",
            SkillsJson = """[{"name":"C#","level":9},{"name":"ASP.NET Core","level":8},{"name":"SQL Server","level":7}]""",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            IsActive = true
        };

        var person2 = new Person
        {
            Id = 2,
            Name = "Мария Сидорова",
            DisplayName = "Maria Sidorova",
            SkillsJson = """[{"name":"TypeScript","level":8},{"name":"React","level":9},{"name":"Node.js","level":7}]""",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            IsActive = true
        };

        modelBuilder.Entity<Person>().HasData(person1, person2);
    }
}
}