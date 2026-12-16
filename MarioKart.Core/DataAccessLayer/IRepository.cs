using MarioKart.Core;

namespace DataAccessLayer
{
    /// <summary>
    /// Определяет операции чтения сущностей из хранилища данных.
    /// </summary>
    /// <typeparam name="T">Тип сущности, имеющей идентификатор.</typeparam>
    public interface IReadRepository<T> where T : class, IDomainObject
    {
        /// <summary>
        /// Возвращает все сущности указанного типа.
        /// </summary>
        /// <returns>Список найденных сущностей.</returns>
        List<T> ReadAll();

        /// <summary>
        /// Находит сущность по её идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор искомой сущности.</param>
        /// <returns>Найденная сущность или <see langword="null"/>, если запись отсутствует.</returns>
        T? ReadById(int id);
    }

    /// <summary>
    /// Определяет операции добавления, изменения и удаления сущностей в хранилище данных.
    /// </summary>
    /// <typeparam name="T">Тип сущности, имеющей идентификатор.</typeparam>
    public interface IWriteRepository<T> where T : class, IDomainObject
    {
        /// <summary>
        /// Добавляет новую сущность в хранилище данных.
        /// </summary>
        /// <param name="item">Сущность, которую необходимо добавить.</param>
        void Add(T item);

        /// <summary>
        /// Удаляет сущность по её идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор удаляемой сущности.</param>
        void Delete(int id);

        /// <summary>
        /// Сохраняет изменения указанной сущности.
        /// </summary>
        /// <param name="item">Сущность с обновлёнными данными.</param>
        void Update(T item);
    }

    /// <summary>
    /// Объединяет контракты чтения и изменения сущностей.
    /// </summary>
    /// <typeparam name="T">Тип сущности, имеющей идентификатор.</typeparam>
    public interface IRepository<T> : IReadRepository<T>, IWriteRepository<T> where T : class, IDomainObject
    {
    }
}
