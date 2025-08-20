using CARS.Api.Domain;
using CARS.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace CARS.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class IncidentsController : ControllerBase
{
    private readonly ICrimeAnalysisService _svc;
    public IncidentsController(ICrimeAnalysisService svc) => _svc = svc;

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] Incident incident)
        => await _svc.CreateIncidentAsync(incident) ? Ok() : BadRequest();

    [HttpPatch("{id}/status")]
    public async Task<IActionResult> UpdateStatus(int id, [FromQuery] string status)
        => await _svc.UpdateIncidentStatusAsync(id, status) ? Ok() : NotFound();

    [HttpGet("range")]
    public async Task<IActionResult> InRange([FromQuery] DateTime start, [FromQuery] DateTime end)
        => Ok(await _svc.GetIncidentsInDateRangeAsync(start, end));

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string type)
        => Ok(await _svc.SearchIncidentsAsync(type));
}
