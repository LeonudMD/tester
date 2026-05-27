using System.Text.Json;
using System.Text.Json.Serialization;
using IntegrationTestSystem.Models;

namespace IntegrationTestSystem.Services;

/// <summary>
/// Читает и проверяет JSONC-конфигурацию.
/// </summary>
public sealed class ConfigurationReader
{
    /// <summary>
    /// Читает конфигурацию из JSONC-файла.
    /// </summary>
    /// <param name="path">Путь к файлу конфигурации.</param>
    /// <returns>Загруженная конфигурация тестирования.</returns>
    public TestConfiguration Read(string path)
    {
        if (!File.Exists(path))
        {
            throw new FileNotFoundException("Файл конфигурации не найден.", path);
        }

        string json = File.ReadAllText(path);
        JsonSerializerOptions options = CreateOptions();
        Dictionary<string, string> variables = ResolveVariables(ExtractVariables(json));
        string preparedJson = ReplaceVariables(json, variables, true);

        TestConfiguration? configuration = JsonSerializer.Deserialize<TestConfiguration>(preparedJson, options);
        if (configuration == null)
        {
            throw new InvalidOperationException("Файл конфигурации пустой или содержит некорректный JSONC.");
        }

        configuration.BaseDirectory = Path.GetDirectoryName(Path.GetFullPath(path)) ?? Directory.GetCurrentDirectory();
        ApplyVariables(configuration, variables);
        configuration.Target.DllPath = ResolvePath(configuration.BaseDirectory, configuration.Target.DllPath);
        configuration.Report.HtmlPath = ResolvePath(configuration.BaseDirectory, configuration.Report.HtmlPath);
        configuration.Report.JsonPath = ResolvePath(configuration.BaseDirectory, configuration.Report.JsonPath);

        Validate(configuration);
        return configuration;
    }

    /// <summary>
    /// Создает настройки чтения JSONC.
    /// </summary>
    /// <returns>Настройки JSON-сериализации.</returns>
    private static JsonSerializerOptions CreateOptions()
    {
        JsonSerializerOptions options = new JsonSerializerOptions();
        options.PropertyNameCaseInsensitive = true;
        options.ReadCommentHandling = JsonCommentHandling.Skip;
        options.AllowTrailingCommas = true;
        options.NumberHandling = JsonNumberHandling.AllowReadingFromString;
        return options;
    }

    /// <summary>
    /// Извлекает переменные из JSONC-текста.
    /// </summary>
    /// <param name="json">Исходный JSONC-текст.</param>
    /// <returns>Словарь переменных.</returns>
    private static Dictionary<string, string> ExtractVariables(string json)
    {
        Dictionary<string, string> variables = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        JsonDocumentOptions options = new JsonDocumentOptions();
        options.CommentHandling = JsonCommentHandling.Skip;
        options.AllowTrailingCommas = true;

        using JsonDocument document = JsonDocument.Parse(json, options);
        if (!document.RootElement.TryGetProperty("variables", out JsonElement variablesElement))
        {
            return variables;
        }

        foreach (JsonProperty property in variablesElement.EnumerateObject())
        {
            variables[property.Name] = property.Value.ToString();
        }

        return variables;
    }

    /// <summary>
    /// Выполняет подстановку переменных в строковые поля конфигурации.
    /// </summary>
    /// <param name="configuration">Экземпляр конфигурации.</param>
    /// <param name="variables">Переменные.</param>
    private static void ApplyVariables(TestConfiguration configuration, Dictionary<string, string> variables)
    {
        configuration.Target.DllPath = ReplaceVariables(configuration.Target.DllPath, variables);
        configuration.Target.RunnerPath = ReplaceVariables(configuration.Target.RunnerPath, variables);
        configuration.Report.HtmlPath = ReplaceVariables(configuration.Report.HtmlPath, variables);
        configuration.Report.JsonPath = ReplaceVariables(configuration.Report.JsonPath, variables);

        foreach (CommandDefinition command in configuration.Commands)
        {
            command.Id = ReplaceVariables(command.Id, variables);
            command.Name = ReplaceVariables(command.Name, variables);
            command.Description = ReplaceVariables(command.Description, variables);
            command.Arguments = ReplaceVariables(command.Arguments, variables);
        }

        foreach (ScenarioDefinition scenario in configuration.Scenarios)
        {
            scenario.Id = ReplaceVariables(scenario.Id, variables);
            scenario.Name = ReplaceVariables(scenario.Name, variables);
            scenario.Description = ReplaceVariables(scenario.Description, variables);
            for (int index = 0; index < scenario.CommandIds.Count; index++)
            {
                scenario.CommandIds[index] = ReplaceVariables(scenario.CommandIds[index], variables);
            }
        }
    }

