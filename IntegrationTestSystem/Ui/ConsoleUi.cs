using IntegrationTestSystem.Models;

namespace IntegrationTestSystem.Ui;

/// <summary>
/// Предоставляет минималистичный консольный вывод в ретро-стиле.
/// </summary>
public static class ConsoleUi
{
    /// <summary>
    /// Выводит заголовок приложения.
    /// </summary>
    public static void WriteHeader()
    {
        Reset();

        SafeSetForegroundColor(ConsoleColor.DarkYellow);
        Console.WriteLine();
        Console.WriteLine("  Система интеграционного тестирования");

        SafeSetForegroundColor(ConsoleColor.DarkGray);
        Console.WriteLine("  проверка команд программы через DLL");
        Console.WriteLine("  " + new string('─', 56));

        Reset();
    }

    /// <summary>
    /// Выводит строку с названием и значением.
    /// </summary>
    /// <param name="label">Название значения.</param>
    /// <param name="value">Значение.</param>
    public static void WriteContext(string label, string value)
    {
        string safeLabel = SanitizeSingleLine(label, MaxDisplayTextLength);
        string safeValue = SanitizeSingleLine(value, MaxDisplayTextLength);

        SafeSetForegroundColor(ConsoleColor.DarkGray);
        Console.Write("  " + safeLabel.PadRight(LabelWidth));

        SafeSetForegroundColor(ConsoleColor.Gray);
        Console.WriteLine(safeValue);

        Reset();
    }

    /// <summary>
    /// Выводит заголовок секции.
    /// </summary>
    /// <param name="title">Название секции.</param>
    public static void WriteSection(string title)
    {
        string safeTitle = SanitizeSingleLine(title, MaxDisplayTextLength);

        SafeSetForegroundColor(ConsoleColor.DarkYellow);
        Console.WriteLine("  " + safeTitle);

        SafeSetForegroundColor(ConsoleColor.DarkGray);
        Console.WriteLine("  " + new string('─', 56));

        Reset();
    }

    /// <summary>
    /// Выводит пустую строку.
    /// </summary>
    public static void WriteEmptyLine()
    {
        Console.WriteLine();
    }

    /// <summary>
    /// Выводит индикатор текущей выполняемой задачи.
    /// </summary>
    /// <param name="name">Название задачи.</param>
    /// <param name="currentStep">Текущий номер шага.</param>
    /// <param name="totalSteps">Общее количество шагов.</param>
    /// <param name="frameIndex">Номер кадра индикатора.</param>
    public static void WriteLoading(string name, int currentStep, int totalSteps, int frameIndex)
    {
        if (!CanUseInteractiveConsole())
        {
            return;
        }

        string safeName = SanitizeSingleLine(name, MaxDisplayTextLength);
        char frame = GetLoadingFrame(frameIndex);

        string line = "  " + frame + "  выполняется " + currentStep + "/" + totalSteps + "  " + safeName;

        TrySetCursorVisible(false);
        ClearCurrentLine();

        SafeSetForegroundColor(ConsoleColor.DarkYellow);
        Console.Write(line);

        ResetColorOnly();
    }

    /// <summary>
    /// Выводит результат одного шага тестирования.
    /// </summary>
    /// <param name="result">Результат выполнения команды.</param>
    /// <param name="currentStep">Текущий номер шага.</param>
    /// <param name="totalSteps">Общее количество шагов.</param>
    public static void WriteStep(CommandRunResult result, int currentStep, int totalSteps)
    {
        string name = BuildStepName(result);

        if (CanUseInteractiveConsole())
        {
            ClearCurrentLine();
        }

        TrySetCursorVisible(true);

        SafeSetForegroundColor(GetStepColor(result));
        Console.Write(GetStepLabel(result));

        ResetColorOnly();

        SafeSetForegroundColor(ConsoleColor.Gray);
        Console.WriteLine(name);

        SafeSetForegroundColor(ConsoleColor.DarkGray);
        Console.WriteLine("        шаг " + currentStep + "/" + totalSteps + ", код " + result.ExitCode + ", " + result.Duration.TotalMilliseconds.ToString("0") + " мс");

        Reset();
    }

