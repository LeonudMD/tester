using IntegrationTestSystem.Models;
using IntegrationTestSystem.Services;
using IntegrationTestSystem.Ui;

namespace IntegrationTestSystem;

/// <summary>
/// Точка входа утилиты интеграционного тестирования.
/// </summary>
internal static class Program
{
    /// <summary>
    /// Загружает конфигурацию, запускает тесты и формирует HTML-отчет.
    /// </summary>
    /// <param name="args">Аргументы командной строки.</param>
    /// <returns>Ноль, если все тесты пройдены; иначе единица.</returns>
    private static int Main(string[] args)
    {
        ConsoleUi.WriteHeader();

        try
        {
            string configPath = GetConfigPath(args);
            ConfigurationReader configurationReader = new ConfigurationReader();
            TestConfiguration configuration = configurationReader.Read(configPath);

            ConsoleUi.WriteContext("Конфигурация", SafePathFormatter.ToDisplayPath(configuration.BaseDirectory, Path.GetFullPath(configPath)));
            ConsoleUi.WriteContext("Целевая DLL", SafePathFormatter.ToDisplayPath(configuration.BaseDirectory, configuration.Target.DllPath));
            ConsoleUi.WriteEmptyLine();

            ConsoleUi.WriteSection("Запуск проверок");

            TestExecutor executor = new TestExecutor(new ProcessRunner(), ConsoleUi.WriteLoading, ConsoleUi.WriteStep);
            TestRunResult result = executor.Run(configuration);

            HtmlReportBuilder reportBuilder = new HtmlReportBuilder();
            string reportPath = reportBuilder.Build(configuration, result);
            JsonReportBuilder jsonReportBuilder = new JsonReportBuilder();
            string jsonReportPath = jsonReportBuilder.Build(configuration, result);

            ConsoleUi.WriteEmptyLine();
            ConsoleUi.WriteResult(result);
            ConsoleUi.WriteContext("HTML-отчет", SafePathFormatter.ToDisplayPath(configuration.BaseDirectory, reportPath));
            ConsoleUi.WriteContext("JSON-отчет", SafePathFormatter.ToDisplayPath(configuration.BaseDirectory, jsonReportPath));

            if (result.IsSuccessful)
            {
                return 0;
            }

            return 1;
        }
        catch (Exception exception)
        {
            ConsoleUi.WriteError(exception.Message);
            return 1;
        }
    }

    /// <summary>
    /// Получает путь к конфигурации из аргументов командной строки.
    /// </summary>
    /// <param name="args">Аргументы командной строки.</param>
    /// <returns>Путь к файлу конфигурации.</returns>
    private static string GetConfigPath(string[] args)
    {
        if (args.Length >= 2 && args[0].Equals("--config", StringComparison.OrdinalIgnoreCase))
        {
            return args[1];
        }

        if (args.Length == 1)
        {
            return args[0];
        }

        if (File.Exists("tester-config.jsonc"))
        {
            return "tester-config.jsonc";
        }

        return "tester-config.json";
    }
}

