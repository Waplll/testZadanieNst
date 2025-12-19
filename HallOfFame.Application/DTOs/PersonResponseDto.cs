namespace HallOfFame.Application.DTOs
{
    /// <summary>
    /// DTO для ответа API (исходящие данные)
    /// </summary>
    public class PersonResponseDto
    {
        /// <summary>
        /// Уникальный идентификатор
        /// </summary>
        public long Id { get; set; }
        
        /// <summary>
        /// Имя
        /// </summary>
        public string Name { get; set; } = string.Empty;
        
        /// <summary>
        /// Отображаемое имя
        /// </summary>
        public string DisplayName { get; set; } = string.Empty;
        
        /// <summary>
        /// Список навыков
        /// </summary>
        public ICollection<SkillDto> Skills { get; set; } = new List<SkillDto>();
    }
}