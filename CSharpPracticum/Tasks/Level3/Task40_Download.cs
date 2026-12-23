using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>Задание 40. async/await + обработка исключений.</summary>
public sealed class Task40_Download : IAsyncTask
{
    /// <inheritdoc/>
    public string Title =>
        "async/await + обработка исключений";

    /// <inheritdoc/>
    public string Description =>
        "асинхронный метод с эмуляцией «скачивания».";

    /// <inheritdoc/>
    public string Hint =>
        "Task<string> даёт строковый результат после await. Проверь пустой адрес и " +
        "перехвати ArgumentException рядом с вызовом.";

    /// <inheritdoc/>
    public string Expected =>
        "успешный вызов возвращает результат, ошибочный — ловится try/catch, " +
        "приложение не падает.";

    /// <inheritdoc/>
    public string[] Requirements => new[]
    {
        "async Task<string> DownloadAsync(string url) — внутри Task.Delay(1000).",
        "Имитировать ошибку: если url пустой — бросить ArgumentException.",
        "В RunAsync задания, которое ждёт меню, вызвать через await внутри try/catch.",
        "Продемонстрировать успешный и ошибочный вызов.",
    };

    /// <inheritdoc/>
    public void Run() => RunAsync().GetAwaiter().GetResult();

    /// <inheritdoc/>
    public async Task RunAsync()
    {
        string[] urls = { "https://example.org/demo", "" };
        foreach (string url in urls)
        {
            try
            {
                string result = await DownloadAsync(url);
                Console.WriteLine(result);
            }
            catch (ArgumentException error)
            {
                Console.WriteLine($"Ошибка ввода → {error.Message}");
            }
        }
    }

    private static async Task<string> DownloadAsync(string url)
    {
        if (string.IsNullOrWhiteSpace(url))
        {
            throw new ArgumentException("Укажи адрес.", nameof(url));
        }

        await Task.Delay(1000);
        return $"Имитация загрузки завершена → {url}";
    }
}
