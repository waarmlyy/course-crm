using Crm.Api.Data;
using Crm.Api.DTOs;
using Crm.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Crm.Api.Services;

public class InteractionService(CrmDbContext db, CurrentUser current, CustomerService customers)
{
    public async Task<List<InteractionDto>> ListAsync(int customerId)
    {
        // Проверяем право видеть клиента, прежде чем показывать его историю.
        await customers.GetAsync(customerId);
        return await db.Interactions.Where(i => i.CustomerId == customerId)
            .OrderByDescending(i => i.CreatedAt)
            .Select(i => new InteractionDto(i.Id, i.Type, i.Description,
                i.CreatedAt, i.CustomerId, i.CreatedByUserId, i.CreatedByUser.Name))
            .ToListAsync();
    }

    public async Task<InteractionDto> CreateAsync(int customerId, InteractionRequest input)
    {
        await customers.RequireOpenAsync(customerId);
        var item = new Interaction
        {
            Type = input.Type!.Value,
            Description = input.Description.Trim(),
            CustomerId = customerId,
            CreatedByUserId = current.Id
        };
        db.Interactions.Add(item);
        await db.SaveChangesAsync();

        var author = await db.Users.Where(u => u.Id == current.Id).Select(u => u.Name).SingleAsync();
        return new InteractionDto(item.Id, item.Type, item.Description,
            item.CreatedAt, item.CustomerId, item.CreatedByUserId, author);
    }
}
