using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

/// <summary>
/// Helpers to read, validate and save custom category files safely.
/// </summary>
public static class CustomCategoryFiles
{
    private const string FALLBACK_FILE_NAME = "categoria";
    private const string
        SHARE_SUBJECT = "Charadas - Categoría personalizada",
        SHARE_SUBJECT_EN = "Charades - Custom category",
        SHARE_TEXT = "Puedes agregar la categoría a Charadas en la sección de Crear categorías, pulsando el botón de Importar categoría y seleccionando el archivo.",
        SHARE_TEXT_EN = "You can add this category to Charades in the Category Creator, by pressing the Import Category button and selecting the file.";
    private static readonly HashSet<char> invalidFileNameChars = new(Path.GetInvalidFileNameChars())
    {
        // Characters invalid on Windows are also blocked on Android, so files can be shared between both.
        '/', '\\', ':', '*', '?', '"', '<', '>', '|'
    };
    private static readonly HashSet<string> reservedWindowsNames = new(StringComparer.OrdinalIgnoreCase)
    {
        "CON", "PRN", "AUX", "NUL",
        "COM1", "COM2", "COM3", "COM4", "COM5", "COM6", "COM7", "COM8", "COM9",
        "LPT1", "LPT2", "LPT3", "LPT4", "LPT5", "LPT6", "LPT7", "LPT8", "LPT9"
    };

    /// <summary>
    /// Removes the zero-width space TextMeshPro appends to input text, and surrounding whitespace.
    /// </summary>
    public static string Normalize(string text)
    {
        return text == null ? "" : text.Replace("​", "").Trim();
    }

    /// <summary>
    /// Builds a file name (without extension) that is valid on both Windows and Android from a category title.
    /// </summary>
    public static string GetSafeFileName(string title)
    {
        StringBuilder builder = new();
        foreach (char c in Normalize(title))
        {
            bool isInvalid = invalidFileNameChars.Contains(c) || char.IsControl(c) || char.IsWhiteSpace(c);
            builder.Append(isInvalid ? '_' : c);
        }
        string fileName = builder.ToString().TrimEnd('.'); // Windows does not allow trailing dots
        if (string.IsNullOrEmpty(fileName))
            return FALLBACK_FILE_NAME;
        if (reservedWindowsNames.Contains(fileName))
            return "_" + fileName;
        return fileName;
    }

    /// <summary>
    /// If not previously created, creates the folder that stores custom categories.
    /// </summary>
    public static void EnsureDirectory()
    {
        Directory.CreateDirectory(Const.customDirectory); // does nothing if it already exists
    }

    /// <summary>
    /// Reads and validates a custom category file.
    /// </summary>
    /// <returns>True if the file could be read and holds a valid category.</returns>
    public static bool TryLoad(string path, out Category category)
    {
        category = null;
        string json;
        try
        {
            json = File.ReadAllText(path);
        }
        catch (Exception e)
        {
            Debug.LogWarning($"Could not read custom category file {path}: {e.Message}");
            return false;
        }
        return TryParse(json, out category);
    }

    /// <summary>
    /// Removes a custom category from the selection and deletes its file.
    /// </summary>
    public static void Delete(Category category, string path)
    {
        Competition.RemoveCategory(category);
        File.Delete(path);
    }

    /// <summary>
    /// Opens the file explorer at the given folder, or at a file's folder with the file selected.
    /// </summary>
    public static void ShowInExplorer(string path)
    {
        path = path.Replace('/', '\\'); // explorer doesn't like front slashes
        string arguments = File.Exists(path) ? "/select," + path : path;
        System.Diagnostics.Process.Start("explorer.exe", arguments);
    }

    /// <returns>Path in which a custom category with the given title is saved.</returns>
    public static string GetPathForTitle(string title)
    {
        return Path.Combine(Const.customDirectory, GetSafeFileName(title) + ".json");
    }

