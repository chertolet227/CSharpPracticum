using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

public sealed class Task11_MatrixDiagonal : ITask
{
    public string Title =>
        "Диагональ матрицы N×N";

    public string Description =>
        "найти сумму элементов главной диагонали матрицы N×N.";

    public string Hint =>
        "Используй двумерный массив int[,] и одинаковые индексы [i, i].";

    public string Expected =>
        "для N=3 матрица выведена, сумма диагонали верна.";

    public string[] Requirements => new[]
    {
        "Размер N вводится пользователем (минимум 2).",
        "Матрица заполняется случайными числами.",
        "Сумма считается без LINQ, в одном цикле for.",
        "Вывести саму матрицу и сумму.",
    };

    public void Run()
    {
        int n = ConsoleHelper.ReadInt("Размер матрицы (2–100): ");
        if (n < 2 || n > 100)
        {
            Console.WriteLine("Для вывода выбери размер от 2 до 100.");
            return;
        }

        int[,] matrix = new int[n, n];
        for (int row = 0; row < n; row++)
        {
            for (int col = 0; col < n; col++)
            {
                matrix[row, col] = Random.Shared.Next(1, 10);
                Console.Write($"{matrix[row, col],3}");
            }
            Console.WriteLine();
        }

        int sum = 0;
        for (int i = 0; i < n; i++)
        {
            sum += matrix[i, i];
        }
        Console.WriteLine($"Сумма главной диагонали: {sum}");
    }
}
