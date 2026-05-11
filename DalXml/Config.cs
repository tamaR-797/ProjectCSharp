using System;
using System.IO;

namespace DalXml
{
    internal static class Config
    {
        // Folder name that contains the xml files (searches up from AppContext.BaseDirectory)
        private const string XmlFolderName = "xml";

        // File names (change here if you prefer other naming)
        private const string ProductsFileName = "Products.xml";
        private const string CustomersFileName = "Customers.xml";
        private const string SalesFileName = "Sales.xml";

        private static readonly string s_xmlFolder = FindOrCreateXmlFolder();

        public static string ProductsFilePath => Path.Combine(s_xmlFolder, ProductsFileName);
        public static string CustomersFilePath => Path.Combine(s_xmlFolder, CustomersFileName);
        public static string SalesFilePath => Path.Combine(s_xmlFolder, SalesFileName);

        // returns the xml folder path; searches upward from BaseDirectory for a folder named "xml".
        // If not found, creates "xml" under AppContext.BaseDirectory.
        private static string FindOrCreateXmlFolder()
        {
            try
            {
                var dir = new DirectoryInfo(AppContext.BaseDirectory);
                while (dir != null)
                {
                    var candidate = Path.Combine(dir.FullName, XmlFolderName);
                    if (Directory.Exists(candidate))
                        return candidate;
                    dir = dir.Parent;
                }

                // fallback: create in AppContext.BaseDirectory
                var fallback = Path.Combine(AppContext.BaseDirectory, XmlFolderName);
                Directory.CreateDirectory(fallback);
                return fallback;
            }
            catch
            {
                // last-resort: current directory
                var fallback = Path.Combine(Directory.GetCurrentDirectory(), XmlFolderName);
                Directory.CreateDirectory(fallback);
                return fallback;
            }
        }
    }
}