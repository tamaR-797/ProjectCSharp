namespace DalTest;

using System;
using System.Collections.Generic;
using DalApi;

/// <summary>
/// אחראית על אתחול ושיטות בדיקה שמשתמשות ב-IDal המאוחד.
/// מספקת מתודות גנריות ל-Read, ReadAll ו-Delete בהתאם לדרישה.
/// </summary>
public static class Initialization
{
    /// <summary>
    /// מופע ה-DAL המאוחד לשכבת הבדיקה.
    /// </summary>
    private static IDal? s_dal;

    /// <summary>
    /// מבצע אתחול ה-DAL המאוחד.
    /// </summary>
    /// <param name="dal">מימוש ה-IDal לאתחול.</param>
    public static void Initialize(IDal dal)
    {
        s_dal = dal ?? throw new ArgumentNullException(nameof(dal));
    }

    /// <summary>
    /// דוגמה להוספת מוצר דרך ה-DAL המאוחד.
    /// </summary>
    /// <param name="product">מוצר להוספה.</param>
    /// <returns>מזהה המוצר שנוצר.</returns>
    public static int AddProduct(DO.Product product)
    {
        if (s_dal is null) throw new InvalidOperationException("DAL לא מאותחל.");
        return s_dal.Product.Create(product);
    }

    /// <summary>
    /// קריאה גנרית של פריט לפי מזהה דרך הממשק המסופק.
    /// </summary>
    /// <typeparam name="T">סוג הפריט.</typeparam>
    /// <param name="dalInterface">ממשק ה-ICrud של סוג הפריט.</param>
    /// <param name="id">מזהה הפריט.</param>
    /// <returns>הפריט אם נמצא; אחרת null.</returns>
    public static T? Read<T>(ICrud<T> dalInterface, int id)
        where T : class
    {
        return dalInterface.Read(id);
    }

    /// <summary>
    /// קריאה גנרית של פריט באמצעות מסנן (Predicate).
    /// </summary>
    public static T? Read<T>(ICrud<T> dalInterface, Func<T, bool> filter)
        where T : class
    {
        return dalInterface.Read(filter);
    }

    /// <summary>
    /// קריאה גנרית של כל הפריטים עם מסנן אופציונלי.
    /// </summary>
    public static IEnumerable<T?> ReadAll<T>(ICrud<T> dalInterface, Func<T, bool>? filter = null)
        where T : class
    {
        return dalInterface.ReadAll(filter);
    }

    /// <summary>
    /// מחיקה גנרית של פריט לפי מזהה.
    /// </summary>
    public static void Delete<T>(ICrud<T> dalInterface, int id)
        where T : class
    {
        dalInterface.Delete(id);
    }
}
