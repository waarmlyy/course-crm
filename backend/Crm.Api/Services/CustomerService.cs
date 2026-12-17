using Crm.Api.Data;
using Crm.Api.DTOs;
using Crm.Api.Enums;
using Crm.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Crm.Api.Services;

public class CustomerService(CrmDbContext db, CurrentUser current, UserService users)
{
    // Возвращаем не готовый список, а запрос. Статистика и карточка используют тот же фильтр.
    public IQueryable<Customer> Visible()
    {
        if (current.IsAdmin)
            return db.Customers;
        return db.Customers.Where(c => c.ManagerId == current.Id);
    }

    private static IQueryable<CustomerDto> ToDtos(IQueryable<Customer> query)
    {
        return query.Select(c => new CustomerDto(c.Id, c.Name, c.Email, c.Phone, c.Company,
            c.Description, c.Status, c.CreatedAt, c.ManagerId, c.Manager.Name));
    }

    public Task<List<CustomerDto>> ListAsync(string? search, CustomerStatus? status)
    {
        var query = Visible();
        if (status != null)
            query = query.Where(c => c.Status == status);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLowerInvariant();
            query = query.Where(c => c.Name.ToLower().Contains(term)
                || (c.Email != null && c.Email.ToLower().Contains(term))
                || (c.Company != null && c.Company.ToLower().Contains(term))
                || (c.Phone != null && c.Phone.Contains(term)));
        }

        return ToDtos(query.OrderByDescending(c => c.Id)).ToListAsync();
    }

    public async Task<CustomerDto> GetAsync(int id)
    {
        var customer = await ToDtos(Visible().Where(c => c.Id == id)).SingleOrDefaultAsync();
        return customer ?? throw new ApiException(404, "Клиент не найден.");
    }

    public async Task<CustomerDto> CreateAsync(CustomerRequest input)
    {
        var customer = new Customer();
        customer.ManagerId = await users.ResolveManagerIdAsync(input.ManagerId);
        db.Customers.Add(customer);
        return await SaveAsync(customer, input);
    }

    public async Task<CustomerDto> UpdateAsync(int id, CustomerRequest input)
    {
        var customer = await Visible().SingleOrDefaultAsync(c => c.Id == id);
        if (customer == null)
            throw new ApiException(404, "Клиент не найден.");

        customer.ManagerId = await users.ResolveManagerIdAsync(input.ManagerId, customer.ManagerId);
        return await SaveAsync(customer, input);
    }

    private async Task<CustomerDto> SaveAsync(Customer customer, CustomerRequest input)
    {
        customer.Name = input.Name.Trim();
        customer.Email = input.Email?.Trim();
        customer.Phone = input.Phone?.Trim();
        customer.Company = input.Company?.Trim();
        customer.Description = input.Description?.Trim();
        customer.Status = input.Status;
        await db.SaveChangesAsync();
        return await GetAsync(customer.Id);
    }

    public async Task ArchiveAsync(int id)
    {
        var customer = await Visible().SingleOrDefaultAsync(c => c.Id == id);
        if (customer == null)
            throw new ApiException(404, "Клиент не найден.");

        // Физического DELETE нет: сохраняем задачи и историю контактов.
        customer.Status = CustomerStatus.Archived;
        await db.SaveChangesAsync();
    }

    public async Task RequireOpenAsync(int id)
    {
        var customer = await GetAsync(id);
        if (customer.Status == CustomerStatus.Archived)
            throw new ApiException(409, "Сначала верните клиента из архива.");
    }
}
