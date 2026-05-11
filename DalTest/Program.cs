using System;
using Tools;
using DalApi;
using DalTest;

/// <summary>
/// תוכנית בדיקה פשוטה לשימוש ב-DAL והלוג.
/// התפריט כולל אופציה לניקוי קבצי לוג.
/// </summary>
class Program
{
    private static readonly IDal s_dal = DalApi.Factory.Get();

    static void Main()
    {
        // אתחול ה-DAL המאוחד
        Initialization.Initialize(s_dal);

        // קריאה ראשונית כדי לוודא שיופיעו שורות לוג התחלה/סיום
        try
        {
            var allProducts = s_dal.Product.ReadAll();
        }
        catch (Exception ex)
        {
            LogManager.WriteLog("DalTest", "Main", ex.Message);
            Console.WriteLine($"Error: {ex.Message}");
        }

        while (true)
        {
            Console.WriteLine("\nבחר אופציה:");
            Console.WriteLine("1 - Products");
            Console.WriteLine("2 - Customers");
            Console.WriteLine("3 - Sales");
            Console.WriteLine("9 - Cleanup Log files");
            Console.WriteLine("0 - Exit");
            var key = Console.ReadLine();
            try
            {
                if (key == "0") break;
                switch (key)
                {
                    case "1":
                        ProductsMenu();
                        break;
                    case "2":
                        CustomersMenu();
                        break;
                    case "3":
                        SalesMenu();
                        break;
                    case "9":
                        LogManager.CleanupLogs();
                        Console.WriteLine("Cleanup completed.");
                        break;
                    default:
                        Console.WriteLine("Unknown option");
                        break;
                }
            }
            catch (Exception ex)
            {
                LogManager.WriteLog("DalTest", "Main", ex.Message);
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }

    private static void ProductsMenu()
    {
        while (true)
        {
            Console.WriteLine("\nProducts Menu:");
            Console.WriteLine("1 - Create");
            Console.WriteLine("2 - Read by ID");
            Console.WriteLine("3 - Read All");
            Console.WriteLine("4 - Update");
            Console.WriteLine("5 - Delete");
            Console.WriteLine("0 - Back");
            var opt = Console.ReadLine();
            try
            {
                if (opt == "0") break;
                switch (opt)
                {
                    case "1": // Create
                        Console.Write("Id (0 for auto): ");
                        var idStr = Console.ReadLine();
                        int.TryParse(idStr, out var id);
                        Console.Write("Name: ");
                        var name = Console.ReadLine() ?? string.Empty;
                        Console.WriteLine("Category (0=Men,1=Women,2=Children,3=Sport,4=Elegant): ");
                        var catStr = Console.ReadLine();
                        Enum.TryParse<DO.Category>(catStr, out var cat);
                        Console.Write("Price: ");
                        double.TryParse(Console.ReadLine(), out var price);
                        Console.Write("Stock: ");
                        int.TryParse(Console.ReadLine(), out var stock);
                        var prod = new DO.Product(id, name, cat, price, stock);
                        try
                        {
                            var newId = s_dal.Product.Create(prod);
                            Console.WriteLine($"Created Product Id={newId}");
                        }
                        catch (Exception ex)
                        {
                            LogManager.WriteLog("DalTest", "Products.Create", ex.Message);
                            Console.WriteLine($"Error: {ex.Message}");
                        }
                        break;
                    case "2": // Read by ID
                        Console.Write("Id: ");
                        if (int.TryParse(Console.ReadLine(), out var rid))
                        {
                            try
                            {
                                var res = Initialization.Read<DO.Product>(s_dal.Product, rid);
                                PrintProduct(res);
                            }
                            catch (Exception ex)
                            {
                                LogManager.WriteLog("DalTest", "Products.Read", ex.Message);
                                Console.WriteLine($"Error: {ex.Message}");
                            }
                        }
                        break;
                    case "3": // Read All
                        try
                        {
                            var list = Initialization.ReadAll<DO.Product>(s_dal.Product);
                            foreach (var p in list)
                                PrintProduct(p);
                        }
                        catch (Exception ex)
                        {
                            LogManager.WriteLog("DalTest", "Products.ReadAll", ex.Message);
                            Console.WriteLine($"Error: {ex.Message}");
                        }
                        break;
                    case "4": // Update
                        Console.Write("Id: ");
                        if (!int.TryParse(Console.ReadLine(), out var uid)) break;
                        Console.Write("Name: ");
                        var uname = Console.ReadLine() ?? string.Empty;
                        Console.WriteLine("Category (0=Men,1=Women,2=Children,3=Sport,4=Elegant): ");
                        var ucatStr = Console.ReadLine();
                        Enum.TryParse<DO.Category>(ucatStr, out var ucat);
                        Console.Write("Price: ");
                        double.TryParse(Console.ReadLine(), out var uprice);
                        Console.Write("Stock: ");
                        int.TryParse(Console.ReadLine(), out var ustock);
                        try
                        {
                            s_dal.Product.Update(new DO.Product(uid, uname, ucat, uprice, ustock));
                            Console.WriteLine("Product updated.");
                        }
                        catch (Exception ex)
                        {
                            LogManager.WriteLog("DalTest", "Products.Update", ex.Message);
                            Console.WriteLine($"Error: {ex.Message}");
                        }
                        break;
                    case "5": // Delete
                        Console.Write("Id: ");
                        if (int.TryParse(Console.ReadLine(), out var did))
                        {
                            try
                            {
                                Initialization.Delete<DO.Product>(s_dal.Product, did);
                                Console.WriteLine("Product deleted.");
                            }
                            catch (Exception ex)
                            {
                                LogManager.WriteLog("DalTest", "Products.Delete", ex.Message);
                                Console.WriteLine($"Error: {ex.Message}");
                            }
                        }
                        break;
                    default:
                        Console.WriteLine("Unknown option");
                        break;
                }
            }
            catch (Exception ex)
            {
                LogManager.WriteLog("DalTest", "ProductsMenu", ex.Message);
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }

    private static void CustomersMenu()
    {
        while (true)
        {
            Console.WriteLine("\nCustomers Menu:");
            Console.WriteLine("1 - Create");
            Console.WriteLine("2 - Read by ID");
            Console.WriteLine("3 - Read All");
            Console.WriteLine("4 - Update");
            Console.WriteLine("5 - Delete");
            Console.WriteLine("0 - Back");
            var opt = Console.ReadLine();
            try
            {
                if (opt == "0") break;
                switch (opt)
                {
                    case "1": // Create
                        Console.Write("Id (0 for auto): ");
                        int.TryParse(Console.ReadLine(), out var id);
                        Console.Write("Name: ");
                        var name = Console.ReadLine() ?? string.Empty;
                        Console.Write("Address: ");
                        var addr = Console.ReadLine() ?? string.Empty;
                        Console.Write("Phone: ");
                        var phone = Console.ReadLine() ?? string.Empty;
                        Console.Write("IsActive (true/false): ");
                        bool.TryParse(Console.ReadLine(), out var isActive);
                        try
                        {
                            var newId = s_dal.Customer.Create(new DO.Customer(id, name, addr, phone, isActive));
                            Console.WriteLine($"Created Customer Id={newId}");
                        }
                        catch (Exception ex)
                        {
                            LogManager.WriteLog("DalTest", "Customers.Create", ex.Message);
                            Console.WriteLine($"Error: {ex.Message}");
                        }
                        break;
                    case "2": // Read by ID
                        Console.Write("Id: ");
                        if (int.TryParse(Console.ReadLine(), out var rid))
                        {
                            try
                            {
                                var res = Initialization.Read<DO.Customer>(s_dal.Customer, rid);
                                PrintCustomer(res);
                            }
                            catch (Exception ex)
                            {
                                LogManager.WriteLog("DalTest", "Customers.Read", ex.Message);
                                Console.WriteLine($"Error: {ex.Message}");
                            }
                        }
                        break;
                    case "3":
                        try
                        {
                            var list = Initialization.ReadAll<DO.Customer>(s_dal.Customer);
                            foreach (var c in list)
                                PrintCustomer(c);
                        }
                        catch (Exception ex)
                        {
                            LogManager.WriteLog("DalTest", "Customers.ReadAll", ex.Message);
                            Console.WriteLine($"Error: {ex.Message}");
                        }
                        break;
                    case "4": // Update
                        Console.Write("Id: ");
                        if (!int.TryParse(Console.ReadLine(), out var uid)) break;
                        Console.Write("Name: ");
                        var uname = Console.ReadLine() ?? string.Empty;
                        Console.Write("Address: ");
                        var uaddr = Console.ReadLine() ?? string.Empty;
                        Console.Write("Phone: ");
                        var uphone = Console.ReadLine() ?? string.Empty;
                        Console.Write("IsActive (true/false): ");
                        bool.TryParse(Console.ReadLine(), out var uactive);
                        try
                        {
                            s_dal.Customer.Update(new DO.Customer(uid, uname, uaddr, uphone, uactive));
                            Console.WriteLine("Customer updated.");
                        }
                        catch (Exception ex)
                        {
                            LogManager.WriteLog("DalTest", "Customers.Update", ex.Message);
                            Console.WriteLine($"Error: {ex.Message}");
                        }
                        break;
                    case "5":
                        Console.Write("Id: ");
                        if (int.TryParse(Console.ReadLine(), out var did))
                        {
                            try
                            {
                                Initialization.Delete<DO.Customer>(s_dal.Customer, did);
                                Console.WriteLine("Customer deleted.");
                            }
                            catch (Exception ex)
                            {
                                LogManager.WriteLog("DalTest", "Customers.Delete", ex.Message);
                                Console.WriteLine($"Error: {ex.Message}");
                            }
                        }
                        break;
                    default:
                        Console.WriteLine("Unknown option");
                        break;
                }
            }
            catch (Exception ex)
            {
                LogManager.WriteLog("DalTest", "CustomersMenu", ex.Message);
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }

    private static void SalesMenu()
    {
        while (true)
        {
            Console.WriteLine("\nSales Menu:");
            Console.WriteLine("1 - Create");
            Console.WriteLine("2 - Read by ID");
            Console.WriteLine("3 - Read All");
            Console.WriteLine("4 - Update");
            Console.WriteLine("5 - Delete");
            Console.WriteLine("0 - Back");
            var opt = Console.ReadLine();
            try
            {
                if (opt == "0") break;
                switch (opt)
                {
                    case "1": // Create
                        Console.Write("Id (0 for auto): ");
                        int.TryParse(Console.ReadLine(), out var id);
                        Console.Write("ProductId: ");
                        int.TryParse(Console.ReadLine(), out var pid);
                        Console.Write("Quantity: ");
                        int.TryParse(Console.ReadLine(), out var qty);
                        Console.Write("Price: ");
                        double.TryParse(Console.ReadLine(), out var price);
                        Console.Write("IsActive (true/false): ");
                        bool.TryParse(Console.ReadLine(), out var active);
                        Console.Write("StartDate (yyyy-MM-dd): ");
                        DateTime.TryParse(Console.ReadLine(), out var sdt);
                        Console.Write("EndDate (yyyy-MM-dd): ");
                        DateTime.TryParse(Console.ReadLine(), out var edt);
                        try
                        {
                            var newId = s_dal.Sale.Create(new DO.Sale(id, pid, qty, price, active, sdt, edt));
                            Console.WriteLine($"Created Sale Id={newId}");
                        }
                        catch (Exception ex)
                        {
                            LogManager.WriteLog("DalTest", "Sales.Create", ex.Message);
                            Console.WriteLine($"Error: {ex.Message}");
                        }
                        break;
                    case "2":
                        Console.Write("Id: ");
                        if (int.TryParse(Console.ReadLine(), out var rid))
                        {
                            try
                            {
                                var res = Initialization.Read<DO.Sale>(s_dal.Sale, rid);
                                PrintSale(res);
                            }
                            catch (Exception ex)
                            {
                                LogManager.WriteLog("DalTest", "Sales.Read", ex.Message);
                                Console.WriteLine($"Error: {ex.Message}");
                            }
                        }
                        break;
                    case "3":
                        try
                        {
                            var list = Initialization.ReadAll<DO.Sale>(s_dal.Sale);
                            foreach (var s in list)
                                PrintSale(s);
                        }
                        catch (Exception ex)
                        {
                            LogManager.WriteLog("DalTest", "Sales.ReadAll", ex.Message);
                            Console.WriteLine($"Error: {ex.Message}");
                        }
                        break;
                    case "4":
                        Console.Write("Id: ");
                        if (!int.TryParse(Console.ReadLine(), out var uid)) break;
                        Console.Write("ProductId: ");
                        int.TryParse(Console.ReadLine(), out var upid);
                        Console.Write("Quantity: ");
                        int.TryParse(Console.ReadLine(), out var uqty);
                        Console.Write("Price: ");
                        double.TryParse(Console.ReadLine(), out var uprice);
                        Console.Write("IsActive (true/false): ");
                        bool.TryParse(Console.ReadLine(), out var uactive);
                        Console.Write("StartDate (yyyy-MM-dd): ");
                        DateTime.TryParse(Console.ReadLine(), out var usdt);
                        Console.Write("EndDate (yyyy-MM-dd): ");
                        DateTime.TryParse(Console.ReadLine(), out var uedt);
                        try
                        {
                            s_dal.Sale.Update(new DO.Sale(uid, upid, uqty, uprice, uactive, usdt, uedt));
                            Console.WriteLine("Sale updated.");
                        }
                        catch (Exception ex)
                        {
                            LogManager.WriteLog("DalTest", "Sales.Update", ex.Message);
                            Console.WriteLine($"Error: {ex.Message}");
                        }
                        break;
                    case "5":
                        Console.Write("Id: ");
                        if (int.TryParse(Console.ReadLine(), out var did))
                        {
                            try
                            {
                                Initialization.Delete<DO.Sale>(s_dal.Sale, did);
                                Console.WriteLine("Sale deleted.");
                            }
                            catch (Exception ex)
                            {
                                LogManager.WriteLog("DalTest", "Sales.Delete", ex.Message);
                                Console.WriteLine($"Error: {ex.Message}");
                            }
                        }
                        break;
                    default:
                        Console.WriteLine("Unknown option");
                        break;
                }
            }
            catch (Exception ex)
            {
                LogManager.WriteLog("DalTest", "SalesMenu", ex.Message);
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }

    private static void PrintProduct(DO.Product? p)
    {
        if (p is null) Console.WriteLine("Product not found.");
        else Console.WriteLine($"Product Id={p.Id}, Name={p.Name}, Category={p.Category}, Price={p.Price}, Stock={p.Stock}");
    }

    private static void PrintCustomer(DO.Customer? c)
    {
        if (c is null) Console.WriteLine("Customer not found.");
        else Console.WriteLine($"Customer Id={c.Id}, FullName={c.FullName}, Address={c.Address}, PhoneNumber={c.PhoneNumber}, IsClubMember={c.IsClubMember}");
    }

    private static void PrintSale(DO.Sale? s)
    {
        if (s is null) Console.WriteLine("Sale not found.");
        else Console.WriteLine($"Sale Id={s.Id}, ProductId={s.ProductId}, AmountRequired={s.AmountRequired}, SalePrice={s.SalePrice}, IsForClubMembersOnly={s.IsForClubMembersOnly}, Start={s.StartDate:d}, End={s.EndDate:d}");
    }
}
