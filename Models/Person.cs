using System.ComponentModel.DataAnnotations;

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

        public ICollection<Skill> Skills { get; set; } = new List<Skill>();

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public bool IsActive { get; set; } = true;
    }
}