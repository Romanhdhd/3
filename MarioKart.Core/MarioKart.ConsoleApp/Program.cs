using System;
using MarioKart.Core;
using BusinessLogic;
using Microsoft.Extensions.DependencyInjection;

namespace MarioKart.ConsoleApp
{
    /// <summary>
    /// Содержит точку входа приложения.
    /// </summary>
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;
            using var container = SimpleConfigModule.CreateContainer(args.Contains("--dapper"));
            ILogic logic = container.GetRequiredService<ILogic>();
            bool running = true;

            while (running)
            {
                Console.WriteLine("\n==============================");
                Console.WriteLine("     MARIO KART MANAGER       ");
                Console.WriteLine("==============================");
                Console.WriteLine("1. Список всех гонщиков");
                Console.WriteLine("2. Добавить гонщика");
                Console.WriteLine("3. Редактировать гонщика");
                Console.WriteLine("4. Удалить гонщика");
                Console.WriteLine("5. [Бизнес] Самый быстрый гонщик");
                Console.WriteLine("6. [Бизнес] Группировка по категориям веса");
                Console.WriteLine("0. Выход");
                Console.Write("\nВыберите пункт: ");

                string? choice = Console.ReadLine();
                if (choice == null) break;

                try
                {
                    switch (choice)
                    {
                        case "1":
                            Console.WriteLine("\n--- Список гонщиков ---");
                            foreach (var r in logic.GetAll())
                            {
                                Console.WriteLine(r);
                            }
                            break;

                        case "2":
                            Console.Write("Имя: ");
                            string name = Console.ReadLine() ?? string.Empty;
                            Console.Write("Карт: ");
                            string kart = Console.ReadLine() ?? string.Empty;
                            Console.Write("Скорость (число): ");
                            int speed = int.TryParse(Console.ReadLine(), out int s) ? s : 50;
                            Console.Write("Категория (Light / Medium / Heavy): ");
                            string weight = Console.ReadLine() ?? string.Empty;

                            logic.Create(name, kart, speed, weight);
                            Console.WriteLine("Успешно добавлено!");
                            break;

                        case "3":
                            Console.Write("Введите ID гонщика для изменения: ");
                            if (int.TryParse(Console.ReadLine(), out int editId))
                            {
                                var existing = logic.GetById(editId);
                                if (existing == null)
                                {
                                    Console.WriteLine("Гонщик не найден.");
                                    break;
                                }
                                Console.Write($"Новое имя ({existing.Name}): ");
                                string uName = Console.ReadLine() ?? string.Empty;
                                Console.Write($"Новый карт ({existing.Kart}): ");
                                string uKart = Console.ReadLine() ?? string.Empty;
                                Console.Write($"Новая скорость ({existing.Speed}): ");
                                int uSpeed = int.TryParse(Console.ReadLine(), out int us) ? us : existing.Speed;
                                Console.Write($"Новый вес ({existing.WeightClass}): ");
                                string uWeight = Console.ReadLine() ?? string.Empty;

                                if (logic.Update(editId, uName, uKart, uSpeed, uWeight))
                                    Console.WriteLine("Данные обновлены!");
                                else
                                    Console.WriteLine("Гонщик не найден.");
                            }
                            break;

                        case "4":
                            Console.Write("Введите ID для удаления: ");
                            if (int.TryParse(Console.ReadLine(), out int delId))
                            {
                                if (logic.Delete(delId))
                                    Console.WriteLine("Гонщик удален.");
                                else
                                    Console.WriteLine("Гонщик не найден.");
                            }
                            break;

                        case "5":
                            var fastest = logic.GetFastestRacer();
                            if (fastest != null)
                                Console.WriteLine($"\nСамый быстрый: {fastest.Name} со скоростью {fastest.Speed} км/ч!");
                            else
                                Console.WriteLine("Список пуст.");
                            break;

                        case "6":
                            var groups = logic.GroupByWeightClass();
                            foreach (var group in groups)
                            {
                                Console.WriteLine($"\nКатегория [{group.Key}]:");
                                foreach (var r in group.Value)
                                {
                                    Console.WriteLine($"  - {r.Name} (карт: {r.Kart}, скорость: {r.Speed})");
                                }
                            }
                            break;

                        case "0":
                            running = false;
                            break;

                        default:
                            Console.WriteLine("Неизвестная команда.");
                            break;
                    }
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
        }
    }
}
