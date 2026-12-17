using Crm.Api.DTOs;
using Crm.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Crm.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/customers/{id:int}/interactions")]
public class InteractionsController(InteractionService service) : ControllerBase
{
    [HttpGet]
    public Task<List<InteractionDto>> List(int id) => service.ListAsync(id);

    [HttpPost]
    [ProducesResponseType(typeof(InteractionDto), 201)]
    public async Task<ActionResult<InteractionDto>> Create(int id, InteractionRequest input)
    {
        var item = await service.CreateAsync(id, input);
        return StatusCode(201, item);
    }
}
