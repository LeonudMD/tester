using System.Diagnostics;
using System.Text;
using IntegrationTestSystem.Models;

namespace IntegrationTestSystem.Services;

/// <summary>
/// Запускает целевые процессы и собирает их вывод.
/// </summary>
public sealed class ProcessRunner
{
    /// <summary>
    /// Запускает одну настроенную команду для целевой DLL.
    /// </summary>
    /// <param name="configuration">Конфигурация тестирования.</param>
    /// <param name="command">Описание команды.</param>
    /// <param name="scenarioName">Имя сценария или пустая строка.</param>
    /// <returns>Результат выполнения команды.</returns>
    public CommandRunResult Run(TestConfiguration configuration, CommandDefinition command, string scenarioName)
    {
        Stopwatch stopwatch = Stopwatch.StartNew();
        ProcessStartInfo startInfo = new ProcessStartInfo();
        startInfo.FileName = configuration.Target.RunnerPath;
        startInfo.Arguments = BuildArguments(configuration.Target.DllPath, command.Arguments);
        startInfo.UseShellExecute = false;
        startInfo.RedirectStandardOutput = true;
        startInfo.RedirectStandardError = true;
        startInfo.StandardOutputEncoding = Encoding.UTF8;
        startInfo.StandardErrorEncoding = Encoding.UTF8;
        startInfo.CreateNoWindow = true;

        using Process process = new Process();
        process.StartInfo = startInfo;

        process.Start();
        Task<string> outputTask = process.StandardOutput.ReadToEndAsync();
        Task<string> errorTask = process.StandardError.ReadToEndAsync();

        bool completed = process.WaitForExit(command.TimeoutSeconds * 1000);
        if (!completed)
        {
            process.Kill(true);
            process.WaitForExit();
        }

        stopwatch.Stop();

        CommandRunResult result = new CommandRunResult();
        result.CommandId = command.Id;
        result.CommandName = command.Name;
        result.CommandDescription = command.Description;
        result.ScenarioName = scenarioName;
        result.CommandLine = BuildDisplayCommandLine(configuration, command);
        result.ExpectedExitCode = command.ExpectedExitCode;
        result.ExitCode = completed ? process.ExitCode : -1;
        result.IsTimeout = !completed;
        result.Duration = stopwatch.Elapsed;
        result.MaxDurationMilliseconds = command.MaxDurationMilliseconds;
        result.Output = SafePathFormatter.SanitizeText(configuration.BaseDirectory, outputTask.Result);
        result.Error = SafePathFormatter.SanitizeText(configuration.BaseDirectory, errorTask.Result);

        return result;
    }

    /// <summary>
    /// Формирует аргументы процесса для запуска DLL через dotnet.
    /// </summary>
    /// <param name="dllPath">Путь к целевой DLL.</param>
    /// <param name="commandArguments">Настроенные аргументы команды.</param>
    /// <returns>Строка аргументов процесса.</returns>
    private static string BuildArguments(string dllPath, string commandArguments)
    {
        string arguments = "\"" + dllPath + "\"";
        if (!string.IsNullOrWhiteSpace(commandArguments))
        {
            arguments += " " + commandArguments;
        }

        return arguments;
    }

    /// <summary>
    /// Формирует безопасную командную строку для вывода в консоль и отчет.
    /// </summary>
    /// <param name="configuration">Конфигурация тестирования.</param>
    /// <param name="command">Описание команды.</param>
    /// <returns>Безопасная командная строка.</returns>
    private static string BuildDisplayCommandLine(TestConfiguration configuration, CommandDefinition command)
    {
        string dllPath = SafePathFormatter.ToDisplayPath(configuration.BaseDirectory, configuration.Target.DllPath);
        return configuration.Target.RunnerPath + " \"" + dllPath + "\" " + command.Arguments;
    }
}
