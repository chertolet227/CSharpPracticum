namespace CSharpPracticum.Tasks.Level2;

/// <summary>Птица со своим голосом.</summary>
public sealed class Bird : Animal
{
    /// <summary>Передаёт кличку в базовый класс.</summary>
    public Bird(string name) : base(name) { }

    /// <inheritdoc/>
    public override string MakeSound() => "Чирик";

    /// <summary>Показывает полёт птицы.</summary>
    public void Fly() => Console.WriteLine($"{Name} летит");
}
