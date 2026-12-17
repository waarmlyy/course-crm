using Crm.Api.DTOs;
using Crm.Api.Enums;
using Crm.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Crm.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/customers")]
public class CustomersController(CustomerService service) : ControllerBase
{
    [HttpGet]
    public Task<List<CustomerDto>> List(string? search, CustomerStatus? status)
    {
        return service.ListAsync(search, status);
    }

    [HttpGet("{id:int}")]
    public Task<CustomerDto> Get(int id) => service.GetAsync(id);

    [HttpPost]
    [ProducesResponseType(typeof(CustomerDto), 201)]
    public async Task<ActionResult<CustomerDto>> Create(CustomerRequest input)
    {
        var customer = await service.CreateAsync(input);
        return CreatedAtAction(nameof(Get), new { id = customer.Id }, customer);
    }

    [HttpPut("{id:int}")]
    public Task<CustomerDto> Update(int id, CustomerRequest input) => service.UpdateAsync(id, input);

    [HttpDelete("{id:int}")]
    [ProducesResponseType(204)]
    public async Task<IActionResult> Archive(int id)
    {
        await service.ArchiveAsync(id);
        return NoContent();
    }
}
