using System.Net;
using System.Text;
using IntegrationTestSystem.Models;

namespace IntegrationTestSystem.Services;

/// <summary>
/// Формирует HTML-отчет по тестовому запуску.
/// </summary>
public sealed class HtmlReportBuilder
{
    /// <summary>
    /// Создает файл HTML-отчета.
    /// </summary>
    /// <param name="configuration">Конфигурация тестирования.</param>
    /// <param name="result">Результат тестового запуска.</param>
    /// <returns>Полный путь к отчету.</returns>
    public string Build(TestConfiguration configuration, TestRunResult result)
    {
        string directory = Path.GetDirectoryName(configuration.Report.HtmlPath) ?? Directory.GetCurrentDirectory();
        Directory.CreateDirectory(directory);

        StringBuilder html = new StringBuilder();
        html.AppendLine("<!doctype html>");
        html.AppendLine("<html lang=\"ru\">");
        html.AppendLine("<head>");
        html.AppendLine("  <meta charset=\"utf-8\">");
        html.AppendLine("  <title>Отчет интеграционного тестирования</title>");
        AppendStyles(html);
        html.AppendLine("</head>");
        html.AppendLine("<body><main>");
        AppendHeader(html, result);
        AppendSummary(html, result);
        AppendScenarioIndex(html, configuration, result);
        AppendStandaloneCommands(html, result);
        AppendScenarioGroups(html, configuration, result);
        html.AppendLine("</main></body>");
        html.AppendLine("</html>");

        File.WriteAllText(configuration.Report.HtmlPath, html.ToString(), Encoding.UTF8);
        return configuration.Report.HtmlPath;
    }

    /// <summary>
    /// Добавляет стили HTML-отчета.
    /// </summary>
    /// <param name="html">Буфер HTML.</param>
    private static void AppendStyles(StringBuilder html)
    {
        html.AppendLine("  <style>");
        html.AppendLine("    :root{--paper:#fbfaf6;--panel:#ffffff;--ink:#25231f;--muted:#706b61;--line:#ded8cc;--accent:#9b6a23;--ok:#257047;--fail:#b43a32;--slow:#8a6500;--soft:#f1ece2;}");
        html.AppendLine("    *{box-sizing:border-box;}");
        html.AppendLine("    html{scroll-behavior:smooth;}");
        html.AppendLine("    body{margin:0;background:var(--paper);color:var(--ink);font-family:Consolas,'Courier New',monospace;}");
        html.AppendLine("    main{max-width:1160px;margin:0 auto;padding:38px 24px 56px;}");
        html.AppendLine("    .page-header{border-bottom:1px solid var(--line);padding-bottom:22px;}");
        html.AppendLine("    .eyebrow{margin:0 0 8px;color:var(--accent);font-size:13px;text-transform:uppercase;letter-spacing:0;}");
        html.AppendLine("    h1{font-size:30px;font-weight:400;margin:0 0 10px;}");
        html.AppendLine("    h2{font-size:20px;font-weight:400;margin:32px 0 12px;}");
        html.AppendLine("    h3{font-size:17px;font-weight:400;margin:0 0 10px;}");
        html.AppendLine("    a{color:var(--accent);text-decoration:none;}");
        html.AppendLine("    a:hover{text-decoration:underline;}");
        html.AppendLine("    .muted{color:var(--muted);font-size:14px;}");
        html.AppendLine("    .summary{display:grid;grid-template-columns:repeat(5,minmax(130px,1fr));gap:12px;margin:24px 0 28px;}");
        html.AppendLine("    .tile{border:1px solid var(--line);background:var(--panel);padding:16px 18px;box-shadow:0 1px 0 rgba(0,0,0,.03);}");
        html.AppendLine("    .value{font-size:25px;color:var(--accent);margin-top:5px;}");
        html.AppendLine("    .ok{color:var(--ok);}.fail{color:var(--fail);}.slow{color:var(--slow);}");
        html.AppendLine("    .index{border:1px solid var(--line);background:var(--panel);padding:16px 18px;margin:0 0 26px;}");
        html.AppendLine("    .index-grid{display:grid;grid-template-columns:1.5fr .8fr .8fr .8fr;gap:8px;align-items:center;margin-top:10px;}");
        html.AppendLine("    .index-head{color:var(--muted);font-size:13px;border-bottom:1px solid var(--line);padding-bottom:6px;}");
        html.AppendLine("    .index-row{border-bottom:1px solid #eee7da;padding:7px 0;}");
        html.AppendLine("    .group{border:1px solid var(--line);background:rgba(255,255,255,.72);padding:18px;margin:18px 0 26px;}");
        html.AppendLine("    .group-head{display:flex;align-items:flex-start;justify-content:space-between;gap:16px;border-bottom:1px solid var(--line);padding-bottom:12px;margin-bottom:14px;}");
        html.AppendLine("    .group-title{margin:0;font-size:19px;font-weight:400;}");
        html.AppendLine("    .badge{border:1px solid currentColor;padding:4px 8px;font-size:13px;white-space:nowrap;}");
        html.AppendLine("    .command-card{border-left:4px solid var(--line);background:var(--panel);padding:14px 16px;margin:12px 0;}");
        html.AppendLine("    .command-card.ok-border{border-left-color:var(--ok);}");
        html.AppendLine("    .command-card.fail-border{border-left-color:var(--fail);}");
        html.AppendLine("    .command-card.slow-border{border-left-color:var(--slow);}");
        html.AppendLine("    .meta{display:grid;gap:5px;margin-top:8px;}");
        html.AppendLine("    details{margin-top:12px;border:1px solid var(--line);background:var(--soft);}");
        html.AppendLine("    summary{cursor:pointer;padding:10px 12px;color:var(--accent);user-select:none;}");
        html.AppendLine("    .log-block{padding:0 12px 12px;}");
        html.AppendLine("    .log-title{margin:10px 0 6px;color:var(--muted);font-size:13px;}");
        html.AppendLine("    pre{white-space:pre-wrap;background:#fffdf8;color:#25231f;padding:12px;border-left:3px solid var(--line);overflow:auto;margin:0;}");
        html.AppendLine("    @media(max-width:820px){main{padding:24px 14px 40px}.summary{grid-template-columns:1fr 1fr}.index-grid{grid-template-columns:1fr}.index-head{display:none}.group-head{display:block}.badge{display:inline-block;margin-top:10px;}}");
        html.AppendLine("  </style>");
    }

