namespace IntegrationTestSystem.Models;

/// <summary>
/// Описывает настройки выполнения тестового запуска.
/// </summary>
public sealed class RunSettings
{
    /// <summary>
    /// Признак продолжения запуска после первой ошибки.
    /// </summary>
    public bool ContinueOnFail { get; set; } = true;
}