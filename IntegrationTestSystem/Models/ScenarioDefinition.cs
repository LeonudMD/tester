namespace IntegrationTestSystem.Models;

/// <summary>
/// Описывает сценарий, собранный из существующих идентификаторов команд.
/// </summary>
public sealed class ScenarioDefinition
{
    /// <summary>
    /// Уникальный идентификатор сценария.
    /// </summary>
    public string Id { get; set; } = string.Empty;

    /// <summary>
    /// Читаемое имя сценария.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Описание назначения сценария.
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// Идентификаторы команд, которые нужно выполнить.
    /// </summary>
    public List<string> CommandIds { get; set; } = new List<string>();

    /// <summary>
    /// Задержка между командами сценария в миллисекундах.
    /// </summary>
    public int DelayMilliseconds { get; set; }
}