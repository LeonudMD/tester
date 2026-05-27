namespace IntegrationTestSystem.Models;

/// <summary>
/// Описывает одну команду, которую можно выполнить для целевой DLL.
/// </summary>
public sealed class CommandDefinition
{
    /// <summary>
    /// Ууникальный идентификатор команды.
    /// </summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// Читаемое имя команды.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Описание назначения команды.
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Аргументы командной строки для целевой DLL.
    /// </summary>
    public string Arguments { get; set; } = string.Empty;

    /// <summary>
    /// Ожидаемый код завершения процесса.
    /// </summary>
    public int ExpectedExitCode { get; set; }

    /// <summary>
    /// Тайм-аут команды в секундах.
    /// </summary>
    public int TimeoutSeconds { get; set; } = 30;

    /// <summary>
    /// Порог медленного выполнения в миллисекундах.
    /// </summary>
    public int MaxDurationMilliseconds { get; set; }
}
