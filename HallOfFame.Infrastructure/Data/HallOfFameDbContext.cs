using Microsoft.EntityFrameworkCore;
using HallOfFame.Domain.Models;

namespace HallOfFame.Infrastructure.Data
{
    public class HallOfFameDbContext : DbContext
    {
        public HallOfFameDbContext(DbContextOptions<HallOfFameDbContext> options)
            : base(options) 
        { 
        }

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
                    // SQLite хранит JSON как TEXT. Для PostgreSQL можно использовать "jsonb".
                    .HasColumnType("TEXT") 
                    .HasMaxLength(5000);

                entity.Property(e => e.CreatedAt)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP");

                entity.Property(e => e.UpdatedAt)
                    .HasDefaultValueSql("CURRENT_TIMESTAMP");

                // Индексы для быстрого поиска
                entity.HasIndex(e => e.IsActive);
                entity.HasIndex(e => e.Name);
            });
        }
    }
}