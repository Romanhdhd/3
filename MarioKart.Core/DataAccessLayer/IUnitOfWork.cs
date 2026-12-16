using MarioKart.Core;

namespace DataAccessLayer
{
    /// <summary>
    /// Определяет контракт рабочей единицы для согласованного выполнения операций с данными.
    /// </summary>
    public interface IUnitOfWork : IDisposable
    {
        /// <summary>
        /// Предоставляет репозиторий для выполнения операций с гонщиками.
        /// </summary>
        IRepository<Racer> Racers { get; }

        /// <summary>
        /// Сохраняет все изменения, выполненные в рамках текущей рабочей единицы.
        /// </summary>
        void Save();
    }
}
