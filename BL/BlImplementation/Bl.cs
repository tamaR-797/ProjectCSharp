namespace BlImplementation;

using BlApi;

public class Bl : IBl
{
    public Bl()
    {
        Order = new OrderImplementation();
        Product = new ProductImplementation();
        Customer = new CustomerImplementation();
        Sale = new SaleImplementation();
    }

    public BlApi.IOrder Order { get; }

    public BlApi.IProduct Product { get; }

    public BlApi.ICustomer Customer { get; }

    public BlApi.ISale Sale { get; }

    public System.Collections.Generic.IEnumerable<BO.Product> GetProducts()
        => new System.Collections.Generic.List<BO.Product>();
}
