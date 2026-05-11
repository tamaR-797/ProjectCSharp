namespace DalList.DalImplementation;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Tools;
using DalApi;
using DO;

/// <summary>
/// מימוש CRUD עבור מבצעי מכירה המשתמש ברשימת זיכרון.
/// </summary>
internal class SaleImplementation : ISale
{
    /// <summary>
    /// מוסיף מבצע חדש ומחזיר את מזההו.
    /// מזהה רץ מנוהל דרך DataSource.Config.SaleRunningId.
    /// </summary>
    /// <param name="item">המבצע להוספה.</param>
    /// <returns>המזהה שהוקצה למבצע.</returns>
    public int Create(Sale item)
    {
        var method = MethodBase.GetCurrentMethod();
        LogManager.WriteLog(method?.DeclaringType?.FullName ?? "Unknown", method?.Name ?? "Create", $"Start Create Id={item.Id}");

        if (item.Id != 0 && DataSource.Sales.Any(s => s.Id == item.Id))
        {
            var msg = $"Sale עם המזהה {item.Id} כבר קיים.";
            LogManager.WriteLog(method?.DeclaringType?.FullName ?? "Unknown", method?.Name ?? "Create", msg);
            throw new DO.DalAlreadyExistsException(msg);
        }

        var newId = item.Id != 0 ? item.Id : DataSource.Config.SaleRunningId++;
        var newSale = item with { Id = newId };
        DataSource.Sales.Add(newSale);
        LogManager.WriteLog(method?.DeclaringType?.FullName ?? "Unknown", method?.Name ?? "Create", $"End Create Id={newId}");
        return newId;
    }

    /// <summary>
    /// קורא מבצע לפי מזהה.
    /// </summary>
    /// <param name="id">מזהה המבצע.</param>
    /// <returns>המבצע או null אם לא נמצא.</returns>
    public Sale? Read(int id)
    {
        var method = MethodBase.GetCurrentMethod();
        LogManager.WriteLog(method?.DeclaringType?.FullName ?? "Unknown", method?.Name ?? "Read", $"Start Read Id={id}");
        var res = DataSource.Sales.FirstOrDefault(s => s.Id == id);
        LogManager.WriteLog(method?.DeclaringType?.FullName ?? "Unknown", method?.Name ?? "Read", $"End Read Id={id} Found={res is not null}");
        return res;
    }

    /// <summary>
    /// קורא מבצע באמצעות מסנן ומחזיר את הפריט הראשון התואם.
    /// </summary>
    /// <param name="filter">פונקציית סינון.</param>
    /// <returns>המבצע או null אם לא נמצא.</returns>
    public Sale? Read(Func<Sale, bool> filter)
    {
        var method = MethodBase.GetCurrentMethod();
        LogManager.WriteLog(method?.DeclaringType?.FullName ?? "Unknown", method?.Name ?? "Read(filter)", "Start Read by filter");
        var res = DataSource.Sales.FirstOrDefault(filter);
        LogManager.WriteLog(method?.DeclaringType?.FullName ?? "Unknown", method?.Name ?? "Read(filter)", $"End Read by filter Found={res is not null}");
        return res;
    }

    /// <summary>
    /// קורא את כל המבצעים עם אפשרות לספק מסנן.
    /// </summary>
    /// <param name="filter">פונקציית סינון אופציונלית.</param>
    /// <returns>אוסף המבצעים.</returns>
    public IEnumerable<Sale?> ReadAll(Func<Sale, bool>? filter = null)
    {
        var method = MethodBase.GetCurrentMethod();
        LogManager.WriteLog(method?.DeclaringType?.FullName ?? "Unknown", method?.Name ?? "ReadAll", "Start ReadAll");
        var list = filter == null
            ? DataSource.Sales.Select(s => (Sale?)s).ToList()
            : DataSource.Sales.Where(filter).Select(s => (Sale?)s).ToList();
        LogManager.WriteLog(method?.DeclaringType?.FullName ?? "Unknown", method?.Name ?? "ReadAll", $"End ReadAll Count={list.Count}");
        return list;
    }

    /// <summary>
    /// מעדכן מבצע קיים.
    /// </summary>
    /// <param name="item">המבצע המעודכן.</param>
    public void Update(Sale item)
    {
        var method = MethodBase.GetCurrentMethod();
        LogManager.WriteLog(method?.DeclaringType?.FullName ?? "Unknown", method?.Name ?? "Update", $"Start Update Id={item.Id}");
        var found = DataSource.Sales.Select((s, i) => new { Sale = s, Index = i }).FirstOrDefault(x => x.Sale.Id == item.Id);
        if (found is null)
        {
            var msg = $"Sale עם המזהה {item.Id} לא נמצא.";
            LogManager.WriteLog(method?.DeclaringType?.FullName ?? "Unknown", method?.Name ?? "Update", msg);
            throw new DO.DalDoesNotExistException(msg);
        }

        DataSource.Sales[found.Index] = item;
        LogManager.WriteLog(method?.DeclaringType?.FullName ?? "Unknown", method?.Name ?? "Update", $"End Update Id={item.Id}");
    }

    /// <summary>
    /// מוחק מבצע לפי מזהה.
    /// </summary>
    /// <param name="id">מזהה המבצע למחיקה.</param>
    public void Delete(int id)
    {
        var method = MethodBase.GetCurrentMethod();
        LogManager.WriteLog(method?.DeclaringType?.FullName ?? "Unknown", method?.Name ?? "Delete", $"Start Delete Id={id}");
        var sale = DataSource.Sales.FirstOrDefault(s => s.Id == id);
        if (sale is null)
        {
            var msg = $"Sale עם המזהה {id} לא נמצא.";
            LogManager.WriteLog(method?.DeclaringType?.FullName ?? "Unknown", method?.Name ?? "Delete", msg);
            throw new DO.DalDoesNotExistException(msg);
        }

        DataSource.Sales.Remove(sale);
        LogManager.WriteLog(method?.DeclaringType?.FullName ?? "Unknown", method?.Name ?? "Delete", $"End Delete Id={id}");
    }
}
