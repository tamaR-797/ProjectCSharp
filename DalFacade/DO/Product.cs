namespace DO;

using System;

/// <summary>
/// ייצוג של מוצר (נעל) בחנות - ישות נתונים פסיבית (PDS).
/// </summary>
/// <param name="Id">מזהה ייחודי של המוצר.</param>
/// <param name="Name">שם המוצר.</param>
/// <param name="Category">קטגוריית המוצר.</param>
/// <param name="Price">מחיר יחידה.</param>
/// <param name="Stock">כמות במלאי.</param>
public record Product(int Id, string Name, Category Category, double Price, int Stock)
{
    /// <summary>
    /// יוצר מופע ריק של "Product" עם ערכי ברירת מחדל.
    /// </summary>
    public Product() : this(0, string.Empty, Category.Men, 0.0, 0) { }

    /// <summary>
    /// מזהה ייחודי של המוצר.
    /// </summary>
    public int Id { get; init; } = Id;

    /// <summary>
    /// שם המוצר.
    /// </summary>
    public string Name { get; init; } = Name;

    /// <summary>
    /// קטגוריית המוצר.
    /// </summary>
    public Category Category { get; init; } = Category;

    /// <summary>
    /// מחיר ליחידה.
    /// </summary>
    public double Price { get; init; } = Price;

    /// <summary>
    /// כמות המלאי הזמינה.
    /// </summary>
    public int Stock { get; init; } = Stock;
}
