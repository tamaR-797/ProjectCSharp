namespace BlApi;

using System.Collections.Generic;

public interface ISale
{
    void AddSale(BO.Sale sale);

    System.Collections.Generic.IEnumerable<BO.Sale> GetAllSales();
}
