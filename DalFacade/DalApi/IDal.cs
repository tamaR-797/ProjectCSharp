namespace DalApi;

/// <summary>
/// ממשק מרכזי שמאגד גישה לכל ממשקי ה-CRUD הספציפיים.
/// </summary>
public interface IDal
{
    /// <summary>
    /// ממשק לניהול מוצרי החנות.
    /// </summary>
    IProduct Product { get; }

    /// <summary>
    /// ממשק לניהול לקוחות החנות.
    /// </summary>
    ICustomer Customer { get; }

    /// <summary>
    /// ממשק לניהול מבצעי המכירה.
    /// </summary>
    ISale Sale { get; }
}
