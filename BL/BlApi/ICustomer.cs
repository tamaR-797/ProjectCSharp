namespace BlApi;

public interface ICustomer
{
    BO.Customer GetCustomer(int id);

    void AddCustomer(BO.Customer customer);

    void UpdateCustomer(BO.Customer customer);

    void DeleteCustomer(int id);

    bool IsCustomerExists(int id);
}
