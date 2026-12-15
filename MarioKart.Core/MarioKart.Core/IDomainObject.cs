namespace MarioKart.Core
{
    /// <summary>
    /// Определяет общий контракт сущности, имеющей идентификатор.
    /// </summary>
    public interface IDomainObject
    {
        int Id { get; set; }
    }
}
