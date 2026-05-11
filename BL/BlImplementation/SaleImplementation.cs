namespace BlImplementation;

using System.Collections.Generic;
using System.Linq;
using DalApi;
using DO;

public class SaleImplementation : BlApi.ISale
{
    private readonly IDal _dal = DalApi.Factory.Get();

    public void AddSale(BO.Sale sale)
    {
        var d = new DO.Sale(0, sale.ProductId, sale.AmountRequired, sale.SalePrice, sale.IsForClubMembersOnly, sale.StartDate, sale.EndDate);
        _dal.Sale.Create(d);
    }

    public IEnumerable<BO.Sale> GetAllSales()
        => _dal.Sale.ReadAll().Where(s => s is not null).Select(s => new BO.Sale { Id = s!.Id, ProductId = s.ProductId, AmountRequired = s.AmountRequired, SalePrice = s.SalePrice, IsForClubMembersOnly = s.IsForClubMembersOnly, StartDate = s.StartDate, EndDate = s.EndDate });
}
