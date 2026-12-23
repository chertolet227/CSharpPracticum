using System.Text.Json;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>Проверяет ввод перед обращением к репозиторию.</summary>
public sealed class TaskService
{
    private readonly TaskRepository _repository;

    /// <summary>Принимает хранилище задач.</summary>
    public TaskService(TaskRepository repository)
    {
        _repository = repository;
    }

    /// <summary>Возвращает задачи для вывода.</summary>
    public IReadOnlyList<TaskItem> GetAll() => _repository.GetAll();

    /// <summary>Убирает пробелы и проверяет текст новой задачи.</summary>
    public void Add(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Введи название задачи.");
        }

        _repository.Add(title.Trim());
    }

    /// <summary>Проверяет номер и отмечает задачу выполненной.</summary>
    public void Complete(int id)
    {
        CheckId(id);
        _repository.Complete(id);
    }

    /// <summary>Проверяет номер и удаляет задачу.</summary>
    public void Delete(int id)
    {
        CheckId(id);
        _repository.Delete(id);
    }

    private static void CheckId(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentException("Номер должен быть больше нуля.");
        }
    }
}
