using System.ComponentModel.DataAnnotations;

namespace HallOfFame.Application.DTOs
{
    /// <summary>
    /// DTO для навыка
    /// </summary>
    public class SkillDto
    {
        /// <summary>
        /// Название навыка
        /// </summary>
        [Required(ErrorMessage = "Название навыка обязательно")]
        [StringLength(100, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;
        
        /// <summary>
        /// Уровень владения (1-10)
        /// </summary>
        [Range(1, 10, ErrorMessage = "Уровень должен быть от 1 до 10")]
        public byte Level { get; set; }
    }
}