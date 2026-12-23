using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Задание 30. BankAccount + свой Exception.</summary>
public sealed class Task30_AccountExceptions : ITask
{
    /// <inheritdoc/>
    public string Title =>
        "BankAccount + свой Exception";

    /// <inheritdoc/>
    public string Description =>
        "реализовать банковский счёт с собственным исключением.";

    /// <inheritdoc/>
    public string Hint =>
        "BankAccount, decimal, throw, InsufficientFundsException, catch";

    /// <inheritdoc/>
    public string Expected =>
        "исключение бросается и ловится, баланс не уходит в минус.";

    /// <inheritdoc/>
    public string[] Requirements => new[]
    {
        "Класс BankAccount с приватным балансом.",
        "Методы Deposit(decimal), Withdraw(decimal).",
        "Свой класс InsufficientFundsException : Exception.",
        "Withdraw бросает исключение, если сумма больше баланса.",
        "Продемонстрировать: успешное снятие и попытку снять больше баланса (с " +
        "try/catch).",
    };

    /// <inheritdoc/>
    public void Run()
    {
        var account = new BankAccount();
        account.Deposit(1000m);
        account.Withdraw(300m);
        Console.WriteLine($"После снятия = {account.Balance:F2}");

        try
        {
            account.Withdraw(800m);
        }
        catch (InsufficientFundsException ex)
        {
            Console.WriteLine(ex.Message);
        }
        Console.WriteLine($"Остаток = {account.Balance:F2}");
    }
}
