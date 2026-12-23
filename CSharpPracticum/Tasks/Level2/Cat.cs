namespace CSharpPracticum.Tasks.Level2;

/// <summary>Кошка со своим голосом.</summary>
public sealed class Cat : Animal
{
    /// <summary>Передаёт кличку в базовый класс.</summary>
    public Cat(string name) : base(name) { }

    /// <inheritdoc/>
    public override string MakeSound() => "Мяу";
}
