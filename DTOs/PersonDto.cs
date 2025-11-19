using System.ComponentModel.DataAnnotations;

namespace HallOfFame.DTOs
{
    public class SkillDto
    {
        [Required(ErrorMessage = "Название навыка обязательно")]
        [StringLength(100, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;

        [Range(1, 10, ErrorMessage = "Уровень должен быть от 1 до 10")]
        public byte Level { get; set; }
    }

    public class PersonDto
    {
        [Required(ErrorMessage = "Имя обязательно")]
        [StringLength(200, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;

        [StringLength(200)]
        public string DisplayName { get; set; } = string.Empty;

        public ICollection<SkillDto> Skills { get; set; } = new List<SkillDto>();
    }

    public class PersonResponseDto
    {
        public long Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public ICollection<SkillDto> Skills { get; set; } = new List<SkillDto>();
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public bool IsActive { get; set; }
    }

    public class ErrorResponseDto
    {
        public int StatusCode { get; set; }
        public string Message { get; set; } = string.Empty;
        public string? Details { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }
}