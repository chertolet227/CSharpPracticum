using System.Text.Json;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>Задание 44. Мини-проект «Todo List» (классы + JSON).</summary>
public sealed class Task44_TodoList : ITask
{
    /// <inheritdoc/>
    public string Title =>
        "Мини-проект «Todo List» (классы + JSON)";

    /// <inheritdoc/>
    public string Description =>
        "консольное приложение для списка задач с сохранением в JSON.";

    /// <inheritdoc/>
    public string Hint =>
        "TaskItem хранит одну запись, TaskRepository работает с tasks.json, " +
        "TaskService проверяет команды. В Run оставь диалог с пользователем.";

    /// <inheritdoc/>
    public string Expected =>
        "задачи сохраняются между запусками, CRUD работает, ошибки обрабатываются.";

    /// <inheritdoc/>
    public string[] Requirements => new[]
    {
        "Классы: TaskItem (Id, Title, IsDone), TaskRepository (CRUD), TaskService " +
        "(бизнес-логика).",
        "CRUD-операции: добавить, вывести все, отметить выполненной, удалить.",
        "Сохранение/загрузка через System.Text.Json (файл tasks.json).",
        "Меню с выбором действий.",
        "Обработка ошибок (некорректный ввод, отсутствующий файл).",
    };

    /// <inheritdoc/>
    public void Run()
    {
        string path = Path.GetFullPath("tasks.json");
        Console.WriteLine($"Файл задач → {path}");
        var repository = new TaskRepository(path);
        var service = new TaskService(repository);

        while (true)
        {
            Console.WriteLine("1. Добавить   2. Список   3. Выполнено");
            Console.WriteLine("4. Удалить    0. Назад");
            string action = ConsoleHelper.ReadLine("Действие → ").Trim();

            try
            {
                switch (action)
                {
                    case "1":
                        string title = ConsoleHelper.ReadLine("Текст → ");
                        service.Add(title);
                        Console.WriteLine("Задача добавлена.");
                        break;
                    case "2":
                        PrintTasks(service.GetAll());
                        break;
                    case "3":
                        service.Complete(ConsoleHelper.ReadInt("Id → "));
                        Console.WriteLine("Задача выполнена.");
                        break;
                    case "4":
                        service.Delete(ConsoleHelper.ReadInt("Id → "));
                        Console.WriteLine("Задача удалена.");
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Выбери номер от 0 до 4.");
                        break;
                }
            }
            catch (JsonException)
            {
                Console.WriteLine("Проверь содержимое tasks.json.");
                Console.WriteLine("Исходный файл оставлен без изменений.");
            }
            catch (IOException error) when (error is not EndOfStreamException)
            {
                Console.WriteLine($"Ошибка работы с файлом → {error.Message}");
            }
            catch (UnauthorizedAccessException)
            {
                Console.WriteLine("Нет доступа к файлу или папке.");
            }
            catch (ArgumentException error)
            {
                Console.WriteLine(error.Message);
            }
        }
    }

    private static void PrintTasks(IReadOnlyList<TaskItem> items)
    {
        if (items.Count == 0)
        {
            Console.WriteLine("Пока нет задач.");
        }

        foreach (var item in items)
        {
            string mark = item.IsDone ? "x" : " ";
            Console.WriteLine($"{item.Id}. [{mark}] {item.Title}");
        }
    }
}
