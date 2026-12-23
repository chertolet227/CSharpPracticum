using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Задание 35. Git: .gitignore, .editorconfig, PR, Conventional Commits, rebase.</summary>
public sealed class Task35_PullRequest : ITask
{
    /// <inheritdoc/>
    public string Title =>
        "Git: .gitignore, .editorconfig, PR, Conventional Commits, rebase";

    /// <inheritdoc/>
    public string Description =>
        "пройти продвинутый git-сценарий.";

    /// <inheritdoc/>
    public string Hint =>
        "Файлы настроек созданы при старте. Отдельно покажи PR и локальный rebase " +
        "трёх новых коммитов.";

    /// <inheritdoc/>
    public string Expected =>
        ".gitignore работает, PR создан и смержен, rebase выполнен, git-notes.md " +
        "заполнен.";

    /// <inheritdoc/>
    public string[] Requirements => new[]
    {
        "Добавить .gitignore (bin/, obj/, .vs/, *.user) и .editorconfig отдельным " +
        "коммитом chore: add gitignore and editorconfig.",
        "Создать ветку feature/task-35, сделать 2–3 коммита по Conventional Commits.",
        "Запушить ветку на GitHub/GitLab.",
        "Открыть Pull Request в main с описанием: что сделано, что проверял.",
        "Смержить PR (можно squash-merge).",
        "Создать ветку feature/rebase-demo, 3 маленьких коммита.",
        "Объединить их через git rebase -i HEAD~3 (squash).",
        "Сохранить вывод git log --oneline после rebase в git-notes.md.",
    };

    /// <inheritdoc/>
    public void Run()
    {
        Console.WriteLine("Выполни команды самостоятельно в терминале репозитория.");
        Console.WriteLine("Вставь в заметки ссылку на PR и короткий лог после squash.");
        Console.WriteLine("Запиши фактический вывод в git-notes.md.");
    }
}
