namespace DataAccessLayer
{
    /// <summary>
    /// Определяет контракт фабрики для создания рабочих единиц.
    /// </summary>
    public interface IUnitOfWorkFactory
    {
        /// <summary>
        /// Создаёт новую рабочую единицу для выполнения операций с данными.
        /// </summary>
        /// <returns>Созданная рабочая единица.</returns>
        IUnitOfWork Create();
    }
}
