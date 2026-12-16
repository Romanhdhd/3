using MarioKart.Core;

namespace BusinessLogic
{
    /// <summary>
    /// Определяет основные операции бизнес-логики для управления гонщиками.
    /// </summary>
    public interface IRacerService
    {
        /// <summary>
        /// Создаёт нового гонщика и добавляет его в систему.
        /// </summary>
        /// <param name="name">Имя гонщика.</param>
        /// <param name="kart">Название карта гонщика.</param>
        /// <param name="speed">Показатель скорости гонщика.</param>
        /// <param name="weightClass">Весовой класс гонщика.</param>
        /// <returns>Созданный гонщик.</returns>
        Racer Create(string name, string kart, int speed, string weightClass);

        /// <summary>
        /// Возвращает список всех гонщиков.
        /// </summary>
        /// <returns>Список гонщиков.</returns>
        List<Racer> GetAll();

        /// <summary>
        /// Находит гонщика по идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор гонщика.</param>
        /// <returns>Найденный гонщик или <see langword="null"/>, если гонщик не найден.</returns>
        Racer? GetById(int id);

        /// <summary>
        /// Обновляет данные существующего гонщика.
        /// </summary>
        /// <param name="id">Идентификатор изменяемого гонщика.</param>
        /// <param name="newName">Новое имя гонщика.</param>
        /// <param name="newKart">Новое название карта.</param>
        /// <param name="newSpeed">Новое значение скорости.</param>
        /// <param name="newWeightClass">Новый весовой класс.</param>
        /// <returns><see langword="true"/>, если гонщик найден и обновлён; иначе <see langword="false"/>.</returns>
        bool Update(int id, string newName, string newKart, int newSpeed, string newWeightClass);

        /// <summary>
        /// Удаляет гонщика по идентификатору.
        /// </summary>
        /// <param name="id">Идентификатор удаляемого гонщика.</param>
        /// <returns><see langword="true"/>, если гонщик найден и удалён; иначе <see langword="false"/>.</returns>
        bool Delete(int id);
    }
}
