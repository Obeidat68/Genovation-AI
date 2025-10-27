using GenovationAiTask.Application.DTOs;
using GenovationAiTask.Application.Interfaces;
using GenovationAiTask.Controllers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using TestTask = System.Threading.Tasks.Task;
using Xunit;

namespace GenovationAiTask.Tests.Controllers;

public class UsersControllerTests
{
    private readonly Mock<IUserService> _userServiceMock;
    private readonly Mock<ILogger<UsersController>> _loggerMock;
    private readonly UsersController _controller;

    public UsersControllerTests()
    {
        _userServiceMock = new Mock<IUserService>();
        _loggerMock = new Mock<ILogger<UsersController>>();
        _controller = new UsersController(_userServiceMock.Object, _loggerMock.Object);
    }

    [Fact]
    public async TestTask CreateUser_ShouldReturnCreatedAtAction()
    {
        
        var request = new CreateUserRequest
        {
            Username = "testuser",
            Email = "test@example.com",
            Role = "User"
        };

        var expectedUser = new UserResponse
        {
            Id = Guid.NewGuid(),
            Username = request.Username,
            Email = request.Email,
            Role = request.Role,
            CreatedAt = DateTime.UtcNow
        };

        _userServiceMock.Setup(s => s.CreateUserAsync(request)).ReturnsAsync(expectedUser);

        
        var result = await _controller.CreateUser(request);

        
        var createdAtActionResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        var returnedUser = Assert.IsType<UserResponse>(createdAtActionResult.Value);
        Assert.Equal(expectedUser.Id, returnedUser.Id);
        Assert.Equal(expectedUser.Username, returnedUser.Username);
    }

    [Fact]
    public async TestTask GetUser_WhenUserExists_ShouldReturnOk()
    {
        
        var userId = Guid.NewGuid();
        var expectedUser = new UserResponse
        {
            Id = userId,
            Username = "testuser",
            Email = "test@example.com",
            Role = "User",
            CreatedAt = DateTime.UtcNow
        };

        _userServiceMock.Setup(s => s.GetUserByIdAsync(userId)).ReturnsAsync(expectedUser);

        
        var result = await _controller.GetUser(userId);

        
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnedUser = Assert.IsType<UserResponse>(okResult.Value);
        Assert.Equal(expectedUser.Id, returnedUser.Id);
    }

    [Fact]
    public async TestTask GetUser_WhenUserDoesNotExist_ShouldReturnNotFound()
    {
        
        var userId = Guid.NewGuid();
        _userServiceMock.Setup(s => s.GetUserByIdAsync(userId)).ReturnsAsync((UserResponse?)null);

        
        var result = await _controller.GetUser(userId);

        
        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result.Result);
        Assert.Contains("not found", notFoundResult.Value?.ToString() ?? string.Empty);
    }

    [Fact]
    public async TestTask GetAllUsers_ShouldReturnOk_WithUsersList()
    {
        
        var users = new List<UserResponse>
        {
            new() {
                Id = Guid.NewGuid(),
                Username = "user1",
                Email = "user1@example.com",
                Role = "User"
            },
            new() {
                Id = Guid.NewGuid(),
                Username = "user2",
                Email = "user2@example.com",
                Role = "User"
            }
        };

        _userServiceMock.Setup(s => s.GetAllUsersAsync()).ReturnsAsync(users);

        
        var result = await _controller.GetAllUsers();

        
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnedUsers = Assert.IsAssignableFrom<IEnumerable<UserResponse>>(okResult.Value);
        Assert.Equal(2, returnedUsers.Count());
    }

    [Fact]
    public async TestTask CreateUser_ShouldReturnBadRequest_WhenExceptionOccurs()
    {
        
        var request = new CreateUserRequest
        {
            Username = "testuser",
            Email = "test@example.com",
            Role = "User"
        };

        _userServiceMock.Setup(s => s.CreateUserAsync(request))
            .ThrowsAsync(new Exception("Database error"));

        
        var result = await _controller.CreateUser(request);

        
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Equal("Database error", badRequestResult.Value);
    }

    [Fact]
    public async TestTask DeleteUser_ShouldReturnNoContent_WhenDeleted()
    {
        
        var userId = Guid.NewGuid();
        _userServiceMock.Setup(s => s.DeleteUserAsync(userId)).ReturnsAsync(true);

        
        var result = await _controller.DeleteUser(userId);

        
        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async TestTask DeleteUser_ShouldReturnNotFound_WhenUserDoesNotExist()
    {
        
        var userId = Guid.NewGuid();
        _userServiceMock.Setup(s => s.DeleteUserAsync(userId)).ReturnsAsync(false);

        
        var result = await _controller.DeleteUser(userId);

        
        var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
        Assert.Contains("not found", notFoundResult.Value?.ToString() ?? string.Empty);
    }
}

