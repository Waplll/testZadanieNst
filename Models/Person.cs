using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace HallOfFame.Models
{
    public class Person
    {
        [Key]
        public long Id { get; set; }
        
        [Required(ErrorMessage = "Имя сотрудника обязательно")]
        [StringLength(200, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;

        [StringLength(200)]
        public string DisplayName { get; set; } = string.Empty;

        /// <summary>
        /// JSON массив навыков: [{"name":"C#","level":9},{"name":"ASP.NET","level":8}]
        /// </summary>
        [JsonIgnore] 
        public string SkillsJson { get; set; } = "[]";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public bool IsActive { get; set; } = true;
    }
}