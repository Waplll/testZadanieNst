using System.ComponentModel.DataAnnotations;

namespace HallOfFame.Application.DTOs
{
    /// <summary>
    /// DTO для создания или обновления сотрудника (входящие данные)
    /// </summary>
    public class PersonDto
    {
        /// <summary>
        /// Полное имя сотрудника
        /// </summary>
        [Required(ErrorMessage = "Имя обязательно")]
        [StringLength(200, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Отображаемое имя (никнейм)
        /// </summary>
        [StringLength(200)]
        public string DisplayName { get; set; } = string.Empty;

        /// <summary>
        /// Список навыков
        /// </summary>
        [Required(ErrorMessage = "Навыки обязательны")]
        public ICollection<SkillDto> Skills { get; set; } = new List<SkillDto>();
    }
}