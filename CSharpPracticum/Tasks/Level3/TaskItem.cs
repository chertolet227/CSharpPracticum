using System.Text.Json;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>Одна запись списка дел.</summary>
public sealed class TaskItem
{
    /// <summary>Уникальный номер в текущем списке.</summary>
    public required int Id { get; init; }

    /// <summary>Текст задачи.</summary>
    public required string Title { get; init; }

    /// <summary>Отметка о выполнении.</summary>
    public required bool IsDone { get; set; }
}
