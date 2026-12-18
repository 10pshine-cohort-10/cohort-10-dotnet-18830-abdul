using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManagement.Core.DTOs.Dashboard;
using TaskManagement.Core.Interfaces;

namespace TaskManagement.API.Controllers;

/// <summary>
/// Dashboard screen ke counts (Pending / InProgress / Completed).
/// Admin ko saare tasks ka count, regular user ko sirf apne tasks ka.
/// </summary>
[Route("api/[controller]")]
[Authorize]
public class DashboardController : ApiControllerBase
{
    private readonly ITaskService _taskService;

    public DashboardController(ITaskService taskService)
    {
        ArgumentNullException.ThrowIfNull(taskService);
        _taskService = taskService;
    }

    /// <summary>GET /api/dashboard/summary</summary>
    [HttpGet("summary")]
    [ProducesResponseType<DashboardSummaryDto>(StatusCodes.Status200OK)]
    public async Task<ActionResult<DashboardSummaryDto>> GetSummary()
    {
        var summary = await _taskService.GetSummaryAsync(CurrentUser);
        return Ok(summary);
    }
}