    /// <summary>
    /// Добавляет шапку отчета.
    /// </summary>
    private static void AppendHeader(StringBuilder html, TestRunResult result)
    {
        html.AppendLine("  <header class=\"page-header\">");
        html.AppendLine("    <p class=\"eyebrow\">Integration Terminal Tester</p>");
        html.AppendLine("    <h1>Отчет интеграционного тестирования</h1>");
        html.AppendLine("    <div class=\"muted\">" + Encode(result.StartedAt.ToString("yyyy-MM-dd HH:mm:ss")) + " - " + Encode(result.FinishedAt.ToString("yyyy-MM-dd HH:mm:ss")) + "</div>");
        html.AppendLine("  </header>");
    }

    /// <summary>
    /// Добавляет блок общей сводки.
    /// </summary>
    private static void AppendSummary(StringBuilder html, TestRunResult result)
    {
        html.AppendLine("  <section class=\"summary\">");
        AppendTile(html, "Всего", result.Commands.Count.ToString(), string.Empty);
        AppendTile(html, "Пройдено", CountPassed(result).ToString(), "ok");
        AppendTile(html, "Ошибки", CountFailed(result).ToString(), "fail");
        AppendTile(html, "Медленно", CountSlow(result).ToString(), "slow");
        AppendTile(html, "Статус", result.IsSuccessful ? "ПРОЙДЕНО" : "ЕСТЬ ОШИБКИ", result.IsSuccessful ? "ok" : "fail");
        html.AppendLine("  </section>");
    }

    /// <summary>
    /// Добавляет один блок сводки.
    /// </summary>
    private static void AppendTile(StringBuilder html, string title, string value, string cssClass)
    {
        html.AppendLine("    <div class=\"tile\"><div class=\"muted\">" + Encode(title) + "</div><div class=\"value " + cssClass + "\">" + Encode(value) + "</div></div>");
    }

