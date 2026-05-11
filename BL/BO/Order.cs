namespace BO;

using System.Collections.Generic;

public class Order
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public System.DateTime OrderDate { get; set; } = System.DateTime.Now;

    public bool IsPremium { get; set; }

    public IEnumerable<ProductInOrder> Items { get; set; } = new List<ProductInOrder>();

    public double TotalPrice { get; set; }

    public override string ToString() => this.ToStringProperty();
}
