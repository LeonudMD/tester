namespace IntegrationTestSystem.Models;

/// <summary>
/// Содержит результат выполнения одной команды.
/// </summary>
public sealed class CommandRunResult
{
    /// <summary>
    /// Идентификатор команды.
    /// </summary>
    public string CommandId { get; set; } = string.Empty;

    /// <summary>
    /// Имя команды.
    /// </summary>
    public string CommandName { get; set; } = string.Empty;

    /// <summary>
    /// Описание назначения команды.
    /// </summary>
    public string CommandDescription { get; set; } = string.Empty;

    /// <summary>
    /// Имя сценария, если команда выполнялась внутри сценария.
    /// </summary>
    public string ScenarioName { get; set; } = string.Empty;

    /// <summary>
    /// Полная командная строка.
    /// </summary>
    public string CommandLine { get; set; } = string.Empty;

    /// <summary>
    /// Ожидаемый код завершения.
    /// </summary>
    public int ExpectedExitCode { get; set; }

    /// <summary>
    /// Фактический код завершения.
    /// </summary>
    public int ExitCode { get; set; }

    /// <summary>
    /// Значение, показывающее, завершилась ли команда по тайм-ауту.
    /// </summary>
    public bool IsTimeout { get; set; }

    /// <summary>
    /// Длительность выполнения.
    /// </summary>
    public TimeSpan Duration { get; set; }

    /// <summary>
    /// Порог медленного выполнения в миллисекундах.
    /// </summary>
    public int MaxDurationMilliseconds { get; set; }

    /// <summary>
    /// Стандартный вывод процесса.
    /// </summary>
    public string Output { get; set; } = string.Empty;

    /// <summary>
    /// Стандартный вывод ошибок процесса.
    /// </summary>
    public string Error { get; set; } = string.Empty;

    /// <summary>
    /// Значение, показывающее, пройдена ли команда успешно.
    /// </summary>
    public bool IsSuccessful
    {
        get
        {
            return !IsTimeout && ExitCode == ExpectedExitCode;
        }
    }

    /// <summary>
    /// Значение, показывающее, была ли команда медленной.
    /// </summary>
    public bool IsSlow
    {
        get
        {
            return MaxDurationMilliseconds > 0 && Duration.TotalMilliseconds > MaxDurationMilliseconds;
        }
    }
}