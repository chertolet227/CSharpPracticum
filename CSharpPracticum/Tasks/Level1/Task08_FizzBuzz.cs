using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

public sealed class Task08_FizzBuzz : ITask
{
    public string Title =>
        "FizzBuzz 1–100";

    public string Description =>
        "вывести числа от 1 до 100 с заменами.";

    public string Hint =>
        "Цикл от 1 до 100. Проверь делимость сначала на 15, затем на 3 и 5.";

    public string Expected =>
        "на 15 выводится FizzBuzz, на 3 — Fizz, на 5 — Buzz.";

    public string[] Requirements => new[]
    {
        "Кратно 3 → Fizz.",
        "Кратно 5 → Buzz.",
        "Кратно 15 → FizzBuzz.",
        "Иначе — само число.",
        "Порядок проверок: сначала 15, потом 3 и 5.",
    };

    public void Run()
    {
        for (int number = 1; number <= 100; number++)
        {
            if (number % 15 == 0)
            {
                Console.WriteLine("FizzBuzz");
            }
            else if (number % 3 == 0)
            {
                Console.WriteLine("Fizz");
            }
            else if (number % 5 == 0)
            {
                Console.WriteLine("Buzz");
            }
            else
            {
                Console.WriteLine(number);
            }
        }
    }
}
