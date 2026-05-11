namespace DalList.DalImplementation;

using System;
using System.Collections.Generic;
using DO;

/// <summary>
/// מקור נתונים בזיכרון המשמש למימוש DAL ברשימות.
/// מכיל את הרשימות הפנימיות ואת תצורת הריצה.
/// </summary>
internal static class DataSource
{
    /// <summary>
    /// רשימת המוצרים הזמינה בזיכרון.
    /// </summary>
    internal static List<Product> Products { get; } = new List<Product>();

    /// <summary>
    /// רשימת הלקוחות הזמינה בזיכרון.
    /// </summary>
    internal static List<Customer> Customers { get; } = new List<Customer>();

    /// <summary>
    /// רשימת מבצעי המכירה הזמינה בזיכרון.
    /// </summary>
    internal static List<Sale> Sales { get; } = new List<Sale>();

    /// <summary>
    /// תצורה פנימית לניהול מזהים רציפים ועופרת.
    /// </summary>
    internal static class Config
    {
        /// <summary>
        /// מספר רץ להתחלת מזהה מבצעים.
        /// </summary>
        internal static int SaleRunningId { get; set; } = 1;
    }

    /// <summary>
    /// יוצרת מאותחלת דמה של מקור הנתונים עם נתונים התחלתיים.
    /// יש לקרוא פעם אחת בעת אתחול ה-DAL.
    /// </summary>
    internal static void Initialize()
    {
        if (Products.Count > 0 || Customers.Count > 0 || Sales.Count > 0)
            return; // כבר מאותחל

        // מוצרים - מזהים 1..10
        Products.Add(new Product(1, "Runner 100", Category.Sport, 149.99, 50));
        Products.Add(new Product(2, "Elegance Plus", Category.Elegant, 249.50, 20));
        Products.Add(new Product(3, "City Walk", Category.Men, 129.00, 40));
        Products.Add(new Product(4, "Comfort Step", Category.Women, 119.00, 60));
        Products.Add(new Product(5, "Kiddo Fun", Category.Children, 59.99, 100));
        Products.Add(new Product(6, "SportX Pro", Category.Sport, 199.99, 25));
        Products.Add(new Product(7, "Classic Men", Category.Men, 179.00, 15));
        Products.Add(new Product(8, "Heels Star", Category.Women, 219.99, 10));
        Products.Add(new Product(9, "Tiny Steps", Category.Children, 49.99, 80));
        Products.Add(new Product(10, "Formal Shine", Category.Elegant, 299.00, 5));

        // לקוחות - מזהים 1..15
        Customers.Add(new Customer(1, "אבי כהן", "רחוב הנשיא 1, תל אביב", "050-1111111", true));
        Customers.Add(new Customer(2, "דנה לוי", "רחוב הרצל 10, חיפה", "050-2222222", false));
        Customers.Add(new Customer(3, "משה ישראלי", "רחוב המלך 5, ירושלים", "050-3333333", true));
        Customers.Add(new Customer(4, "שרה פרץ", "רחוב האגם 2, ראשון לציון", "050-4444444", false));
        Customers.Add(new Customer(5, "יואב רוזן", "רחוב הים 7, אשדוד", "050-5555555", true));
        Customers.Add(new Customer(6, "מורן ברק", "רחוב השקד 3, נתניה", "050-6666666", false));
        Customers.Add(new Customer(7, "רועי כץ", "רחוב הגפן 9, פתח תקווה", "050-7777777", true));
        Customers.Add(new Customer(8, "הילה לוי", "רחוב השקדיה 11, באר שבע", "050-8888888", false));
        Customers.Add(new Customer(9, "איתן אברמוב", "רחוב הים 21, נתניה", "050-9999999", true));
        Customers.Add(new Customer(10, "רותי ביטון", "רחוב הפרח 4, חיפה", "050-1010101", false));
        Customers.Add(new Customer(11, "גיל רוזנבאום", "רחוב התמר 6, הרצליה", "050-1212121", false));
        Customers.Add(new Customer(12, "נעמה שקד", "רחוב הדקל 8, אשקלון", "050-1313131", true));
        Customers.Add(new Customer(13, "אורן כנען", "רחוב השקמים 12, רמת גן", "050-1414141", false));
        Customers.Add(new Customer(14, "אורלי ברקוביץ'", "רחוב האור 14, יבנה", "050-1515151", true));
        Customers.Add(new Customer(15, "טל לוי", "רחוב החרצית 16, קריית אתא", "050-1616161", false));

        // מבצעים - קשר למוצרי 1..5
        Sales.Add(new Sale(Config.SaleRunningId++, 1, 2, 129.99, false, DateTime.Today.AddDays(-10), DateTime.Today.AddDays(10)));
        Sales.Add(new Sale(Config.SaleRunningId++, 2, 1, 199.99, true, DateTime.Today.AddDays(-5), DateTime.Today.AddDays(5)));
        Sales.Add(new Sale(Config.SaleRunningId++, 5, 3, 49.99, false, DateTime.Today, DateTime.Today.AddDays(30)));
        Sales.Add(new Sale(Config.SaleRunningId++, 6, 2, 179.99, true, DateTime.Today.AddDays(-1), DateTime.Today.AddDays(14)));
        Sales.Add(new Sale(Config.SaleRunningId++, 10, 1, 249.99, false, DateTime.Today.AddDays(-20), DateTime.Today.AddDays(-1)));
    }

    /// <summary>
    /// חריג בתוך DalList כאשר פריט לא קיים.
    /// </summary>
    internal class DalDoesNotExistException : Exception
    {
        public DalDoesNotExistException(string message) : base(message) { }
    }

    /// <summary>
    /// חריג בתוך DalList כאשר פריט כבר קיים.
    /// </summary>
    internal class DalAlreadyExistsException : Exception
    {
        public DalAlreadyExistsException(string message) : base(message) { }
    }
}