    /// <summary>
    /// Выводит итоговый результат запуска.
    /// </summary>
    /// <param name="result">Результат тестового запуска.</param>
    public static void WriteResult(TestRunResult result)
    {
        int passed = CountPassed(result);
        int failed = result.Commands.Count - passed;
        int slow = CountSlow(result);

        SafeSetForegroundColor(ConsoleColor.DarkGray);
        Console.WriteLine("  " + new string('─', 56));

        SafeSetForegroundColor(result.IsSuccessful ? ConsoleColor.Green : ConsoleColor.Red);
        Console.WriteLine(result.IsSuccessful ? "  ИТОГ  ПРОЙДЕНО" : "  ИТОГ  ЕСТЬ ОШИБКИ");

        SafeSetForegroundColor(ConsoleColor.DarkGray);
        Console.Write("  ");
        Console.Write("всего " + result.Commands.Count);
        Console.Write("   ");

        SafeSetForegroundColor(ConsoleColor.Green);
        Console.Write("пройдено " + passed);
        Console.Write("   ");

        SafeSetForegroundColor(failed == 0 ? ConsoleColor.DarkGray : ConsoleColor.Red);
        Console.Write("ошибки " + failed);
        Console.Write("   ");

        SafeSetForegroundColor(slow == 0 ? ConsoleColor.DarkGray : ConsoleColor.Yellow);
        Console.WriteLine("медленно " + slow);

        Reset();
    }

    /// <summary>
    /// Выводит сообщение об ошибке.
    /// </summary>
    /// <param name="message">Сообщение об ошибке.</param>
    public static void WriteError(string message)
    {
        string safeMessage = SanitizeMultiline(message, MaxErrorTextLength);

        Console.WriteLine();

        SafeSetForegroundColor(ConsoleColor.Red);
        Console.WriteLine("  ОШИБКА");

        SafeSetForegroundColor(ConsoleColor.Gray);
        WriteIndentedMultiline(safeMessage, "  ");

        Reset();
    }

    /// <summary>
    /// Восстанавливает состояние консоли.
    /// </summary>
    public static void Reset()
    {
        TrySetCursorVisible(true);
        ResetColorOnly();
    }

    /// <summary>
    /// Формирует отображаемое название шага.
    /// </summary>
    /// <param name="result">Результат выполнения команды.</param>
    /// <returns>Название шага для консоли.</returns>
    private static string BuildStepName(CommandRunResult result)
    {
        string commandName = SanitizeSingleLine(result.CommandName, MaxDisplayTextLength);
        string scenarioName = SanitizeSingleLine(result.ScenarioName, MaxDisplayTextLength);

        if (string.IsNullOrWhiteSpace(scenarioName))
        {
            return commandName;
        }

        return scenarioName + " / " + commandName;
    }

    /// <summary>
    /// Очищает текущую строку консоли.
    /// </summary>
    private static void ClearCurrentLine()
    {
        if (!CanUseInteractiveConsole())
        {
            return;
        }

        Console.Write("\r" + new string(' ', GetSafeWindowWidth()) + "\r");
    }

    /// <summary>
    /// Возвращает безопасную ширину строки консоли.
    /// </summary>
    /// <returns>Ширина строки.</returns>
    private static int GetSafeWindowWidth()
    {
        try
        {
            if (!CanUseInteractiveConsole())
            {
                return DefaultWindowWidth;
            }

            return Math.Max(1, Console.WindowWidth - 1);
        }
        catch (IOException)
        {
            return DefaultWindowWidth;
        }
        catch (InvalidOperationException)
        {
            return DefaultWindowWidth;
        }
        catch (PlatformNotSupportedException)
        {
            return DefaultWindowWidth;
        }
    }

    /// <summary>
    /// Безопасно меняет видимость курсора.
    /// </summary>
    /// <param name="isVisible">Признак видимости курсора.</param>
    private static void TrySetCursorVisible(bool isVisible)
    {
        try
        {
            if (CanUseInteractiveConsole())
            {
                Console.CursorVisible = isVisible;
            }
        }
        catch (IOException)
        {
        }
        catch (InvalidOperationException)
        {
        }
        catch (PlatformNotSupportedException)
        {
        }
    }

    /// <summary>
    /// Безопасно задает цвет текста.
    /// </summary>
    /// <param name="color">Цвет текста.</param>
    private static void SafeSetForegroundColor(ConsoleColor color)
    {
        try
        {
            Console.ForegroundColor = color;
        }
        catch (IOException)
        {
        }
        catch (InvalidOperationException)
        {
        }
        catch (PlatformNotSupportedException)
        {
        }
    }

    /// <summary>
    /// Безопасно сбрасывает цвет текста.
    /// </summary>
    private static void ResetColorOnly()
    {
        try
        {
            Console.ResetColor();
        }
        catch (IOException)
        {
        }
        catch (InvalidOperationException)
        {
        }
        catch (PlatformNotSupportedException)
        {
        }
    }

    /// <summary>
    /// Проверяет, доступен ли интерактивный консольный вывод.
    /// </summary>
    /// <returns>Значение, показывающее, можно ли использовать интерактивные возможности консоли.</returns>
    private static bool CanUseInteractiveConsole()
    {
        return !Console.IsOutputRedirected;
    }

    /// <summary>
    /// Возвращает кадр индикатора загрузки.
    /// </summary>
    /// <param name="frameIndex">Номер кадра.</param>
    /// <returns>Символ кадра.</returns>
    private static char GetLoadingFrame(int frameIndex)
    {
        int index = frameIndex % LoadingFrames.Length;

        if (index < 0)
        {
            index += LoadingFrames.Length;
        }

        return LoadingFrames[index];
    }

