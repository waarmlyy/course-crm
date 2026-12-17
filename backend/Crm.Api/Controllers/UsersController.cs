using Crm.Api.DTOs;
using Crm.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Crm.Api.Controllers;

[ApiController]
[Authorize(Roles = "Admin")]
[Route("api/users")]
public class UsersController(UserService service) : ControllerBase
{
    [HttpGet]
    public Task<List<UserDto>> List() => service.ListAsync();

    [HttpPost]
    [ProducesResponseType(typeof(UserDto), 201)]
    public async Task<ActionResult<UserDto>> Create(ManagerRequest input)
    {
        var user = await service.CreateAsync(input);
        return StatusCode(201, user);
    }

    [HttpPut("{id:int}")]
    public Task<UserDto> Update(int id, ManagerRequest input) => service.UpdateAsync(id, input);
}
