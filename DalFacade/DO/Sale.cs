namespace DO;

using System;

/// <summary>
/// ייצוג של מבצע מכירה על מוצר - ישות נתונים פסיבית (PDS).
/// </summary>
/// <param name="Id">מספר רץ של המבצע.</param>
/// <param name="ProductId">מזהה המוצר עליו חל המבצע.</param>
/// <param name="AmountRequired">כמות דרושה כדי לקבל את המבצע.</param>
/// <param name="SalePrice">מחיר המבצע ליחידה.</param>
/// <param name="IsForClubMembersOnly">האם המבצע מיועד לחברי מועדון בלבד.</param>
/// <param name="StartDate">תאריך התחלת המבצע.</param>
/// <param name="EndDate">תאריך סיום המבצע.</param>
public record Sale(int Id, int ProductId, int AmountRequired, double SalePrice, bool IsForClubMembersOnly, DateTime StartDate, DateTime EndDate)
{
    /// <summary>
    /// יוצר מופע ריק של "Sale" עם ערכי ברירת מחדל.
    /// </summary>
    public Sale() : this(0, 0, 0, 0.0, false, DateTime.MinValue, DateTime.MinValue) { }

    /// <summary>
    /// מספר רץ מזהה של המבצע.
    /// </summary>
    public int Id { get; init; } = Id;

    /// <summary>
    /// מזהה המוצר עליו חל המבצע.
    /// </summary>
    public int ProductId { get; init; } = ProductId;

    /// <summary>
    /// כמות נדרשת כדי לקבל את המבצע.
    /// </summary>
    public int AmountRequired { get; init; } = AmountRequired;

    /// <summary>
    /// מחיר המבצע ליחידה.
    /// </summary>
    public double SalePrice { get; init; } = SalePrice;

    /// <summary>
    /// האם המבצע מיועד לחברי מועדון בלבד.
    /// </summary>
    public bool IsForClubMembersOnly { get; init; } = IsForClubMembersOnly;

    /// <summary>
    /// תאריך התחלת המבצע.
    /// </summary>
    public DateTime StartDate { get; init; } = StartDate;

    /// <summary>
    /// תאריך סיום המבצע.
    /// </summary>
    public DateTime EndDate { get; init; } = EndDate;
}
