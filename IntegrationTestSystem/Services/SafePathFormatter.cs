namespace IntegrationTestSystem.Services;

/// <summary>
/// Формирует безопасные для вывода пути без раскрытия имени пользователя и абсолютных каталогов.
/// </summary>
public static class SafePathFormatter
{
    /// <summary>
    /// Возвращает путь в безопасном виде для консоли и отчета.
    /// </summary>
    /// <param name="baseDirectory">Базовый каталог конфигурации.</param>
    /// <param name="path">Исходный путь.</param>
    /// <returns>Безопасное представление пути.</returns>
    public static string ToDisplayPath(string baseDirectory, string path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            return string.Empty;
        }

        string fullPath = GetFullPath(path);
        string fullBaseDirectory = GetFullPath(baseDirectory);

        if (IsPathInsideBaseDirectory(fullBaseDirectory, fullPath))
        {
            string relativePath = Path.GetRelativePath(fullBaseDirectory, fullPath);
            return "<configuration>/" + NormalizeSeparators(relativePath);
        }

        return "<external>/" + Path.GetFileName(path);
    }

    /// <summary>
    /// Заменяет чувствительные абсолютные пути в тексте.
    /// </summary>
    /// <param name="baseDirectory">Базовый каталог конфигурации.</param>
    /// <param name="text">Исходный текст.</param>
    /// <returns>Текст с замаскированными путями.</returns>
    public static string SanitizeText(string baseDirectory, string text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return text;
        }

        string fullBaseDirectory = GetFullPath(baseDirectory);
        string normalizedBaseDirectory = fullBaseDirectory.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        string displayBaseDirectory = "<config>";

        string sanitized = text.Replace(normalizedBaseDirectory, displayBaseDirectory, StringComparison.OrdinalIgnoreCase);
        sanitized = sanitized.Replace(NormalizeSeparators(normalizedBaseDirectory), displayBaseDirectory, StringComparison.OrdinalIgnoreCase);
        return sanitized;
    }

    /// <summary>
    /// Возвращает абсолютный путь без выброса исключений наружу.
    /// </summary>
    /// <param name="path">Исходный путь.</param>
    /// <returns>Абсолютный путь или исходное значение.</returns>
    private static string GetFullPath(string path)
    {
        try
        {
            return Path.GetFullPath(path);
        }
        catch (Exception)
        {
            return path;
        }
    }

    /// <summary>
    /// Проверяет, находится ли путь внутри базового каталога.
    /// </summary>
    /// <param name="baseDirectory">Базовый каталог.</param>
    /// <param name="path">Проверяемый путь.</param>
    /// <returns>Истина, если путь находится внутри базового каталога.</returns>
    private static bool IsPathInsideBaseDirectory(string baseDirectory, string path)
    {
        string normalizedBaseDirectory = baseDirectory.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar)
            + Path.DirectorySeparatorChar;
        string normalizedPath = path.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);

        return normalizedPath.StartsWith(normalizedBaseDirectory, StringComparison.OrdinalIgnoreCase)
            || string.Equals(normalizedPath, normalizedBaseDirectory.TrimEnd(Path.DirectorySeparatorChar), StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Приводит разделители пути к единому виду для отчета.
    /// </summary>
    /// <param name="path">Исходный путь.</param>
    /// <returns>Путь с прямыми разделителями.</returns>
    private static string NormalizeSeparators(string path)
    {
        return path.Replace('\\', '/');
    }
}
