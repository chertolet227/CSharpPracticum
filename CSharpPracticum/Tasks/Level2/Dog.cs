namespace CSharpPracticum.Tasks.Level2;

/// <summary>Собака со своим голосом.</summary>
public sealed class Dog : Animal
{
    /// <summary>Передаёт кличку в базовый класс.</summary>
    public Dog(string name) : base(name) { }

    /// <inheritdoc/>
    public override string MakeSound() => "Гав";
}
