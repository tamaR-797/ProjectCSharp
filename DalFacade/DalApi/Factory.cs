namespace DalApi;

using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Xml.Linq;

/// <summary>
/// מפעל ליצירת מופע של ה-DAL בהתאם לקובץ התצורה "dal-config.xml".
/// המפעל טען במבנה דינמי את המימוש הנדרש (DalList, DalXml וכו').
/// </summary>
public static class Factory
{
    private const string DefaultProvider = "DalList";
    private const string ConfigFileName = "dal-config.xml";

    /// <summary>
    /// מחזיר מופע של IDal על פי קובץ התצורה.
    /// במידה ולא נמצא קובץ תצורה או הערך לא תקין, מוחזר המימוש ברירת המחדל (DalList).
    /// </summary>
    /// <returns>מופע שמממש את IDal.</returns>
    public static IDal Get()
    {
        var providerRaw = ReadProviderFromConfig() ?? DefaultProvider;

        // Normalize provider to the actual assembly/project names used in the solution
        string assemblyName;
        string typeName;
        if (string.Equals(providerRaw, "list", StringComparison.OrdinalIgnoreCase) || string.Equals(providerRaw, "DalList", StringComparison.OrdinalIgnoreCase))
        {
            assemblyName = "DalList";
            // our DalList implementation type is `DalList.DalList`
            typeName = $"{assemblyName}.{assemblyName}";
        }
        else if (string.Equals(providerRaw, "xml", StringComparison.OrdinalIgnoreCase) || string.Equals(providerRaw, "DalXml", StringComparison.OrdinalIgnoreCase))
        {
            assemblyName = "DalXml";
            typeName = $"{assemblyName}.{assemblyName}";
        }
        else
        {
            assemblyName = providerRaw;
            typeName = $"{assemblyName}.DalImplementation.{assemblyName}";
        }

        // נסה למצוא את האסמבלים הטעונים תחילה
        var asm = AppDomain.CurrentDomain.GetAssemblies().FirstOrDefault(a => string.Equals(a.GetName().Name, assemblyName, StringComparison.OrdinalIgnoreCase));
        if (asm is null)
        {
            try
            {
                asm = Assembly.Load(new AssemblyName(assemblyName));
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"לא ניתן לטעון את האסמבלי של '{assemblyName}'. וודא שהפרויקט קיים ומרכיב מוכל בבנייה. שגיאה: {ex.Message}");
            }
        }

        var type = asm.GetType(typeName) ?? throw new InvalidOperationException($"הסוג '{typeName}' לא נמצא באסמבלי '{assemblyName}'.");
        // Instance may be non-public if the class is internal; check public and non-public static properties
        var instProp = type.GetProperty("Instance", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static) ?? throw new InvalidOperationException($"הסוג '{typeName}' אינו מכיל את הנכס הסטטי 'Instance'.");
        var instance = instProp.GetValue(null) as IDal;
        if (instance is null)
            throw new InvalidOperationException($"המופע 'Instance' של '{typeName}' לא יכול להיות ממופה ל-IDal.");

        return instance;
    }

    private static string? ReadProviderFromConfig()
    {
        try
        {
            var current = AppContext.BaseDirectory; // pontos de partida
            var dir = new DirectoryInfo(current);

            // חפש מעלה בעץ התיקיות עד שמוצאים את הקובץ
            while (dir != null)
            {
                var configPath = Path.Combine(dir.FullName, ConfigFileName);
                if (File.Exists(configPath))
                {
                    var doc = XDocument.Load(configPath);
                    var providerElement = doc.Root?.Elements("Dal").FirstOrDefault()?.Element("Provider");
                    var value = providerElement?.Value?.Trim();
                    if (!string.IsNullOrWhiteSpace(value))
                        return value;

                    // גם תמיכה בערך פשוט בשורש
                    var simple = doc.Root?.Element("Provider")?.Value?.Trim();
                    if (!string.IsNullOrWhiteSpace(simple))
                        return simple;

                    return null;
                }

                dir = dir.Parent;
            }

            return null;
        }
        catch
        {
            return null;
        }
    }
}
