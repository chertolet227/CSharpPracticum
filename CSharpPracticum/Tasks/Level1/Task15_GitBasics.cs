using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

public sealed class Task15_GitBasics : ITask
{
    public string Title =>
        "Git: репозиторий → ветка → merge → разрешение конфликта";

    public string Description =>
        "пройти базовый git-сценарий.";

    public string Hint =>
        "Сначала заверши уровень 1. В main создай feature/git-basics и измени общую " +
        "строку README в двух ветках.";

    public string Expected =>
        "в истории видно merge, конфликт разрешён, git-notes.md заполнен.";

    public string[] Requirements => new[]
    {
        "git init — создать локальный репозиторий.",
        "Сделать 2–3 коммита с осмысленными сообщениями.",
        "Создать ветку feature/git-basics, внести изменение, закоммитить.",
        "Вернуться в main, влить ветку: git merge feature/git-basics.",
        "Смоделировать конфликт: в двух ветках изменить одну и ту же строку " +
        "README.md, сделать merge, вручную разрешить конфликт (убрать маркеры " +
        "<<<<<<<).",
        "Сохранить вывод git log --graph --oneline --all в git-notes.md.",
    };

    public void Run()
    {
        Console.WriteLine("Выполни команды самостоятельно в терминале репозитория.");
        Console.WriteLine("После слияния проверь git status и сохрани граф истории.");
        Console.WriteLine("Запиши фактический вывод в git-notes.md.");
    }
}
