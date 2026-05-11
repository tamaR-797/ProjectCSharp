namespace BlImplementation;

using BlApi;
using BO;
using System;
using System.Collections.Generic;
using System.Linq;
using DalApi;
using DO;

public class OrderImplementation : BlApi.IOrder
{
    private readonly DalApi.IDal _dal = DalApi.Factory.Get();
    private readonly List<Order> _orders = new();

    public IEnumerable<SaleInProduct> AddProductToOrder(Order order, int productId, int amount)
    {
        if (amount <= 0) throw new BlInvalidDataException("Amount must be positive.");

        var existingOrder = _orders.FirstOrDefault(o => o.Id == order.Id);
        if (existingOrder is null)
        {
            existingOrder = order;
            _orders.Add(existingOrder);
        }

        var dalProd = _dal.Product.Read(productId) ?? throw new BlDoesNotExistException($"Product {productId} not found in DAL.");

        var sales = _dal.Sale.ReadAll(s => s is not null && s.ProductId == productId)
            .Where(s => s is not null)
            .Select(s => new SaleInProduct
            {
                SaleId = s!.Id,
                ProductId = s.ProductId,
                AmountRequired = s.AmountRequired,
                SalePrice = s.SalePrice,
                IsForClubMembersOnly = s.IsForClubMembersOnly
            })
            .ToList();

        var existing = existingOrder.Items.FirstOrDefault(i => i.ID == productId);
        if (existing is null)
        {
            var pio = new ProductInOrder
            {
                ID = productId,
                Name = dalProd.Name,
                BasePrice = dalProd.Price,
                Amount = amount,
                Sales = sales,
            };
            CalcTotalPriceForProduct(pio);
            // Items is IEnumerable in the BO model; make sure we can add by converting to a list
            if (existingOrder.Items is List<ProductInOrder> list)
            {
                list.Add(pio);
            }
            else
            {
                existingOrder.Items = existingOrder.Items.Concat(new[] { pio }).ToList();
            }
        }
        else
        {
            existing.Amount += amount;
            existing.Sales = sales;
            CalcTotalPriceForProduct(existing);
        }

        CalcTotalPrice(existingOrder);
        return sales;
    }

    public void CalcTotalPriceForProduct(ProductInOrder pInOrder)
    {
        var dalProd = _dal.Product.Read(pInOrder.ID) ?? throw new BlDoesNotExistException($"Product {pInOrder.ID} not found in DAL.");
        // populate possible sales into the ProductInOrder
        SearchSaleForProduct(pInOrder, false);
        var sale = pInOrder.Sales?.FirstOrDefault();
        if (sale is not null && sale.AmountRequired <= pInOrder.Amount)
        {
            pInOrder.TotalPrice = sale.SalePrice * pInOrder.Amount;
            return;
        }

        pInOrder.TotalPrice = dalProd.Price * pInOrder.Amount;
    }

    public void CalcTotalPrice(Order order)
    {
        order.TotalPrice = order.Items.Sum(i => i.TotalPrice);
    }

    public void DoOrder(Order order)
    {
        var existingOrder = _orders.FirstOrDefault(o => o.Id == order.Id) ?? throw new BlDoesNotExistException($"Order {order.Id} not found.");

        foreach (var item in existingOrder.Items)
        {
            var dalProd = _dal.Product.Read(item.ID) ?? throw new BlDoesNotExistException($"Product {item.ID} not found.");
            if (dalProd.Stock < item.Amount)
                throw new BlInvalidDataException($"Insufficient stock for product {item.ID}. Requested {item.Amount}, available {dalProd.Stock}.");

            var updated = dalProd with { Stock = dalProd.Stock - item.Amount };
            _dal.Product.Update(updated);
        }

        existingOrder.TotalPrice = existingOrder.Items.Sum(i => i.TotalPrice);
        existingOrder.OrderDate = DateTime.Now;
    }

    public void SearchSaleForProduct(ProductInOrder pInOrder, bool isPremium)
    {
        var now = DateTime.Now;
        var sales = _dal.Sale.ReadAll(s => s is not null && s.ProductId == pInOrder.ID)
            .Where(s => s is not null)
            .Cast<DO.Sale>();

        var applicable = sales
            .Where(s => s.StartDate <= now && s.EndDate >= now && s.AmountRequired <= pInOrder.Amount)
            .OrderBy(s => s.SalePrice)
            .FirstOrDefault();

        if (applicable is null) return;

        pInOrder.Sales = new List<SaleInProduct> {
            new SaleInProduct
            {
                SaleId = applicable.Id,
                ProductId = applicable.ProductId,
                AmountRequired = applicable.AmountRequired,
                SalePrice = applicable.SalePrice,
                IsForClubMembersOnly = applicable.IsForClubMembersOnly
            }
        };
    }
}
