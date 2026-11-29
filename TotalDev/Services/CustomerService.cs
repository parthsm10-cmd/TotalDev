using Microsoft.EntityFrameworkCore;
using TotalDev.Data;
using TotalDev.Models;

namespace TotalDev.Services;

public class CustomerService(AppDbContext db)
{
    public Task<List<Customer>> GetAllAsync() =>
        db.Customers.AsNoTracking().OrderBy(c => c.CustName).ToListAsync();

    public Task<int> GetCountAsync() => db.Customers.CountAsync();

    public Task<Customer?> GetByIdAsync(int id) =>
        db.Customers.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);

    public async Task CreateAsync(Customer customer)
    {
        customer.Id = await GetNextCustomerCodeAsync();
        customer.createdOn = DateTime.UtcNow;
        customer.modifyOn = DateTime.UtcNow;
        await db.Customers.AddAsync(customer);
        await db.SaveChangesAsync();
    }

    public async Task<bool> UpdateAsync(Customer customer)
    {
        if (customer.Id == 0) return false;
        var existing = await db.Customers.FirstOrDefaultAsync(c => c.Id == customer.Id);
        if (existing is null) return false;

        existing.CustName = customer.CustName;
        existing.Mobile = customer.Mobile;
        existing.City = customer.City;
        existing.Address = customer.Address;
        existing.Password = customer.Password;
        existing.IsActive = customer.IsActive;
        existing.modifyby = customer.modifyby;
        existing.modifyOn = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var customer = await db.Customers.FirstOrDefaultAsync(c => c.Id == id);
        if (customer is null) return false;
        db.Customers.Remove(customer);
        await db.SaveChangesAsync();
        return true;
    }
    public async Task<int> GetNextCustomerCodeAsync()
    {
        var max = await db.Customers.Select(c => (int?)c.Id).MaxAsync() ?? 0;
        return max + 1;
    }

    public List<Order_HDR> GetCustomerOrders(int customerId,DateTime selectedDate)
    {
        DateTime startDate = selectedDate.Date;
        DateTime endDate = startDate.AddDays(1);

        return db.Orders
            .Where(x =>
                x.CustomerId == customerId &&
                x.Ord_Date >= startDate &&
                x.Ord_Date < endDate)
            .OrderByDescending(x => x.Ord_No)
            .ToList();
    }
    public async Task<int> GetPendingOrderCountAsync(DateTime selectedDate)
    {
        DateTime startDate = selectedDate.Date;
        DateTime endDate = startDate.AddDays(1);

        return await db.Customers
            .Where(c => !db.Orders.Any(o =>
                o.CustomerId == c.Id &&
                o.Ord_Date >= startDate &&
                o.Ord_Date < endDate))
            .CountAsync();
    }

    public async Task<List<Customer>> GetPendingCustomersAsync(DateTime selectedDate)
    {
        DateTime startDate = selectedDate.Date;
        DateTime endDate = startDate.AddDays(1);

        return await db.Customers
            .Where(c => !db.Orders.Any(o =>
                o.CustomerId == c.Id &&
                o.Ord_Date >= startDate &&
                o.Ord_Date < endDate))
            .ToListAsync();
    }

    //public async Task<int> GetPendingOrderCountAsync(DateTime selectedDate)
    //{
    //    DateTime startDate = selectedDate.Date;
    //    DateTime endDate = startDate.AddDays(1);

    //    return await db.Customers
    //        .Where(c => !db.Orders.Any(o =>
    //            o.CustomerId == c.Id &&
    //            o.Ord_Date >= startDate &&
    //            o.Ord_Date < endDate))
    //        .CountAsync();
    //}

    //public async Task<List<Customer>> GetPendingCustomersAsync(DateTime selectedDate)
    //{
    //    DateTime startDate = selectedDate.Date;
    //    DateTime endDate = startDate.AddDays(1);

    //    return await db.Customers
    //        .Where(c => !db.Orders.Any(o =>
    //            o.CustomerId == c.Id &&
    //            o.Ord_Date >= startDate &&
    //            o.Ord_Date < endDate))
    //        .ToListAsync();
    //}

}