    /// <summary>
    /// Добавляет индекс сценариев.
    /// </summary>
    private static void AppendScenarioIndex(StringBuilder html, TestConfiguration configuration, TestRunResult result)
    {
        html.AppendLine("  <section class=\"index\">");
        html.AppendLine("    <h2>Сводка по сценариям</h2>");
        html.AppendLine("    <div class=\"index-grid index-head\"><div>Сценарий</div><div>Статус</div><div>Пройдено</div><div>Медленно</div></div>");
        AppendIndexRow(html, "Отдельные команды", "standalone", GetStandaloneCommands(result));
        foreach (ScenarioDefinition scenario in configuration.Scenarios)
        {
            AppendIndexRow(html, scenario.Name, BuildAnchor(scenario.Name), GetScenarioCommands(result, scenario.Name));
        }

        html.AppendLine("  </section>");
    }

    /// <summary>
    /// Добавляет строку индекса.
    /// </summary>
    private static void AppendIndexRow(StringBuilder html, string title, string anchor, List<CommandRunResult> commands)
    {
        int passed = CountPassed(commands);
        int slow = CountSlow(commands);
        bool ok = IsGroupSuccessful(commands);
        html.AppendLine("    <div class=\"index-grid index-row\">");
        html.AppendLine("      <div><a href=\"#" + Encode(anchor) + "\">" + Encode(title) + "</a></div>");
        html.AppendLine("      <div class=\"" + (ok ? "ok" : "fail") + "\">" + (ok ? "ПРОЙДЕНО" : "ЕСТЬ ОШИБКИ") + "</div>");
        html.AppendLine("      <div>" + passed + "/" + commands.Count + "</div>");
        html.AppendLine("      <div class=\"" + (slow > 0 ? "slow" : "muted") + "\">" + slow + "</div>");
        html.AppendLine("    </div>");
    }

    /// <summary>
    /// Добавляет группу отдельных команд.
    /// </summary>
    private static void AppendStandaloneCommands(StringBuilder html, TestRunResult result)
    {
        AppendGroup(
            html,
            "standalone",
            "Отдельные команды",
            "Команды, запущенные напрямую из конфигурации.",
            GetStandaloneCommands(result));
    }

    /// <summary>
    /// Добавляет группы сценариев.
    /// </summary>
    private static void AppendScenarioGroups(StringBuilder html, TestConfiguration configuration, TestRunResult result)
    {
        foreach (ScenarioDefinition scenario in configuration.Scenarios)
        {
            string description = scenario.Description;
            if (string.IsNullOrWhiteSpace(description))
            {
                description = "Последовательность команд, выполненная как единый сценарий.";
            }

            AppendGroup(html, BuildAnchor(scenario.Name), "Сценарий: " + scenario.Name, description, GetScenarioCommands(result, scenario.Name));
        }
    }

    /// <summary>
    /// Добавляет группу результатов.
    /// </summary>
    private static void AppendGroup(StringBuilder html, string anchor, string title, string description, List<CommandRunResult> commands)
    {
        if (commands.Count == 0)
        {
            return;
        }

        bool isSuccessful = IsGroupSuccessful(commands);
        html.AppendLine("  <section class=\"group\" id=\"" + Encode(anchor) + "\">");
        html.AppendLine("    <div class=\"group-head\">");
        html.AppendLine("      <div>");
        html.AppendLine("        <h2 class=\"group-title\">" + Encode(title) + "</h2>");
        html.AppendLine("        <div class=\"muted\">" + Encode(description) + "</div>");
        html.AppendLine("      </div>");
        html.AppendLine("      <div class=\"badge " + (isSuccessful ? "ok" : "fail") + "\">" + (isSuccessful ? "ПРОЙДЕНО" : "ЕСТЬ ОШИБКИ") + "</div>");
        html.AppendLine("    </div>");

        foreach (CommandRunResult command in commands)
        {
            AppendCommand(html, command);
        }

        html.AppendLine("  </section>");
    }

