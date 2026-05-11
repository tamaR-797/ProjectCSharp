namespace BlImplementation;

using System.Collections.Generic;
using System.Linq;
using DalApi;
using DO;

public class CustomerImplementation : BlApi.ICustomer
{
    private readonly IDal _dal = DalApi.Factory.Get();

    public BO.Customer GetCustomer(int id)
    {
        var d = _dal.Customer.Read(id) ?? throw new BO.BlDoesNotExistException($"Customer {id} not found");
        return new BO.Customer { Id = d.Id, FullName = d.FullName, Address = d.Address, PhoneNumber = d.PhoneNumber, IsClubMember = d.IsClubMember };
    }

    public void AddCustomer(BO.Customer customer)
    {
        var d = new DO.Customer(0, customer.FullName, customer.Address, customer.PhoneNumber, customer.IsClubMember);
        _dal.Customer.Create(d);
    }

    public void UpdateCustomer(BO.Customer customer)
    {
        var d = new DO.Customer(customer.Id, customer.FullName, customer.Address, customer.PhoneNumber, customer.IsClubMember);
        _dal.Customer.Update(d);
    }

    public void DeleteCustomer(int id) => _dal.Customer.Delete(id);

    public bool IsCustomerExists(int id) => _dal.Customer.Read(id) is not null;
}
