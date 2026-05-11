namespace BO;

public class SaleInProduct
{
    public int SaleId { get; set; }
    public int ProductId { get; set; }
    public int AmountRequired { get; set; }
    public double SalePrice { get; set; }
    public bool IsForClubMembersOnly { get; set; }
}