    /// <summary>
    /// Добавляет один блок результата команды.
    /// </summary>
    private static void AppendCommand(StringBuilder html, CommandRunResult command)
    {
        string statusClass = GetStatusClass(command);
        string statusText = GetStatusText(command);
        string borderClass = GetBorderClass(command);

        html.AppendLine("    <article class=\"command-card " + borderClass + "\">");
        html.AppendLine("      <h3 class=\"" + statusClass + "\">" + Encode(statusText + " - " + command.CommandName) + "</h3>");
        if (!string.IsNullOrWhiteSpace(command.CommandDescription))
        {
            html.AppendLine("      <div class=\"muted\">" + Encode(command.CommandDescription) + "</div>");
        }

        html.AppendLine("      <div class=\"meta\">");
        html.AppendLine("        <div class=\"muted\">Команда: " + Encode(command.CommandLine) + "</div>");
        html.AppendLine("        <div class=\"muted\">Ожидаемый код: " + command.ExpectedExitCode + ", полученный код: " + command.ExitCode + ", длительность: " + command.Duration.TotalMilliseconds.ToString("0") + " мс" + BuildSlowLimitText(command) + "</div>");
        html.AppendLine("      </div>");
        AppendProcessLogs(html, command);
        html.AppendLine("    </article>");
    }

    /// <summary>
    /// Добавляет скрытый блок с логами процесса.
    /// </summary>
    private static void AppendProcessLogs(StringBuilder html, CommandRunResult command)
    {
        html.AppendLine("      <details>");
        html.AppendLine("        <summary>Показать логи процесса</summary>");
        html.AppendLine("        <div class=\"log-block\">");
        AppendOutput(html, "STDOUT", command.Output);
        AppendOutput(html, "STDERR", command.Error);
        html.AppendLine("        </div>");
        html.AppendLine("      </details>");
    }

    /// <summary>
    /// Добавляет вывод процесса.
    /// </summary>
    private static void AppendOutput(StringBuilder html, string title, string value)
    {
        html.AppendLine("          <div class=\"log-title\">" + Encode(title) + "</div>");
        if (string.IsNullOrWhiteSpace(value))
        {
            html.AppendLine("          <pre>Вывод отсутствует.</pre>");
            return;
        }

        html.AppendLine("          <pre>" + Encode(value) + "</pre>");
    }

    private static string GetStatusText(CommandRunResult command)
    {
        if (!command.IsSuccessful)
        {
            return "ОШИБКА";
        }

        if (command.IsSlow)
        {
            return "МЕДЛЕННО";
        }

        return "ПРОЙДЕНО";
    }

    private static string GetStatusClass(CommandRunResult command)
    {
        if (!command.IsSuccessful)
        {
            return "fail";
        }

        if (command.IsSlow)
        {
            return "slow";
        }

        return "ok";
    }

    private static string GetBorderClass(CommandRunResult command)
    {
        if (!command.IsSuccessful)
        {
            return "fail-border";
        }

        if (command.IsSlow)
        {
            return "slow-border";
        }

        return "ok-border";
    }

    private static string BuildSlowLimitText(CommandRunResult command)
    {
        if (command.MaxDurationMilliseconds <= 0)
        {
            return string.Empty;
        }

        return ", лимит: " + command.MaxDurationMilliseconds + " мс";
    }

    private static string BuildAnchor(string value)
    {
        StringBuilder anchor = new StringBuilder("group-");
        foreach (char symbol in value.ToLowerInvariant())
        {
            if (char.IsLetterOrDigit(symbol))
            {
                anchor.Append(symbol);
            }
            else if (symbol == ' ' || symbol == '-' || symbol == '_')
            {
                anchor.Append('-');
            }
        }

        return anchor.ToString();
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

    private static bool IsGroupSuccessful(List<CommandRunResult> commands)
    {
        foreach (CommandRunResult command in commands)
        {
            if (!command.IsSuccessful)
            {
                return false;
            }
        }

        return true;
    }

    private static int CountPassed(TestRunResult result)
    {
        return CountPassed(result.Commands);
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

    private static int CountFailed(TestRunResult result)
    {
        return result.Commands.Count - CountPassed(result);
    }

    private static int CountSlow(TestRunResult result)
    {
        return CountSlow(result.Commands);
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

    private static string Encode(string value)
    {
        return WebUtility.HtmlEncode(value);
    }
}
