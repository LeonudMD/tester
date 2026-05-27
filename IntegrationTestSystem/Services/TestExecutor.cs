using IntegrationTestSystem.Models;

namespace IntegrationTestSystem.Services;

/// <summary>
/// Выполняет отдельные команды и сценарии.
/// </summary>
public sealed class TestExecutor
{
    /// <summary>
    /// Инициализирует новый экземпляр класса <see cref="TestExecutor"/>.
    /// </summary>
    /// <param name="processRunner">Средство запуска процессов.</param>
    /// <param name="writeLoading">Обработчик вывода текущей выполняемой задачи.</param>
    /// <param name="writeStep">Обработчик вывода шага в консоль.</param>
    public TestExecutor(
        ProcessRunner processRunner,
        Action<string, int, int, int> writeLoading,
        Action<CommandRunResult, int, int> writeStep)
    {
        this.processRunner = processRunner;
        this.writeLoading = writeLoading;
        this.writeStep = writeStep;
    }

    /// <summary>
    /// Запускает все настроенные тесты.
    /// </summary>
    /// <param name="configuration">Конфигурация тестирования.</param>
    /// <returns>Полный результат тестового запуска.</returns>
    public TestRunResult Run(TestConfiguration configuration)
    {
        TestRunResult runResult = new TestRunResult();
        runResult.StartedAt = DateTime.Now;
        int totalSteps = CountTotalSteps(configuration);

        foreach (CommandDefinition command in configuration.Commands)
        {
            int currentStep = runResult.Commands.Count + 1;
            CommandRunResult result = RunCommandWithLoading(configuration, command, string.Empty, currentStep, totalSteps);
            runResult.Commands.Add(result);
            writeStep(result, runResult.Commands.Count, totalSteps);
            if (ShouldStop(configuration, result))
            {
                runResult.FinishedAt = DateTime.Now;
                return runResult;
            }
        }

        Dictionary<string, CommandDefinition> commandById = BuildCommandMap(configuration.Commands);
        foreach (ScenarioDefinition scenario in configuration.Scenarios)
        {
            RunScenario(configuration, scenario, commandById, runResult, totalSteps);
            if (ShouldStop(configuration, runResult))
            {
                runResult.FinishedAt = DateTime.Now;
                return runResult;
            }
        }

        runResult.FinishedAt = DateTime.Now;
        return runResult;
    }

    /// <summary>
    /// Запускает один настроенный сценарий.
    /// </summary>
    /// <param name="configuration">Конфигурация тестирования.</param>
    /// <param name="scenario">Описание сценария.</param>
    /// <param name="commandById">Словарь для поиска команд.</param>
    /// <param name="runResult">Полный результат тестового запуска.</param>
    private void RunScenario(
        TestConfiguration configuration,
        ScenarioDefinition scenario,
        Dictionary<string, CommandDefinition> commandById,
        TestRunResult runResult,
        int totalSteps)
    {
        foreach (string commandId in scenario.CommandIds)
        {
            CommandDefinition command = commandById[commandId];
            int currentStep = runResult.Commands.Count + 1;
            CommandRunResult result = RunCommandWithLoading(configuration, command, scenario.Name, currentStep, totalSteps);
            runResult.Commands.Add(result);
            writeStep(result, runResult.Commands.Count, totalSteps);
            if (ShouldStop(configuration, result))
            {
                return;
            }

            if (scenario.DelayMilliseconds > 0)
            {
                Thread.Sleep(scenario.DelayMilliseconds);
            }
        }
    }

    /// <summary>
    /// Проверяет, нужно ли остановить выполнение после результата команды.
    /// </summary>
    /// <param name="configuration">Конфигурация тестирования.</param>
    /// <param name="result">Результат команды.</param>
    /// <returns>Истина, если запуск нужно остановить.</returns>
    private static bool ShouldStop(TestConfiguration configuration, CommandRunResult result)
    {
        return !configuration.Run.ContinueOnFail && !result.IsSuccessful;
    }

    /// <summary>
    /// Проверяет, нужно ли остановить выполнение после последних результатов.
    /// </summary>
    /// <param name="configuration">Конфигурация тестирования.</param>
    /// <param name="result">Результат тестового запуска.</param>
    /// <returns>Истина, если запуск нужно остановить.</returns>
    private static bool ShouldStop(TestConfiguration configuration, TestRunResult result)
    {
        if (configuration.Run.ContinueOnFail || result.Commands.Count == 0)
        {
            return false;
        }

        return !result.Commands[result.Commands.Count - 1].IsSuccessful;
    }

    /// <summary>
    /// Запускает команду и показывает индикатор текущего выполнения.
    /// </summary>
    /// <param name="configuration">Конфигурация тестирования.</param>
    /// <param name="command">Описание команды.</param>
    /// <param name="scenarioName">Имя сценария или пустая строка.</param>
    /// <param name="currentStep">Текущий номер шага.</param>
    /// <param name="totalSteps">Общее количество шагов.</param>
    /// <returns>Результат выполнения команды.</returns>
    private CommandRunResult RunCommandWithLoading(
        TestConfiguration configuration,
        CommandDefinition command,
        string scenarioName,
        int currentStep,
        int totalSteps)
    {
        string displayName = BuildDisplayName(command, scenarioName);
        Task<CommandRunResult> task = Task.Run(() => processRunner.Run(configuration, command, scenarioName));
        int frameIndex = 0;

        while (!task.Wait(120))
        {
            writeLoading(displayName, currentStep, totalSteps, frameIndex);
            frameIndex++;
        }

        return task.GetAwaiter().GetResult();
    }

    /// <summary>
    /// Формирует название команды для вывода в консоль.
    /// </summary>
    /// <param name="command">Описание команды.</param>
    /// <param name="scenarioName">Имя сценария или пустая строка.</param>
    /// <returns>Название команды для вывода.</returns>
    private static string BuildDisplayName(CommandDefinition command, string scenarioName)
    {
        if (string.IsNullOrWhiteSpace(scenarioName))
        {
            return command.Name;
        }

        return scenarioName + " / " + command.Name;
    }

    /// <summary>
    /// Создает словарь для поиска описаний команд.
    /// </summary>
    /// <param name="commands">Описания команд.</param>
    /// <returns>Словарь поиска.</returns>
    private static Dictionary<string, CommandDefinition> BuildCommandMap(List<CommandDefinition> commands)
    {
        Dictionary<string, CommandDefinition> commandById = new Dictionary<string, CommandDefinition>(StringComparer.OrdinalIgnoreCase);
        foreach (CommandDefinition command in commands)
        {
            commandById.Add(command.Id, command);
        }

        return commandById;
    }

    /// <summary>
    /// Подсчитывает общее количество шагов запуска.
    /// </summary>
    /// <param name="configuration">Конфигурация тестирования.</param>
    /// <returns>Количество шагов.</returns>
    private static int CountTotalSteps(TestConfiguration configuration)
    {
        int totalSteps = configuration.Commands.Count;
        foreach (ScenarioDefinition scenario in configuration.Scenarios)
        {
            totalSteps += scenario.CommandIds.Count;
        }

        return totalSteps;
    }

    private readonly ProcessRunner processRunner;
    private readonly Action<string, int, int, int> writeLoading;
    private readonly Action<CommandRunResult, int, int> writeStep;
}

