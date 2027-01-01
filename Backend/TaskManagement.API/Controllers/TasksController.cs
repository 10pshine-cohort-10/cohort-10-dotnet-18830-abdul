using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManagement.Core.DTOs.Tasks;
using TaskManagement.Core.Interfaces;

namespace TaskManagement.API.Controllers;

/// <summary>
/// Tasks ke CRUD endpoints. URL: /api/tasks
/// [Authorize] = sirf login wale user (valid JWT token ke saath). Token nahi to 401.
/// Role-based rules (Admin vs User) TaskService mein hain.
/// </summary>
[Route("api/[controller]")]
[Authorize]
public class TasksController : ApiControllerBase
{
    private readonly ITaskService _taskService;
    private readonly ILogger<TasksController> _logger;

    public TasksController(ITaskService taskService, ILogger<TasksController> logger)
    {
        ArgumentNullException.ThrowIfNull(taskService);
        ArgumentNullException.ThrowIfNull(logger);
        _taskService = taskService;
        _logger = logger;
    }

    /// <summary>Tasks ki list, optional filters ke saath. GET /api/tasks?status=Pending&amp;search=react</summary>
    [HttpGet]
    [ProducesResponseType<List<TaskResponseDto>>(StatusCodes.Status200OK)]
    public async Task<ActionResult<List<TaskResponseDto>>> GetAll([FromQuery] TaskFilterDto filter)
    {
        var tasks = await _taskService.GetAllAsync(filter, CurrentUser);
        return Ok(tasks);
    }

    /// <summary>Ek task ki detail. GET /api/tasks/5</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType<TaskResponseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TaskResponseDto>> GetById(int id)
    {
        var result = await _taskService.GetByIdAsync(id, CurrentUser);
        return result.IsSuccess ? Ok(result.Data) : ToErrorResponse(result);
    }

    /// <summary>Naya task banana. POST /api/tasks</summary>
    [HttpPost]
    [ProducesResponseType<TaskResponseDto>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<TaskResponseDto>> Create([FromBody] CreateTaskDto dto)
    {
        var user = CurrentUser;
        var result = await _taskService.CreateAsync(dto, user);
        if (!result.IsSuccess)
        {
            return ToErrorResponse(result);
        }

        _logger.LogInformation("User {UserId} created task {TaskId} ({Title})",
            user.UserId, result.Data!.Id, result.Data.Title);

        return CreatedAtAction(nameof(GetById), new { id = result.Data.Id }, result.Data);
    }

    /// <summary>Task update karna. PUT /api/tasks/5</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType<TaskResponseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TaskResponseDto>> Update(int id, [FromBody] UpdateTaskDto dto)
    {
        var user = CurrentUser;
        var result = await _taskService.UpdateAsync(id, dto, user);
        if (!result.IsSuccess)
        {
            return ToErrorResponse(result);
        }

        _logger.LogInformation("User {UserId} updated task {TaskId}. Status: {Status}",
            user.UserId, id, result.Data!.Status);

        return Ok(result.Data);
    }

    /// <summary>
    /// Sirf status badalna. PATCH /api/tasks/5/status  body: { "status": "Completed" }
    /// Baqi fields server par jaisi hain waisi rehti hain.
    /// </summary>
    [HttpPatch("{id:int}/status")]
    [ProducesResponseType<TaskResponseDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TaskResponseDto>> UpdateStatus(int id, [FromBody] UpdateTaskStatusDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);
        if (dto.Status is null)
        {
            // [ApiController] + [Required] isay pehle hi 400 bana deta hai; ye sirf hifazat ke liye
            return ValidationProblem("Status is required.");
        }

        var user = CurrentUser;
        var result = await _taskService.UpdateStatusAsync(id, dto.Status.Value, user);
        if (!result.IsSuccess)
        {
            return ToErrorResponse(result);
        }

        _logger.LogInformation("User {UserId} changed status of task {TaskId} to {Status}",
            user.UserId, id, result.Data!.Status);
        return Ok(result.Data);
    }

    /// <summary>Task delete karna. DELETE /api/tasks/5</summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id)
    {
        var user = CurrentUser;
        var result = await _taskService.DeleteAsync(id, user);
        if (!result.IsSuccess)
        {
            return ToErrorResponse(result);
        }

        _logger.LogInformation("User {UserId} deleted task {TaskId}", user.UserId, id);
        return NoContent();
    }
}
