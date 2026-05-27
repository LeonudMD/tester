namespace IntegrationTestSystem.Models;

/// <summary>
/// Содержит полный результат тестового запуска.
/// </summary>
public sealed class TestRunResult
{
    /// <summary>
    /// Дата и время начала запуска.
    /// </summary>
    public DateTime StartedAt { get; set; }

    /// <summary>
    /// Дата и время завершения запуска.
    /// </summary>
    public DateTime FinishedAt { get; set; }

    /// <summary>
    /// Результаты выполнения команд.
    /// </summary>
    public List<CommandRunResult> Commands { get; set; } = new List<CommandRunResult>();

    /// <summary>
    /// Значение, показывающее, все ли команды пройдены успешно.
    /// </summary>
    public bool IsSuccessful
    {
        get
        {
            foreach (CommandRunResult command in Commands)
            {
                if (!command.IsSuccessful)
                {
                    return false;
                }
            }

            return true;
        }
    }
}