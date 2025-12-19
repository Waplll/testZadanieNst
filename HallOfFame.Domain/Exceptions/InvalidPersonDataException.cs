namespace HallOfFame.Domain.Exceptions
{
    /// <summary>
    /// Исключение, выбрасываемое при ошибках валидации данных сотрудника
    /// </summary>
    public class InvalidPersonDataException : Exception
    {
        public InvalidPersonDataException(string message) : base(message) 
        { 
        }
    }
}