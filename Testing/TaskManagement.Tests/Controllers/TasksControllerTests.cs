using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using TaskManagement.API.Controllers;
using TaskManagement.Core.Common;
using TaskManagement.Core.DTOs.Tasks;
using TaskManagement.Core.Enums;
using TaskManagement.Core.Interfaces;

namespace TaskManagement.Tests.Controllers;

/// <summary>
/// Controller tests: check karte hain ke service ke har jawab par controller sahi HTTP status code deta hai.
/// Service ko mock karte hain, aur ek "fake" login user (claims) controller ko dete hain.
/// </summary>
public class TasksControllerTests
{
    private readonly Mock<ITaskService> _service = new();
    private readonly TasksController _controller;

    public TasksControllerTests()
    {
        _controller = new TasksController(_service.Object, NullLogger<TasksController>.Instance)
        {
            ControllerContext = new ControllerContext { HttpContext = HttpContextFor(userId: 2, role: "User") }
        };
    }

    private static DefaultHttpContext HttpContextFor(int userId, string role)
    {
        var identity = new ClaimsIdentity(new[]
        {
            new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
            new Claim(ClaimTypes.Role, role)
        }, "TestAuth");

        return new DefaultHttpContext { User = new ClaimsPrincipal(identity) };
    }

    private static TaskResponseDto SampleDto(int id = 5) => new() { Id = id, Title = "Sample" };

    [Fact]
    public async Task GetAll_ReturnsOkWithTasks()
    {
        _service.Setup(s => s.GetAllAsync(It.IsAny<TaskFilterDto>(), It.IsAny<CurrentUser>()))
            .ReturnsAsync(new List<TaskResponseDto> { SampleDto(1), SampleDto(2) });

        var response = await _controller.GetAll(new TaskFilterDto());

        var ok = Assert.IsType<OkObjectResult>(response.Result);
        var tasks = Assert.IsType<List<TaskResponseDto>>(ok.Value);
        Assert.Equal(2, tasks.Count);
    }

    [Fact]
    public async Task GetById_PassesCurrentUserFromTokenToService()
    {
        _service.Setup(s => s.GetByIdAsync(5, It.IsAny<CurrentUser>()))
            .ReturnsAsync(ServiceResult<TaskResponseDto>.Success(SampleDto()));

        await _controller.GetById(5);

        _service.Verify(s => s.GetByIdAsync(5, It.Is<CurrentUser>(u => u.UserId == 2 && !u.IsAdmin)), Times.Once);
    }

    [Fact]
    public async Task GetById_WhenFound_ReturnsOk()
    {
        _service.Setup(s => s.GetByIdAsync(5, It.IsAny<CurrentUser>()))
            .ReturnsAsync(ServiceResult<TaskResponseDto>.Success(SampleDto()));

        var response = await _controller.GetById(5);

        Assert.IsType<OkObjectResult>(response.Result);
    }

    [Fact]
    public async Task GetById_WhenNotFound_Returns404WithProblemDetails()
    {
        _service.Setup(s => s.GetByIdAsync(99, It.IsAny<CurrentUser>()))
            .ReturnsAsync(ServiceResult<TaskResponseDto>.NotFound("Task with id 99 not found."));

        var response = await _controller.GetById(99);

        var result = Assert.IsType<ObjectResult>(response.Result);
        Assert.Equal(StatusCodes.Status404NotFound, result.StatusCode);
        var problem = Assert.IsType<ProblemDetails>(result.Value);
        Assert.Equal("Task with id 99 not found.", problem.Detail);
    }

    [Fact]
    public async Task GetById_WhenForbidden_Returns403()
    {
        _service.Setup(s => s.GetByIdAsync(7, It.IsAny<CurrentUser>()))
            .ReturnsAsync(ServiceResult<TaskResponseDto>.Forbidden("No access"));

        var response = await _controller.GetById(7);

        var result = Assert.IsType<ObjectResult>(response.Result);
        Assert.Equal(StatusCodes.Status403Forbidden, result.StatusCode);
    }

    [Fact]
    public async Task Create_WhenValid_ReturnsCreatedAtGetById()
    {
        _service.Setup(s => s.CreateAsync(It.IsAny<CreateTaskDto>(), It.IsAny<CurrentUser>()))
            .ReturnsAsync(ServiceResult<TaskResponseDto>.Success(SampleDto(12)));

        var response = await _controller.Create(new CreateTaskDto { Title = "New task" });

        var created = Assert.IsType<CreatedAtActionResult>(response.Result);
        Assert.Equal(nameof(TasksController.GetById), created.ActionName);
        Assert.Equal(12, ((TaskResponseDto)created.Value!).Id);
    }

    [Fact]
    public async Task Create_WhenInvalid_Returns400()
    {
        _service.Setup(s => s.CreateAsync(It.IsAny<CreateTaskDto>(), It.IsAny<CurrentUser>()))
            .ReturnsAsync(ServiceResult<TaskResponseDto>.Invalid("Due date cannot be in the past."));

        var response = await _controller.Create(new CreateTaskDto { Title = "Old" });

        var result = Assert.IsType<ObjectResult>(response.Result);
        Assert.Equal(StatusCodes.Status400BadRequest, result.StatusCode);
    }

    [Fact]
    public async Task UpdateStatus_WhenSuccessful_ReturnsOkAndPassesStatusToService()
    {
        _service.Setup(s => s.UpdateStatusAsync(5, TaskItemStatus.Completed, It.IsAny<CurrentUser>()))
            .ReturnsAsync(ServiceResult<TaskResponseDto>.Success(SampleDto()));

        var response = await _controller.UpdateStatus(5, new UpdateTaskStatusDto { Status = TaskItemStatus.Completed });

        Assert.IsType<OkObjectResult>(response.Result);
        _service.Verify(s => s.UpdateStatusAsync(5, TaskItemStatus.Completed, It.Is<CurrentUser>(u => u.UserId == 2)), Times.Once);
    }

    [Fact]
    public async Task Delete_WhenSuccessful_ReturnsNoContent()
    {
        _service.Setup(s => s.DeleteAsync(5, It.IsAny<CurrentUser>()))
            .ReturnsAsync(ServiceResult<bool>.Success(true));

        var response = await _controller.Delete(5);

        Assert.IsType<NoContentResult>(response);
    }

    [Fact]
    public async Task GetAll_WithoutValidUserClaims_ThrowsUnauthorizedAccess()
    {
        _controller.ControllerContext.HttpContext = new DefaultHttpContext(); // koi login nahi

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => _controller.GetAll(new TaskFilterDto()));
    }
}
