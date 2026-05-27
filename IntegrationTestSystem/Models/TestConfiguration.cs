namespace IntegrationTestSystem.Models;

/// <summary>
/// Корневая модель конфигурации интеграционного тестирования.
/// </summary>
public sealed class TestConfiguration
{
    /// <summary>
    /// Каталог, в котором находится файл конфигурации.
    /// </summary>
    public string BaseDirectory { get; set; } = string.Empty;

    /// <summary>
    /// Набор переменных для подстановки в строковые поля.
    /// </summary>
    public Dictionary<string, string> Variables { get; set; } = new Dictionary<string, string>();

    /// <summary>
    /// Настройки выполнения.
    /// </summary>
    public RunSettings Run { get; set; } = new RunSettings();

    /// <summary>
    /// Настройки целевого приложения.
    /// </summary>
    public TargetDefinition Target { get; set; } = new TargetDefinition();

    /// <summary>
    /// Настройки отчета.
    /// </summary>
    public ReportDefinition Report { get; set; } = new ReportDefinition();

    /// <summary>
    /// Описания команд.
    /// </summary>
    public List<CommandDefinition> Commands { get; set; } = new List<CommandDefinition>();

    /// <summary>
    /// Описания сценариев.
    /// </summary>
    public List<ScenarioDefinition> Scenarios { get; set; } = new List<ScenarioDefinition>();
}