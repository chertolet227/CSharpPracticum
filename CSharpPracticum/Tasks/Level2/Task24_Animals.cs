using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Задание 24. ООП: Animal → Dog/Cat/Bird.</summary>
public sealed class Task24_Animals : ITask
{
    /// <inheritdoc/>
    public string Title =>
        "ООП: Animal → Dog/Cat/Bird";

    /// <inheritdoc/>
    public string Description =>
        "построить иерархию животных.";

    /// <inheritdoc/>
    public string Hint =>
        "abstract, override, base(name), List<Animal>, is Bird";

    /// <inheritdoc/>
    public string Expected =>
        "в цикле по List<Animal> каждый издаёт свой звук, ToString() информативен.";

    /// <inheritdoc/>
    public string[] Requirements => new[]
    {
        "Абстрактный класс Animal: свойство Name, абстрактный метод MakeSound(), " +
        "переопределённый ToString().",
        "Классы Dog, Cat, Bird — наследники, реализуют MakeSound().",
        "Bird дополнительно имеет метод Fly().",
        "Продемонстрировать полиморфизм: List<Animal> с разными животными, вызов " +
        "MakeSound() в цикле.",
    };

    /// <inheritdoc/>
    public void Run()
    {
        var animals = new List<Animal>
        {
            new Dog("Рекс"), new Cat("Мурка"), new Bird("Кеша")
        };
        foreach (Animal animal in animals)
        {
            Console.WriteLine($"{animal} говорит «{animal.MakeSound()}»");
            if (animal is Bird bird)
            {
                bird.Fly();
            }
        }
    }
}
