namespace CSharpPracticum.Tasks.Level2;

/// <summary>Общая модель животного.</summary>
public abstract class Animal
{
    /// <summary>Кличка животного.</summary>
    public string Name { get; }

    /// <summary>Запоминает кличку.</summary>
    protected Animal(string name)
    {
        Name = name;
    }

    /// <summary>Возвращает звук животного.</summary>
    public abstract string MakeSound();

    /// <inheritdoc/>
    public override string ToString() => $"{GetType().Name} {Name}";
}
