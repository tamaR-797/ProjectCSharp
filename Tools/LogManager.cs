namespace Tools;

using System;
using System.IO;
using System.Linq;
using System.Reflection;

/// <summary>
/// מנהל היומנים (Logging) עבור הפרויקט. מספק כתיבה וניקוי לוגים.
/// </summary>
public static class LogManager
{
    private const string _basePath = "Log";

    /// <summary>
    /// מחזיר את התיקיה הנוכחית לצורך כתיבת לוגים: bin/Log/YYYY-MM
    /// </summary>
    /// <returns>נתיב התיקיה.</returns>
    public static string GetCurrentFolder()
    {
        var month = DateTime.Now.ToString("yyyy-MM");
        var baseDir = AppContext.BaseDirectory;
        var path = Path.Combine(baseDir, _basePath, month);
        return path;
    }

    /// <summary>
    /// מחזיר את השם הקובץ הנוכחי ללוג ליום הנוכחי: bin/Log/YYYY-MM/DD.txt
    /// </summary>
    /// <returns>נתיב הקובץ המלא.</returns>
    public static string GetCurrentFileName()
    {
        var folder = GetCurrentFolder();
        var day = DateTime.Now.ToString("dd") + ".txt";
        return Path.Combine(folder, day);
    }

    /// <summary>
    /// כותב שורה ליומן בפורמט מדויק.
    /// פורמט: "{DateTime.Now}\t{project}.{funcName}:\t{message}".
    /// </summary>
    /// <param name="project">שם הפרויקט/מרכיב.</param>
    /// <param name="funcName">שם הפונקציה.</param>
    /// <param name="message">הודעת הלוג.</param>
    public static void WriteLog(string project, string funcName, string message)
    {
        try
        {
            var folder = GetCurrentFolder();
            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            var file = GetCurrentFileName();
            var line = $"{DateTime.Now}\t{project}.{funcName}:\t{message}{Environment.NewLine}";
            File.AppendAllText(file, line);
        }
        catch
        {
            // הכתיבה ללוג אף פעם לא תזרוק חריג כלפי המשתמש; שגיאות שקטות
        }
    }

    /// <summary>
    /// מנקה תיקיות לוג ישנות - מוחק כל תיקיה ותיקיות משנה שבהן החודש ישן יותר משני חודשים אחורה.
    /// </summary>
    public static void CleanupLogs()
    {
        try
        {
            var baseDir = Path.Combine(AppContext.BaseDirectory, _basePath);
            if (!Directory.Exists(baseDir))
                return;

            var threshold = DateTime.Now.AddMonths(-2);
            var dirs = Directory.GetDirectories(baseDir);
            foreach (var dir in dirs)
            {
                // שם התיקיה צריך להיות בפורמט YYYY-MM
                var name = Path.GetFileName(dir);
                if (DateTime.TryParseExact(name + "-01", "yyyy-MM-dd", null, System.Globalization.DateTimeStyles.None, out var dirDate))
                {
                    if (dirDate < new DateTime(threshold.Year, threshold.Month, 1))
                    {
                        try
                        {
                            Directory.Delete(dir, true);
                        }
                        catch
                        {
                            // שגיאות מחיקה מתעלמים מהן
                        }
                    }
                }
            }
        }
        catch
        {
            // שגיאות שקטות
        }
    }
}
