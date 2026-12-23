namespace CSharpPracticum.Tasks.Level2;

/// <summary>Счёт с проверкой допустимых операций.</summary>
public sealed class BankAccount
{
    private decimal _balance;

    /// <summary>Текущий остаток на счёте.</summary>
    public decimal Balance => _balance;

    /// <summary>Пополняет счёт.</summary>
    public void Deposit(decimal amount)
    {
        CheckAmount(amount);
        _balance += amount;
    }

    /// <summary>Снимает сумму в пределах остатка.</summary>
    public void Withdraw(decimal amount)
    {
        CheckAmount(amount);
        if (amount > _balance)
        {
            throw new InsufficientFundsException("Недостаточно средств");
        }
        _balance -= amount;
    }

    private static void CheckAmount(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(amount));
        }
    }
}
