namespace BO;

using System;

public class Sale
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public int AmountRequired { get; set; }
    public double SalePrice { get; set; }
    public bool IsForClubMembersOnly { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }

    public override string ToString() => this.ToStringProperty();
}
