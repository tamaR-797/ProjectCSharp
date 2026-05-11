namespace BlApi;

using System.Collections.Generic;

public interface IProduct
{
    BO.Product GetProduct(int id);

    System.Collections.Generic.IEnumerable<BO.Product> GetAllProducts();

    void AddProduct(BO.Product product);

    void UpdateProduct(BO.Product product);

    void DeleteProduct(int id);

    System.Collections.Generic.IEnumerable<BO.SaleInProduct> GetValidSalesForProduct(int productId);
}
