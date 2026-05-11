namespace DalList;

using DalApi;

/// <summary>
/// מפעל פשוט של DalList המממש IDal ומחזיר מימושים מבוססי-רשימות.
/// כל קריאה יוצרת מופע חדש של המימוש הפנימי.
/// </summary>
internal sealed class DalList : IDal
{
    // Singleton instances so the same in-memory data is shared across callers
    private static readonly IProduct s_productImpl;
    private static readonly ICustomer s_customerImpl;
    private static readonly ISale s_saleImpl;
    private static readonly DalList instance;

    static DalList()
    {
        // Ensure the data source is initialized once for the assembly
        global::DalList.DalImplementation.DataSource.Initialize();

        s_productImpl = new global::DalList.DalImplementation.ProductImplementation();
        s_customerImpl = new global::DalList.DalImplementation.CustomerImplementation();
        s_saleImpl = new global::DalList.DalImplementation.SaleImplementation();

        // create the singleton instance
        instance = new DalList();
    }

    // private ctor for singleton
    private DalList()
    {
    }

    /// <summary>
    /// ממשק לניהול מוצרי החנות.
    /// </summary>
    public IProduct Product => s_productImpl;

    /// <summary>
    /// ממשק לניהול לקוחות החנות.
    /// </summary>
    public ICustomer Customer => s_customerImpl;

    /// <summary>
    /// ממשק לניהול מבצעי המכירה.
    /// </summary>
    public ISale Sale => s_saleImpl;

    /// <summary>
    /// Returns the singleton instance of the DAL.
    /// </summary>
    public static IDal Instance => instance;
}
