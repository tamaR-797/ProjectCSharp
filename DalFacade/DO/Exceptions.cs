namespace DO;

/// <summary>
/// חריג כאשר ישות לא נמצאה ב-DAL (קריאה, עדכון או מחיקה).
/// </summary>
[Serializable]
public class DalDoesNotExistException : Exception
{
    /// <summary>
    /// יוצר חריג חדש מסוג DalDoesNotExistException עם הודעת שגיאה.
    /// </summary>
    /// <param name="message">הודעת השגיאה.</param>
    public DalDoesNotExistException(string message) : base(message) { }
}

/// <summary>
/// חריג כאשר ישות כבר קיימת ב-DAL בזמן יצירה.
/// </summary>
[Serializable]
public class DalAlreadyExistsException : Exception
{
    /// <summary>
    /// יוצר חריג חדש מסוג DalAlreadyExistsException עם הודעת שגיאה.
    /// </summary>
    /// <param name="message">הודעת השגיאה.</param>
    public DalAlreadyExistsException(string message) : base(message) { }
}

/// <summary>
/// חריג כללי הקשור לטעינה/יצירה של קבצי XML ב-DAL.
/// לשימוש עתידי במימושי DalXml.
/// </summary>
[Serializable]
public class DalXMLFileLoadCreateException : Exception
{
    /// <summary>
    /// יוצר חריג חדש מסוג DalXMLFileLoadCreateException עם הודעת שגיאה.
    /// </summary>
    /// <param name="message">הודעת השגיאה.</param>
    public DalXMLFileLoadCreateException(string message) : base(message) { }
}
