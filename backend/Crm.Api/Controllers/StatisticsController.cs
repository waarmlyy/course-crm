using Crm.Api.DTOs;
using Crm.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Crm.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/statistics")]
public class StatisticsController(StatisticsService service) : ControllerBase
{
    [HttpGet]
    public Task<StatisticsDto> Get() => service.GetAsync();
}
