namespace IntegrationTestSystem.Models;

/// <summary>
/// Описывает настройки вывода отчетов.
/// </summary>
public sealed class ReportDefinition
{
    /// <summary>
    /// Путь к HTML-отчету.
    /// </summary>
    public string HtmlPath { get; set; } = "reports/integration-report.html";

    /// <summary>
    /// Путь к JSON-отчету.
    /// </summary>
    public string JsonPath { get; set; } = "reports/integration-report.json";
}