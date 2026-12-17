using Crm.Api.DTOs;
using Crm.Api.Enums;
using Crm.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskStatus = Crm.Api.Enums.TaskStatus;

namespace Crm.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/tasks")]
public class TasksController(TaskService service) : ControllerBase
{
    [HttpGet]
    public Task<List<TaskDto>> List(TaskStatus? status, TaskPriority? priority, int? customerId)
    {
        return service.ListAsync(status, priority, customerId);
    }

    [HttpPost]
    [ProducesResponseType(typeof(TaskDto), 201)]
    public async Task<ActionResult<TaskDto>> Create(TaskRequest input)
    {
        var task = await service.CreateAsync(input);
        return StatusCode(201, task);
    }

    [HttpPut("{id:int}")]
    public Task<TaskDto> Update(int id, TaskRequest input) => service.UpdateAsync(id, input);

    [HttpDelete("{id:int}")]
    [ProducesResponseType(204)]
    public async Task<IActionResult> Delete(int id)
    {
        await service.DeleteAsync(id);
        return NoContent();
    }
}
