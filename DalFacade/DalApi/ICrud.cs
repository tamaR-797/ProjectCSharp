namespace DalApi;

using System;
using System.Collections.Generic;

/// <summary>
/// ממשק כללי לפעולות CRUD על ישות מסוג T.
/// </summary>
/// <typeparam name="T">סוג הישויות שעליהן יבוצעו פעולות ה-CRUD.</typeparam>
public interface ICrud<T>
    where T : class
{
    /// <summary>
    /// מוסיף פריט ומחזיר את מזההו.
    /// </summary>
    /// <param name="item">הפריט להוספה.</param>
    /// <returns>המזהה שהוקצה לפריט.</returns>
    int Create(T item);

    /// <summary>
    /// קורא פריט על פי מזהה.
    /// </summary>
    /// <param name="id">המזהה של הפריט המבוקש.</param>
    /// <returns>הפריט אם נמצא; אחרת null.</returns>
    T? Read(int id);

    /// <summary>
    /// קורא פריט באמצעות מסנן (Predicate) ומחזיר את הפריט הראשון התואם.
    /// </summary>
    /// <param name="filter">פונקציית סינון המחזירה true לפריטים הרצויים.</param>
    /// <returns>הפריט אם נמצא; אחרת null.</returns>
    T? Read(Func<T, bool> filter);

    /// <summary>
    /// מחזיר את כל הפריטים, עם אפשרות לספק מסנן LINQ.
    /// </summary>
    /// <param name="filter">פונקציית סינון אופציונלית; אם לא סופק, מוחזרים כל הפריטים.</param>
    /// <returns>אוסף של פריטים (ייתכן שיכילו ערכי null).</returns>
    IEnumerable<T?> ReadAll(Func<T, bool>? filter = null);

    /// <summary>
    /// מעדכן פריט קיים.
    /// </summary>
    /// <param name="item">הפריט המעודכן (כולל המזהה).</param>
    void Update(T item);

    /// <summary>
    /// מוחק פריט על פי מזהה.
    /// </summary>
    /// <param name="id">המזהה של הפריט למחיקה.</param>
    void Delete(int id);
}
