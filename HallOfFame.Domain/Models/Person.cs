using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HallOfFame.Domain.Models
{
    /// <summary>
    /// Сущность сотрудника
    /// </summary>
    public class Person
    {
        [Key]
        public long Id { get; set; }
        
        public string Name { get; set; } = string.Empty;

        public string DisplayName { get; set; } = string.Empty;

        /// <summary>
        /// JSON массив навыков. Хранится как строка в БД.
        /// </summary>
        public string SkillsJson { get; set; } = "[]";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        
        public bool IsActive { get; set; } = true;
    }
}