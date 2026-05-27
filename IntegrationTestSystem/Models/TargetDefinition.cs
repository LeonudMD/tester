namespace IntegrationTestSystem.Models;

/// <summary>
/// Описывает терминальное приложение, которое будет тестироваться.
/// </summary>
public sealed class TargetDefinition
{
    /// <summary>
    /// Путь к тестируемой DLL.
    /// </summary>
    public string DllPath { get; set; } = string.Empty;

    /// <summary>
    /// Путь к исполняемому файлу запуска.
    /// </summary>
    public string RunnerPath { get; set; } = "dotnet";
}