namespace BlApi;

using System.Collections.Generic;
using BO;

public interface IBl
{
    BlApi.IOrder Order { get; }

    BlApi.IProduct Product { get; }

    BlApi.ICustomer Customer { get; }

    BlApi.ISale Sale { get; }

    IEnumerable<Product> GetProducts();
}
