using System;
using System.Collections.Generic;
using System.Text;
using CSharpPracticum.Common;


namespace CSharpPracticum.Menu
{
    public static class LevelMenu
    {
        public static void Show(string title, int first, int last, IReadOnlyDictionary<int, ITask> tasks)
        {
            while (true)
            {
                Console.WriteLine($"\n--- {title} ({first}–{last}) ---");
                for (int i = first; i <= last; i++)
                {
                    if (tasks.TryGetValue(i, out var item))
                    {
                        Console.WriteLine($"{i}. {item.Title}");
                    }
                }
                string input = ConsoleHelper.ReadLine("Номер задания (0 или q — назад): ").Trim();
                if (input is "0" or "q" or "Q")
                {
                    return;
                }
                if (!int.TryParse(input, out int number) || number < first || number > last || !tasks.TryGetValue(number, out var task))
                {
                    Console.WriteLine("Такого задания на этом уровне пока нет.");
                    continue;
                }
                ConsoleHelper.ShowTask(number, task);
                try
                {
                    task.Run();
                }
                catch (Exception error) when (error is not EndOfStreamException)
                {
                    Console.WriteLine($"Ошибка задания: {error.Message}");
                }
                ConsoleHelper.ReadLine("\nНажмите Enter для возврата в меню...");
            }
        }
    }
}