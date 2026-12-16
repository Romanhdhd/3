using MarioKart.Core;

namespace BusinessLogic
{
    /// <summary>
    /// Определяет бизнес-функции для анализа списка гонщиков.
    /// </summary>
    public interface IRacerStatistics
    {
        /// <summary>
        /// Находит гонщика с наибольшим показателем скорости.
        /// </summary>
        /// <returns>Самый быстрый гонщик или <see langword="null"/>, если список пуст.</returns>
        Racer? GetFastestRacer();

        /// <summary>
        /// Группирует гонщиков по весовым классам.
        /// </summary>
        /// <returns>Словарь, в котором ключ — весовой класс, а значение — список гонщиков этого класса.</returns>
        Dictionary<string, List<Racer>> GroupByWeightClass();
    }
}
