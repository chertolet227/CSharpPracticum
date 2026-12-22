using System;
using System.Collections.Generic;
using System.Text;
using CSharpPracticum.Common;

namespace CSharpPracticum.Menu
{
    public static class MenuRunner
    {
        public static void Run()
        {
            Console.OutputEncoding = Encoding.UTF8;
            var tasks = TaskCatalog.Create();
            try
            {
                while (true)
                {
                    Console.WriteLine("\n=== Практикум по C# ===");
                    Console.WriteLine("1. Базовый (1–15)");
                    Console.WriteLine("2. Средний (16–35)");
                    Console.WriteLine("3. Продвинутый (36–50)");
                    Console.WriteLine("4. Выход");
                    string input = ConsoleHelper.ReadLine("Выберите уровень: ").Trim();
                    switch (input.ToLowerInvariant())
                    {
                        case "1":
                            LevelMenu.Show("Базовый", 1, 15, tasks);
                            break;
                        case "2":
                            LevelMenu.Show("Средний", 16, 35, tasks);
                            break;
                        case "3":
                            LevelMenu.Show("Продвинутый", 36, 50, tasks);
                            break;
                        case "4":
                        case "0":
                        case "q":
                            return;
                        default:
                            Console.WriteLine("Введите номер уровня от 1 до 3 или 0 для выхода.");
                            break;

                    }
                }
            }
            catch (EndOfStreamException)
            {
                Console.WriteLine("\nВвод завершён.");

            }
        }
    }
}
