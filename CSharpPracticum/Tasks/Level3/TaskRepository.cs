using System.Text.Json;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>Загружает и сохраняет список дел.</summary>
public sealed class TaskRepository
{
    private readonly string _path;
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true
    };

    /// <summary>Принимает путь к файлу списка.</summary>
    public TaskRepository(string path)
    {
        _path = path;
    }

    /// <summary>Возвращает записи или пустой список при первом запуске.</summary>
    public List<TaskItem> GetAll()
    {
        string json;
        try
        {
            json = File.ReadAllText(_path);
        }
        catch (FileNotFoundException)
        {
            return new List<TaskItem>();
        }

        var items = JsonSerializer.Deserialize<List<TaskItem>>(json)
            ?? throw new JsonException();
        var ids = new HashSet<int>();
        foreach (var item in items)
        {
            if (item is null || item.Id <= 0 || !ids.Add(item.Id)
                || string.IsNullOrWhiteSpace(item.Title))
            {
                throw new JsonException();
            }
        }

        return items;
    }

    /// <summary>Создаёт невыполненную задачу с новым номером.</summary>
    public void Add(string title)
    {
        var items = GetAll();
        int maxId = items.Count == 0 ? 0 : items.Max(item => item.Id);
        if (maxId == int.MaxValue)
        {
            throw new ArgumentException("Достигнут предел номеров.");
        }

        items.Add(new TaskItem
        {
            Id = maxId + 1,
            Title = title,
            IsDone = false
        });
        Save(items);
    }

    /// <summary>Ставит отметку о выполнении по номеру.</summary>
    public void Complete(int id)
    {
        var items = GetAll();
        FindById(items, id).IsDone = true;
        Save(items);
    }

    /// <summary>Удаляет задачу по номеру.</summary>
    public void Delete(int id)
    {
        var items = GetAll();
        items.Remove(FindById(items, id));
        Save(items);
    }

    private static TaskItem FindById(List<TaskItem> items, int id)
    {
        return items.Find(item => item.Id == id)
            ?? throw new ArgumentException($"Задача {id} не найдена.");
    }

    private void Save(List<TaskItem> items)
    {
        string json = JsonSerializer.Serialize(items, Options);
        string temp = _path + "." + Guid.NewGuid() + ".tmp";
        try
        {
            File.WriteAllText(temp, json);
            File.Move(temp, _path, overwrite: true);
        }
        finally
        {
            File.Delete(temp);
        }
    }
}