    /// <summary>
    /// Подготавливает переменные с учетом ссылок на другие переменные.
    /// </summary>
    /// <param name="variables">Исходные переменные.</param>
    /// <returns>Подготовленные переменные.</returns>
    private static Dictionary<string, string> ResolveVariables(Dictionary<string, string> variables)
    {
        Dictionary<string, string> resolved = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

        foreach (KeyValuePair<string, string> variable in variables)
        {
            resolved[variable.Key] = variable.Value;
        }

        for (int pass = 0; pass < resolved.Count; pass++)
        {
            List<string> keys = new List<string>(resolved.Keys);
            foreach (string key in keys)
            {
                resolved[key] = ReplaceVariables(resolved[key], resolved);
            }
        }

        return resolved;
    }

    /// <summary>
    /// Заменяет выражения вида ${name} на значения переменных.
    /// </summary>
    /// <param name="value">Исходная строка.</param>
    /// <param name="variables">Переменные.</param>
    /// <returns>Строка после подстановки.</returns>
    private static string ReplaceVariables(string value, Dictionary<string, string> variables, bool ignoreUnknownVariables = false)
    {
        if (string.IsNullOrEmpty(value))
        {
            return value;
        }

        string result = value;
        int startIndex = result.IndexOf("${", StringComparison.Ordinal);
        while (startIndex >= 0)
        {
            int endIndex = result.IndexOf("}", startIndex, StringComparison.Ordinal);
            if (endIndex < 0)
            {
                break;
            }

            string name = result.Substring(startIndex + 2, endIndex - startIndex - 2);
            if (!variables.TryGetValue(name, out string? variableValue))
            {
                if (ignoreUnknownVariables)
                {
                    startIndex = result.IndexOf("${", endIndex + 1, StringComparison.Ordinal);
                    continue;
                }

                throw new InvalidOperationException("Неизвестная переменная конфигурации: " + name);
            }

            result = result.Substring(0, startIndex) + variableValue + result.Substring(endIndex + 1);
            startIndex = result.IndexOf("${", StringComparison.Ordinal);
        }

        return result;
    }

    /// <summary>
    /// Преобразует относительный путь в абсолютный.
    /// </summary>
    /// <param name="baseDirectory">Базовый каталог.</param>
    /// <param name="path">Исходный путь.</param>
    /// <returns>Преобразованный путь.</returns>
    private static string ResolvePath(string baseDirectory, string path)
    {
        if (Path.IsPathRooted(path))
        {
            return path;
        }

        return Path.GetFullPath(Path.Combine(baseDirectory, path));
    }

    /// <summary>
    /// Проверяет обязательные поля конфигурации.
    /// </summary>
    /// <param name="configuration">Экземпляр конфигурации.</param>
    private static void Validate(TestConfiguration configuration)
    {
        if (string.IsNullOrWhiteSpace(configuration.Target.DllPath))
        {
            throw new InvalidOperationException("Не указан путь к целевой DLL.");
        }

        if (!File.Exists(configuration.Target.DllPath))
        {
            throw new FileNotFoundException("Целевая DLL не найдена.", configuration.Target.DllPath);
        }

        if (configuration.Commands.Count == 0)
        {
            throw new InvalidOperationException("В конфигурации должна быть настроена хотя бы одна команда.");
        }

        HashSet<string> commandIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (CommandDefinition command in configuration.Commands)
        {
            if (string.IsNullOrWhiteSpace(command.Id))
            {
                throw new InvalidOperationException("У команды должен быть указан идентификатор.");
            }

            if (!commandIds.Add(command.Id))
            {
                throw new InvalidOperationException("Повторяющийся идентификатор команды: " + command.Id);
            }
        }

        foreach (ScenarioDefinition scenario in configuration.Scenarios)
        {
            foreach (string commandId in scenario.CommandIds)
            {
                if (!commandIds.Contains(commandId))
                {
                    throw new InvalidOperationException("Сценарий ссылается на неизвестную команду: " + commandId);
                }
            }
        }
    }
}
