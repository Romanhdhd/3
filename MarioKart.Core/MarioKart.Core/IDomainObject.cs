namespace MarioKart.Core
{
    /// <summary>
    /// Определяет общий контракт сущности, имеющей идентификатор.
    /// </summary>
    public interface IDomainObject
    {
        /// <summary>
        /// Получает или задаёт уникальный идентификатор сущности.
        /// </summary>
        int Id { get; set; }
    }
}