    /// <summary>
    /// Parses and validates a custom category. Blank and repeated prompts are removed.
    /// </summary>
    /// <param name="json">Contents of the category file.</param>
    /// <param name="category">The cleaned category, if valid.</param>
    /// <returns>True if the category has a title and at least one prompt.</returns>
    public static bool TryParse(string json, out Category category)
    {
        category = null;
        if (string.IsNullOrWhiteSpace(json))
            return false;
        Category parsed;
        try
        {
            parsed = JsonUtility.FromJson<Category>(json);
        }
        catch (Exception)
        {
            return false;
        }
        if (parsed == null || string.IsNullOrEmpty(Normalize(parsed.title)))
            return false;
        parsed.questions = (parsed.questions ?? new List<string>())
            .Where(q => !string.IsNullOrEmpty(Normalize(q)))
            .Distinct()
            .ToList();
        if (parsed.questions.Count == 0)
            return false;
        parsed.description ??= "";
        if (string.IsNullOrEmpty(parsed.iconName))
            parsed.iconName = Const.DEFAULT_ICON;
        category = parsed;
        return true;
    }

    /// <summary>
    /// Checks whether another custom category already uses the given title (ignoring case).
    /// </summary>
    /// <param name="title">Title to look for.</param>
    /// <param name="ignoredPath">File to leave out of the check (the category being edited), or null.</param>
    public static bool IsTitleInUse(string title, string ignoredPath)
    {
        if (!Directory.Exists(Const.customDirectory))
            return false;
        string normalizedTitle = Normalize(title);
        foreach (string file in Directory.GetFiles(Const.customDirectory, "*.json"))
        {
            if (IsSamePath(file, ignoredPath))
                continue;
            if (TryLoad(file, out Category other) &&
                string.Equals(Normalize(other.title), normalizedTitle, StringComparison.OrdinalIgnoreCase))
                return true;
        }
        return false;
    }

    /// <summary>
    /// Checks whether saving to <paramref name="savePath"/> would overwrite a file other than <paramref name="ownPath"/>.
    /// </summary>
    public static bool WouldOverwriteOtherFile(string savePath, string ownPath)
    {
        return File.Exists(savePath) && !IsSamePath(savePath, ownPath);
    }

    /// <summary>
    /// Writes a category file. If the category was saved under a different path before, the old file is removed.
    /// The contents are written to a temporary file first, so a failed write never loses the original file.
    /// </summary>
    /// <param name="json">Category contents.</param>
    /// <param name="savePath">Where the category will be saved.</param>
    /// <param name="previousPath">Where the category was saved before (when editing), or null.</param>
    public static void Save(string json, string savePath, string previousPath)
    {
        string tempPath = savePath + ".tmp";
        File.WriteAllText(tempPath, json);
        if (!string.IsNullOrEmpty(previousPath) && File.Exists(previousPath))
            File.Delete(previousPath);
        if (File.Exists(savePath)) // same file as previousPath on case-insensitive file systems
            File.Delete(savePath);
        File.Move(tempPath, savePath);
    }

    /// <summary>
    /// Opens the system share sheet with a category file, explaining how to import it in the current language.
    /// </summary>
    public static void Share(string filePath)
    {
        bool english = Const.EnglishLocaleActive();
        new NativeShare().AddFile(filePath)
            .SetSubject(english ? SHARE_SUBJECT_EN : SHARE_SUBJECT)
            .SetText(english ? SHARE_TEXT_EN : SHARE_TEXT)
            .Share();
    }

    /// <returns>True if both paths point to the same file.</returns>
    public static bool IsSamePath(string a, string b)
    {
        if (string.IsNullOrEmpty(a) || string.IsNullOrEmpty(b))
            return false;
        StringComparison comparison = IsFileSystemCaseInsensitive() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
        return string.Equals(Path.GetFullPath(a), Path.GetFullPath(b), comparison);
    }

    private static bool IsFileSystemCaseInsensitive()
    {
        return Application.platform == RuntimePlatform.WindowsPlayer
            || Application.platform == RuntimePlatform.WindowsEditor
            || Application.platform == RuntimePlatform.OSXPlayer
            || Application.platform == RuntimePlatform.OSXEditor;
    }
}
