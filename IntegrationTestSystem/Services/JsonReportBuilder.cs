using System.Text.Encodings.Web;
using System.Text.Json;
using IntegrationTestSystem.Models;

namespace IntegrationTestSystem.Services;

/// <summary>
/// Формирует JSON-отчет по тестовому запуску.
/// </summary>
public sealed class JsonReportBuilder
{
    /// <summary>
    /// Создает файл JSON-отчета.
    /// </summary>
    /// <param name="configuration">Конфигурация тестирования.</param>
    /// <param name="result">Результат тестового запуска.</param>
    /// <returns>Полный путь к отчету.</returns>
    public string Build(TestConfiguration configuration, TestRunResult result)
    {
        string directory = Path.GetDirectoryName(configuration.Report.JsonPath) ?? Directory.GetCurrentDirectory();
        Directory.CreateDirectory(directory);

        object report = new
        {
            startedAt = result.StartedAt,
            finishedAt = result.FinishedAt,
            status = result.IsSuccessful ? "passed" : "failed",
            summary = new
            {
                total = result.Commands.Count,
                passed = CountPassed(result.Commands),
                failed = CountFailed(result.Commands),
                slow = CountSlow(result.Commands)
            },
            target = new
            {
                dllPath = SafePathFormatter.ToDisplayPath(configuration.BaseDirectory, configuration.Target.DllPath),
                runnerPath = configuration.Target.RunnerPath
            },
            scenarios = BuildScenarioReports(configuration, result),
            commands = BuildCommandReports(result.Commands)
        };

        JsonSerializerOptions options = new JsonSerializerOptions();
        options.WriteIndented = true;
        options.Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping;

        File.WriteAllText(configuration.Report.JsonPath, JsonSerializer.Serialize(report, options));
        return configuration.Report.JsonPath;
    }

    /// <summary>
    /// Формирует данные по сценариям.
    /// </summary>
    private static List<object> BuildScenarioReports(TestConfiguration configuration, TestRunResult result)
    {
        List<object> scenarios = new List<object>();
        scenarios.Add(new
        {
            id = "standalone",
            name = "Отдельные команды",
            description = "Команды, запущенные напрямую из конфигурации.",
            summary = BuildSummary(GetStandaloneCommands(result)),
            commands = BuildCommandReports(GetStandaloneCommands(result))
        });

        foreach (ScenarioDefinition scenario in configuration.Scenarios)
        {
            List<CommandRunResult> commands = GetScenarioCommands(result, scenario.Name);
            scenarios.Add(new
            {
                id = scenario.Id,
                name = scenario.Name,
                description = scenario.Description,
                summary = BuildSummary(commands),
                commands = BuildCommandReports(commands)
            });
        }

        return scenarios;
    }

    /// <summary>
    /// Формирует данные по командам.
    /// </summary>
    private static List<object> BuildCommandReports(List<CommandRunResult> commands)
    {
        List<object> commandReports = new List<object>();
        foreach (CommandRunResult command in commands)
        {
            commandReports.Add(new
            {
                id = command.CommandId,
                name = command.CommandName,
                description = command.CommandDescription,
                scenario = command.ScenarioName,
                status = GetStatus(command),
                commandLine = command.CommandLine,
                expectedExitCode = command.ExpectedExitCode,
                exitCode = command.ExitCode,
                timeout = command.IsTimeout,
                durationMilliseconds = (int)command.Duration.TotalMilliseconds,
                maxDurationMilliseconds = command.MaxDurationMilliseconds,
                stdout = command.Output,
                stderr = command.Error
            });
        }

        return commandReports;
    }

    /// <summary>
    /// Формирует сводку по списку команд.
    /// </summary>
    private static object BuildSummary(List<CommandRunResult> commands)
    {
        return new
        {
            total = commands.Count,
            passed = CountPassed(commands),
            failed = CountFailed(commands),
            slow = CountSlow(commands),
            status = CountFailed(commands) == 0 ? "passed" : "failed"
        };
    }

    /// <summary>
    /// Возвращает статус команды.
    /// </summary>
    private static string GetStatus(CommandRunResult command)
    {
        if (!command.IsSuccessful)
        {
            return "failed";
        }

        if (command.IsSlow)
        {
            return "slow";
        }

        return "passed";
    }

    private static List<CommandRunResult> GetStandaloneCommands(TestRunResult result)
    {
        List<CommandRunResult> commands = new List<CommandRunResult>();
        foreach (CommandRunResult command in result.Commands)
        {
            if (string.IsNullOrWhiteSpace(command.ScenarioName))
            {
                commands.Add(command);
            }
        }

        return commands;
    }

    private static List<CommandRunResult> GetScenarioCommands(TestRunResult result, string scenarioName)
    {
        List<CommandRunResult> commands = new List<CommandRunResult>();
        foreach (CommandRunResult command in result.Commands)
        {
            if (command.ScenarioName == scenarioName)
            {
                commands.Add(command);
            }
        }

        return commands;
    }

    private static int CountPassed(List<CommandRunResult> commands)
    {
        int count = 0;
        foreach (CommandRunResult command in commands)
        {
            if (command.IsSuccessful)
            {
                count++;
            }
        }

        return count;
    }

    private static int CountFailed(List<CommandRunResult> commands)
    {
        return commands.Count - CountPassed(commands);
    }

    private static int CountSlow(List<CommandRunResult> commands)
    {
        int count = 0;
        foreach (CommandRunResult command in commands)
        {
            if (command.IsSlow)
            {
                count++;
            }
        }

        return count;
    }
}
