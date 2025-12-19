namespace HallOfFame.Domain.Exceptions
{
    /// <summary>
    /// Исключение, выбрасываемое при попытке доступа к несуществующему сотруднику
    /// </summary>
    public class PersonNotFoundException : Exception
    {
        public PersonNotFoundException(long id) 
            : base($"Сотрудник с ID {id} не найден.") 
        { 
        }
    }
}