    /// <summary>
    /// Подсчитывает успешно пройденные команды.
    /// </summary>
    /// <param name="result">Результат тестового запуска.</param>
    /// <returns>Количество успешных команд.</returns>
    private static int CountPassed(TestRunResult result)
    {
        int count = 0;

        foreach (CommandRunResult command in result.Commands)
        {
            if (command.IsSuccessful)
            {
                count++;
            }
        }

        return count;
    }

    /// <summary>
    /// Подсчитывает медленные команды.
    /// </summary>
    /// <param name="result">Результат тестового запуска.</param>
    /// <returns>Количество медленных команд.</returns>
    private static int CountSlow(TestRunResult result)
    {
        int count = 0;

        foreach (CommandRunResult command in result.Commands)
        {
            if (command.IsSlow)
            {
                count++;
            }
        }

        return count;
    }

    /// <summary>
    /// Возвращает цвет статуса шага.
    /// </summary>
    /// <param name="result">Результат выполнения команды.</param>
    /// <returns>Цвет консоли.</returns>
    private static ConsoleColor GetStepColor(CommandRunResult result)
    {
        if (!result.IsSuccessful)
        {
            return ConsoleColor.Red;
        }

        if (result.IsSlow)
        {
            return ConsoleColor.Yellow;
        }

        return ConsoleColor.Green;
    }

    /// <summary>
    /// Возвращает текст статуса шага.
    /// </summary>
    /// <param name="result">Результат выполнения команды.</param>
    /// <returns>Текст статуса.</returns>
    private static string GetStepLabel(CommandRunResult result)
    {
        if (!result.IsSuccessful)
        {
            return "  FAIL  ";
        }

        if (result.IsSlow)
        {
            return "  SLOW  ";
        }

        return "  ОК    ";
    }

    /// <summary>
    /// Подготавливает строку для безопасного однострочного вывода в консоль.
    /// </summary>
    /// <param name="value">Исходное значение.</param>
    /// <param name="maxLength">Максимальная длина.</param>
    /// <returns>Безопасная строка.</returns>
    private static string SanitizeSingleLine(string? value, int maxLength)
    {
        string safeValue = SanitizeControlCharacters(value, preserveLineBreaks: false);

        if (safeValue.Length <= maxLength)
        {
            return safeValue;
        }

        return safeValue.Substring(0, maxLength) + "...";
    }

    /// <summary>
    /// Подготавливает многострочный текст для безопасного вывода в консоль.
    /// </summary>
    /// <param name="value">Исходное значение.</param>
    /// <param name="maxLength">Максимальная длина.</param>
    /// <returns>Безопасный текст.</returns>
    private static string SanitizeMultiline(string? value, int maxLength)
    {
        string safeValue = SanitizeControlCharacters(value, preserveLineBreaks: true);

        if (safeValue.Length <= maxLength)
        {
            return safeValue;
        }

        return safeValue.Substring(0, maxLength) + Environment.NewLine + "... сообщение обрезано ...";
    }

    /// <summary>
    /// Удаляет управляющие символы, которые могут ломать вывод терминала.
    /// </summary>
    /// <param name="value">Исходное значение.</param>
    /// <param name="preserveLineBreaks">Признак сохранения переносов строк.</param>
    /// <returns>Текст без опасных управляющих символов.</returns>
    private static string SanitizeControlCharacters(string? value, bool preserveLineBreaks)
    {
        if (string.IsNullOrEmpty(value))
        {
            return string.Empty;
        }

        char[] buffer = new char[value.Length];
        int index = 0;

        foreach (char symbol in value)
        {
            if (symbol == '\r' || symbol == '\n')
            {
                buffer[index] = preserveLineBreaks ? symbol : ' ';
                index++;
                continue;
            }

            if (symbol == '\t')
            {
                buffer[index] = ' ';
                index++;
                continue;
            }

            if (char.IsControl(symbol))
            {
                continue;
            }

            buffer[index] = symbol;
            index++;
        }

        return new string(buffer, 0, index);
    }

    /// <summary>
    /// Выводит многострочный текст с отступом.
    /// </summary>
    /// <param name="value">Текст.</param>
    /// <param name="indent">Отступ.</param>
    private static void WriteIndentedMultiline(string value, string indent)
    {
        string[] lines = value.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');

        foreach (string line in lines)
        {
            Console.WriteLine(indent + line);
        }
    }

    private const int LabelWidth = 14;
    private const int DefaultWindowWidth = 120;
    private const int MaxDisplayTextLength = 500;
    private const int MaxErrorTextLength = 4_000;

    private static readonly char[] LoadingFrames = new[] { '-', '\\', '|', '/' };
}