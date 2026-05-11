namespace DO;

using System;

/// <summary>
/// ייצוג של לקוח בחנות - ישות נתונים פסיבית (PDS).
/// </summary>
/// <param name="Id">מזהה ייחודי של הלקוח.</param>
/// <param name="FullName">שם מלא של הלקוח.</param>
/// <param name="Address">כתובת הלקוח.</param>
/// <param name="PhoneNumber">מספר טלפון של הלקוח.</param>
/// <param name="IsClubMember">מציין האם הלקוח חבר מועדון.</param>
public record Customer(int Id, string FullName, string Address, string PhoneNumber, bool IsClubMember)
{
    /// <summary>
    /// יוצר מופע ריק של "Customer" עם ערכי ברירת מחדל.
    /// </summary>
    public Customer() : this(0, string.Empty, string.Empty, string.Empty, false) { }

    /// <summary>
    /// מזהה ייחודי של הלקוח.
    /// </summary>
    public int Id { get; init; } = Id;

    /// <summary>
    /// שם מלא של הלקוח.
    /// </summary>
    public string FullName { get; init; } = FullName;

    /// <summary>
    /// כתובת הלקוח.
    /// </summary>
    public string Address { get; init; } = Address;

    /// <summary>
    /// מספר טלפון של הלקוח.
    /// </summary>
    public string PhoneNumber { get; init; } = PhoneNumber;

    /// <summary>
    /// מציין האם הלקוח חבר במועדון.
    /// </summary>
    public bool IsClubMember { get; init; } = IsClubMember;
}
