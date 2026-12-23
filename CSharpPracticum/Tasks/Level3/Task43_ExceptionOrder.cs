using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>Задание 43. Множественные типы исключений, порядок catch.</summary>
public sealed class Task43_ExceptionOrder : ITask
{
    /// <inheritdoc/>
    public string Title =>
        "Множественные типы исключений, порядок catch";

    /// <inheritdoc/>
    public string Description =>
        "продемонстрировать порядок обработки исключений.";

    /// <inheritdoc/>
    public string Hint =>
        "Обработай ошибки преобразования, целочисленного деления и своё исключение в " +
        "отдельных catch. Общий обработчик поставь последним.";

    /// <inheritdoc/>
    public string Expected =>
        "каждое исключение ловится своим блоком, finally выполняется всегда.";

    /// <inheritdoc/>
    public string[] Requirements => new[]
    {
        "Метод, который может бросить FormatException, DivideByZeroException или свой " +
        "CustomException.",
        "Несколько catch-блоков в правильном порядке (от частного к общему).",
        "Продемонстрировать все три сценария.",
        "В конце — finally с выводом «завершено».",
        "Объяснить в комментарии, почему порядок catch важен.",
    };

    /// <inheritdoc/>
    public void Run()
    {
        foreach (string text in new[] { "abc", "0", "-2", "4" })
        {
            Console.WriteLine($"Вход → {text}");
            try
            {
                Console.WriteLine($"Результат → {Divide(text)}");
            }
            catch (FormatException)
            {
                Console.WriteLine("FormatException — введи целое число.");
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("DivideByZeroException — деление на ноль.");
            }
            catch (CustomException error)
            {
                Console.WriteLine($"CustomException — {error.Message}");
            }
            // Первый подходящий catch завершает поиск обработчика.
            // Если Exception поставить первым, остальные будут недостижимы.
            catch (Exception error)
            {
                Console.WriteLine($"Другая ошибка → {error.Message}");
            }
            finally
            {
                Console.WriteLine("завершено");
            }
        }
    }

    private static int Divide(string text)
    {
        int divisor = int.Parse(text);
        if (divisor < 0)
        {
            throw new CustomException("В примере запрещены отрицательные числа.");
        }

        return 12 / divisor;
    }
}
