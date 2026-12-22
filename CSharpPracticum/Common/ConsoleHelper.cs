using System;
using System.Collections.Generic;
using System.Text;
using static System.Net.Mime.MediaTypeNames;

namespace CSharpPracticum.Common
{
    public static class ConsoleHelper
    {
        public static string ReadLine(string prompt)
        {
            Console.Write(prompt);
            return Console.ReadLine() ?? throw new EndOfStreamException();
        }
        public static int ReadInt(string prompt)
        {
            while (true)
            { 
                string text = ReadLine(prompt);
            if (int.TryParse(text, out int value))
                {
                    return value;
                }
                Console.WriteLine("Нужно целое число в диапазоне Int32.");
            }

        }
        public static void ShowTask(int number, ITask task)
        {
            Console.WriteLine($"\nЗадание {number}. {task.Title}");
            Console.WriteLine($"Описание: {task.Description}");
            Console.WriteLine("Требования:");
            foreach (string rule in task.Requirements)
            {
                Console.WriteLine($" • {rule}");

            }
            Console.WriteLine($"Подсказка: {task.Hint}");
            Console.WriteLine($"Готово, если {task.Expected}");
            Console.WriteLine("\n--- Решение ---");
        }
    }
}
