using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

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

    /// <summary>
    /// Запрос для создания/обновления сотрудника
    /// </summary>
    public class PersonDto
    {
        [Required(ErrorMessage = "Имя обязательно")]
        [StringLength(200, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;

        [StringLength(200)]
        public string DisplayName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Навыки обязательны")]
        public ICollection<SkillDto> Skills { get; set; } = new List<SkillDto>();
    }

    /// <summary>
    /// Ответ API (соответствует ТЗ - БЕЗ createdAt, updatedAt, isActive)
    /// </summary>
    public class PersonResponseDto
    {
        public long Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public ICollection<SkillDto> Skills { get; set; } = new List<SkillDto>();
    }

    /// <summary>
    /// DTO для ошибок
    /// </summary>
    public class ErrorResponseDto
    {
        public int StatusCode { get; set; }
        public string Message { get; set; } = string.Empty;
        public string? Details { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }
}