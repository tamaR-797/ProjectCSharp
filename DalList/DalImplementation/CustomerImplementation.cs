namespace DalList.DalImplementation;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Tools;
using DalApi;
using DO;

/// <summary>
/// מימוש CRUD עבור לקוחות המשתמש ברשימת זיכרון.
/// </summary>
internal class CustomerImplementation : ICustomer
{
    /// <summary>
    /// מוסיף לקוח חדש ומחזיר את מזההו.
    /// </summary>
    /// <param name="item">הלקוח להוספה.</param>
    /// <returns>המזהה שהוקצה ללקוח.</returns>
    public int Create(Customer item)
    {
        var method = MethodBase.GetCurrentMethod();
        LogManager.WriteLog(method?.DeclaringType?.FullName ?? "Unknown", method?.Name ?? "Create", $"Start Create Id={item.Id}");

        if (DataSource.Customers.Any(c => c.Id == item.Id && item.Id != 0))
        {
            var msg = $"Customer עם המזהה {item.Id} כבר קיים.";
            LogManager.WriteLog(method?.DeclaringType?.FullName ?? "Unknown", method?.Name ?? "Create", msg);
            throw new DO.DalAlreadyExistsException(msg);
        }

        var newId = item.Id != 0 ? item.Id : (DataSource.Customers.Any() ? DataSource.Customers.Max(c => c.Id) + 1 : 1);
        var newCustomer = item with { Id = newId };
        DataSource.Customers.Add(newCustomer);
        LogManager.WriteLog(method?.DeclaringType?.FullName ?? "Unknown", method?.Name ?? "Create", $"End Create Id={newId}");
        return newId;
    }

    /// <summary>
    /// קורא לקוח לפי מזהה.
    /// </summary>
    /// <param name="id">מזהה הלקוח.</param>
    /// <returns>הלקוח או null אם לא נמצא.</returns>
    public Customer? Read(int id)
    {
        var method = MethodBase.GetCurrentMethod();
        LogManager.WriteLog(method?.DeclaringType?.FullName ?? "Unknown", method?.Name ?? "Read", $"Start Read Id={id}");
        var res = DataSource.Customers.FirstOrDefault(c => c.Id == id);
        LogManager.WriteLog(method?.DeclaringType?.FullName ?? "Unknown", method?.Name ?? "Read", $"End Read Id={id} Found={res is not null}");
        return res;
    }

    /// <summary>
    /// קורא לקוח באמצעות מסנן ומחזיר את הפריט הראשון התואם.
    /// </summary>
    /// <param name="filter">פונקציית סינון.</param>
    /// <returns>הלקוח או null אם לא נמצא.</returns>
    public Customer? Read(Func<Customer, bool> filter)
    {
        var method = MethodBase.GetCurrentMethod();
        LogManager.WriteLog(method?.DeclaringType?.FullName ?? "Unknown", method?.Name ?? "Read(filter)", "Start Read by filter");
        var res = DataSource.Customers.FirstOrDefault(filter);
        LogManager.WriteLog(method?.DeclaringType?.FullName ?? "Unknown", method?.Name ?? "Read(filter)", $"End Read by filter Found={res is not null}");
        return res;
    }

    /// <summary>
    /// קורא את כל הלקוחות עם אפשרות לספק מסנן.
    /// </summary>
    /// <param name="filter">פונקציית סינון אופציונלית.</param>
    /// <returns>אוסף הלקוחות.</returns>
    public IEnumerable<Customer?> ReadAll(Func<Customer, bool>? filter = null)
    {
        var method = MethodBase.GetCurrentMethod();
        LogManager.WriteLog(method?.DeclaringType?.FullName ?? "Unknown", method?.Name ?? "ReadAll", "Start ReadAll");
        var list = filter == null
            ? DataSource.Customers.Select(c => (Customer?)c).ToList()
            : DataSource.Customers.Where(filter).Select(c => (Customer?)c).ToList();
        LogManager.WriteLog(method?.DeclaringType?.FullName ?? "Unknown", method?.Name ?? "ReadAll", $"End ReadAll Count={list.Count}");
        return list;
    }

    /// <summary>
    /// מעדכן לקוח קיים.
    /// </summary>
    /// <param name="item">הלקוח המעודכן.</param>
    public void Update(Customer item)
    {
        var method = MethodBase.GetCurrentMethod();
        LogManager.WriteLog(method?.DeclaringType?.FullName ?? "Unknown", method?.Name ?? "Update", $"Start Update Id={item.Id}");
        var found = DataSource.Customers.Select((c, i) => new { Customer = c, Index = i }).FirstOrDefault(x => x.Customer.Id == item.Id);
        if (found is null)
        {
            var msg = $"Customer עם המזהה {item.Id} לא נמצא.";
            LogManager.WriteLog(method?.DeclaringType?.FullName ?? "Unknown", method?.Name ?? "Update", msg);
            throw new DO.DalDoesNotExistException(msg);
        }

        DataSource.Customers[found.Index] = item;
        LogManager.WriteLog(method?.DeclaringType?.FullName ?? "Unknown", method?.Name ?? "Update", $"End Update Id={item.Id}");
    }

    /// <summary>
    /// מוחק לקוח לפי מזהה.
    /// </summary>
    /// <param name="id">מזהה הלקוח למחיקה.</param>
    public void Delete(int id)
    {
        var method = MethodBase.GetCurrentMethod();
        LogManager.WriteLog(method?.DeclaringType?.FullName ?? "Unknown", method?.Name ?? "Delete", $"Start Delete Id={id}");
        var customer = DataSource.Customers.FirstOrDefault(c => c.Id == id);
        if (customer is null)
        {
            var msg = $"Customer עם המזהה {id} לא נמצא.";
            LogManager.WriteLog(method?.DeclaringType?.FullName ?? "Unknown", method?.Name ?? "Delete", msg);
            throw new DO.DalDoesNotExistException(msg);
        }

        DataSource.Customers.Remove(customer);
        LogManager.WriteLog(method?.DeclaringType?.FullName ?? "Unknown", method?.Name ?? "Delete", $"End Delete Id={id}");
    }
}
