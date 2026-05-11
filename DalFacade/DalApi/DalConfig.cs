namespace DalApi;

using System;
using System.IO;
using System.Xml.Linq;

/// <summary>
/// Utility to read the DAL provider from a configuration file named "dal-config.xml".
/// Searches upward from the application base directory until the file is found.
/// </summary>
public static class DalConfig
{
    /// <summary>
    /// Reads the provider name from dal-config.xml if present. Returns null if not found.
    /// Throws DalConfigException on malformed or unreadable configuration.
    /// </summary>
    public static string? ReadProviderFromConfig()
    {
        try
        {
            var current = AppContext.BaseDirectory;
            var dir = new DirectoryInfo(current);

            while (dir != null)
            {
                var configPath = Path.Combine(dir.FullName, "dal-config.xml");
                if (File.Exists(configPath))
                {
                    var doc = XElement.Load(configPath);
                    var providerElement = doc.Element("Dal")?.Element("Provider");
                    var value = providerElement?.Value?.Trim();
                    if (!string.IsNullOrWhiteSpace(value))
                        return value;

                    var simple = doc.Element("Provider")?.Value?.Trim();
                    if (!string.IsNullOrWhiteSpace(simple))
                        return simple;

                    return null;
                }

                dir = dir.Parent;
            }

            return null;
        }
        catch (Exception ex)
        {
            throw new DalConfigException("Failed to read dal-config.xml", ex);
        }
    }
}

/// <summary>
/// Exception raised for DAL configuration errors.
/// </summary>
public class DalConfigException : Exception
{
    public DalConfigException(string message) : base(message) { }
    public DalConfigException(string message, Exception? inner) : base(message, inner) { }
}
