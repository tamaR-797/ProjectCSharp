namespace DalList.DalImplementation;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Tools;
using DalApi;
using DO;

/// <summary>
/// מימוש CRUD עבור מוצרים המשתמש ברשימת זיכרון.
/// </summary>
internal class ProductImplementation : IProduct
{
    /// <summary>
    /// מוסיף מוצר חדש ומחזיר את מזההו.
    /// </summary>
    /// <param name="item">המוצר להוספה.</param>
    /// <returns>המזהה שהוקצה למוצר.</returns>
    public int Create(Product item)
    {
        var method = MethodBase.GetCurrentMethod();
        LogManager.WriteLog(method?.DeclaringType?.FullName ?? "Unknown", method?.Name ?? "Create", $"Start Create for Id={item.Id}");

        if (DataSource.Products.Any(p => p.Id == item.Id && item.Id != 0))
        {
            var msg = $"Product עם המזהה {item.Id} כבר קיים.";
            LogManager.WriteLog(method?.DeclaringType?.FullName ?? "Unknown", method?.Name ?? "Create", msg);
            throw new DO.DalAlreadyExistsException(msg);
        }

        // אם המזהה לא סופק, בחר את המזהה הבא (max+1)
        var newId = item.Id != 0 ? item.Id : (DataSource.Products.Any() ? DataSource.Products.Max(p => p.Id) + 1 : 1);
        var newProduct = item with { Id = newId };
        DataSource.Products.Add(newProduct);
        LogManager.WriteLog(method?.DeclaringType?.FullName ?? "Unknown", method?.Name ?? "Create", $"Created Product Id={newId}");
        return newId;
    }

    /// <summary>
    /// קורא מוצר לפי מזהה.
    /// </summary>
    /// <param name="id">מזהה המוצר.</param>
    /// <returns>המוצר או null אם לא נמצא.</returns>
    public Product? Read(int id)
    {
        var method = MethodBase.GetCurrentMethod();
        LogManager.WriteLog(method?.DeclaringType?.FullName ?? "Unknown", method?.Name ?? "Read", $"Start Read Id={id}");
        var res = DataSource.Products.FirstOrDefault(p => p.Id == id);
        LogManager.WriteLog(method?.DeclaringType?.FullName ?? "Unknown", method?.Name ?? "Read", $"End Read Id={id} Found={res is not null}");
        return res;
    }

    /// <summary>
    /// קורא מוצר באמצעות מסנן ומחזיר את הפריט הראשון התואם.
    /// </summary>
    /// <param name="filter">פונקציית סינון.</param>
    /// <returns>המוצר או null אם לא נמצא.</returns>
    public Product? Read(Func<Product, bool> filter)
    {
        var method = MethodBase.GetCurrentMethod();
        LogManager.WriteLog(method?.DeclaringType?.FullName ?? "Unknown", method?.Name ?? "Read(filter)", "Start Read by filter");
        var res = DataSource.Products.FirstOrDefault(filter);
        LogManager.WriteLog(method?.DeclaringType?.FullName ?? "Unknown", method?.Name ?? "Read(filter)", $"End Read by filter Found={res is not null}");
        return res;
    }

    /// <summary>
    /// קורא את כל המוצרים עם אפשרות לספק מסנן.
    /// </summary>
    /// <param name="filter">פונקציית סינון אופציונלית.</param>
    /// <returns>אוסף המוצרים.</returns>
    public IEnumerable<Product?> ReadAll(Func<Product, bool>? filter = null)
    {
        var method = MethodBase.GetCurrentMethod();
        LogManager.WriteLog(method?.DeclaringType?.FullName ?? "Unknown", method?.Name ?? "ReadAll", "Start ReadAll");
        var list = filter == null
            ? DataSource.Products.Select(p => (Product?)p).ToList()
            : DataSource.Products.Where(filter).Select(p => (Product?)p).ToList();
        LogManager.WriteLog(method?.DeclaringType?.FullName ?? "Unknown", method?.Name ?? "ReadAll", $"End ReadAll Count={list.Count}");
        return list;
    }

    /// <summary>
    /// מעדכן מוצר קיים.
    /// </summary>
    /// <param name="item">המוצר המעודכן.</param>
    public void Update(Product item)
    {
        var method = MethodBase.GetCurrentMethod();
        LogManager.WriteLog(method?.DeclaringType?.FullName ?? "Unknown", method?.Name ?? "Update", $"Start Update Id={item.Id}");
        var found = DataSource.Products.Select((p, i) => new { Product = p, Index = i }).FirstOrDefault(x => x.Product.Id == item.Id);
        if (found is null)
        {
            var msg = $"Product עם המזהה {item.Id} לא נמצא.";
            LogManager.WriteLog(method?.DeclaringType?.FullName ?? "Unknown", method?.Name ?? "Update", msg);
            throw new DO.DalDoesNotExistException(msg);
        }

        DataSource.Products[found.Index] = item;
        LogManager.WriteLog(method?.DeclaringType?.FullName ?? "Unknown", method?.Name ?? "Update", $"End Update Id={item.Id}");
    }

    /// <summary>
    /// מוחק מוצר לפי מזהה.
    /// </summary>
    /// <param name="id">מזהה המוצר למחיקה.</param>
    public void Delete(int id)
    {
        var method = MethodBase.GetCurrentMethod();
        LogManager.WriteLog(method?.DeclaringType?.FullName ?? "Unknown", method?.Name ?? "Delete", $"Start Delete Id={id}");
        var product = DataSource.Products.FirstOrDefault(p => p.Id == id);
        if (product is null)
        {
            var msg = $"Product עם המזהה {id} לא נמצא.";
            LogManager.WriteLog(method?.DeclaringType?.FullName ?? "Unknown", method?.Name ?? "Delete", msg);
            throw new DO.DalDoesNotExistException(msg);
        }

        DataSource.Products.Remove(product);
        LogManager.WriteLog(method?.DeclaringType?.FullName ?? "Unknown", method?.Name ?? "Delete", $"End Delete Id={id}");
    }
}
