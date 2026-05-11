namespace BlApi;

using System.Collections.Generic;

public interface IOrder
{
    IEnumerable<BO.SaleInProduct> AddProductToOrder(BO.Order order, int productId, int amount);

    void CalcTotalPriceForProduct(BO.ProductInOrder pInOrder);

    void CalcTotalPrice(BO.Order order);

    void DoOrder(BO.Order order);

    void SearchSaleForProduct(BO.ProductInOrder pInOrder, bool isPremium);
}
