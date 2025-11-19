using System.ComponentModel.DataAnnotations;

namespace HallOfFame.Models
{
    public class Skill
    {
        [Key]
        public long Id { get; set; }

        [Required(ErrorMessage = "Название навыка обязательно")]
        [StringLength(100, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;

        [Range(1, 10, ErrorMessage = "Уровень навыка должен быть от 1 до 10")]
        public byte Level { get; set; }

        public long PersonId { get; set; }

        public Person? Person { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}