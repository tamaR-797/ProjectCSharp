namespace BlImplementation;

using System.Collections.Generic;
using System.Linq;
using DalApi;
using DO;

public class ProductImplementation : BlApi.IProduct
{
    private readonly IDal _dal = DalApi.Factory.Get();

    public BO.Product GetProduct(int id)
    {
        var p = _dal.Product.Read(id) ?? throw new BO.BlDoesNotExistException($"Product {id} not found");
        return new BO.Product { Id = p.Id, Name = p.Name, Category = (BO.Category)p.Category, Price = p.Price, Stock = p.Stock };
    }

    public IEnumerable<BO.Product> GetAllProducts()
        => _dal.Product.ReadAll().Where(p => p is not null).Select(p => new BO.Product { Id = p!.Id, Name = p!.Name, Category = (BO.Category)p.Category, Price = p!.Price, Stock = p!.Stock });

    public void AddProduct(BO.Product product)
    {
        var d = new DO.Product(0, product.Name, (DO.Category)product.Category, product.Price, product.Stock);
        _dal.Product.Create(d);
    }

    public void UpdateProduct(BO.Product product)
    {
        var d = new DO.Product(product.Id, product.Name, (DO.Category)product.Category, product.Price, product.Stock);
        _dal.Product.Update(d);
    }

    public void DeleteProduct(int id) => _dal.Product.Delete(id);

    public IEnumerable<BO.SaleInProduct> GetValidSalesForProduct(int productId)
        => _dal.Sale.ReadAll(s => s is not null && s.ProductId == productId).Where(s => s is not null).Select(s => new BO.SaleInProduct { SaleId = s!.Id, ProductId = s.ProductId, AmountRequired = s.AmountRequired, SalePrice = s.SalePrice, IsForClubMembersOnly = s.IsForClubMembersOnly });
}
