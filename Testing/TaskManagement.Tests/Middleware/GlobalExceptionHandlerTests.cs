using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using TaskManagement.API.Middleware;

namespace TaskManagement.Tests.Middleware;

/// <summary>Global exception handler: sahi status code aur saaf JSON error message.</summary>
public class GlobalExceptionHandlerTests
{
    private static GlobalExceptionHandler CreateHandler(string environmentName)
    {
        var environment = new Mock<IHostEnvironment>();
        environment.Setup(e => e.EnvironmentName).Returns(environmentName);
        return new GlobalExceptionHandler(NullLogger<GlobalExceptionHandler>.Instance, environment.Object);
    }

    private static DefaultHttpContext CreateContext()
    {
        var context = new DefaultHttpContext();
        context.Request.Method = "GET";
        context.Request.Path = "/api/tasks";
        context.Response.Body = new MemoryStream();
        return context;
    }

    private static async Task<JsonElement> ReadBodyAsync(HttpContext context)
    {
        context.Response.Body.Position = 0;
        using var document = await JsonDocument.ParseAsync(context.Response.Body);
        return document.RootElement.Clone();
    }

    [Fact]
    public async Task UnexpectedException_InProduction_Returns500AndHidesDetails()
    {
        var handler = CreateHandler(Environments.Production);
        var context = CreateContext();

        var handled = await handler.TryHandleAsync(context, new InvalidOperationException("SQL connection string secret"), CancellationToken.None);

        Assert.True(handled);
        Assert.Equal(StatusCodes.Status500InternalServerError, context.Response.StatusCode);
        var body = await ReadBodyAsync(context);
        Assert.Equal(500, body.GetProperty("status").GetInt32());
        Assert.DoesNotContain("secret", body.GetProperty("detail").GetString());
        Assert.True(body.TryGetProperty("traceId", out _));
    }

    [Fact]
    public async Task UnexpectedException_InDevelopment_ShowsMessage()
    {
        var handler = CreateHandler(Environments.Development);
        var context = CreateContext();

        await handler.TryHandleAsync(context, new InvalidOperationException("Something broke"), CancellationToken.None);

        var body = await ReadBodyAsync(context);
        Assert.Equal("Something broke", body.GetProperty("detail").GetString());
    }

    [Fact]
    public async Task UnauthorizedAccessException_Returns401()
    {
        var handler = CreateHandler(Environments.Production);
        var context = CreateContext();

        await handler.TryHandleAsync(context, new UnauthorizedAccessException("Invalid token"), CancellationToken.None);

        Assert.Equal(StatusCodes.Status401Unauthorized, context.Response.StatusCode);
    }

    [Fact]
    public async Task KeyNotFoundException_Returns404()
    {
        var handler = CreateHandler(Environments.Production);
        var context = CreateContext();

        await handler.TryHandleAsync(context, new KeyNotFoundException("Missing"), CancellationToken.None);

        Assert.Equal(StatusCodes.Status404NotFound, context.Response.StatusCode);
    }
}
