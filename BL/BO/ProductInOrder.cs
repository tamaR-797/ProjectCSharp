namespace BO;

using System.Collections.Generic;

public class ProductInOrder
{
    public int ID { get; set; }
    public string Name { get; set; } = string.Empty;
    public double BasePrice { get; set; }
    public int Amount { get; set; }
    public IEnumerable<SaleInProduct> Sales { get; set; } = new List<SaleInProduct>();
    public double TotalPrice { get; set; }

    public override string ToString() => this.ToStringProperty();
}
