using GenovationAiTask.Application.DTOs;
using GenovationAiTask.Application.Interfaces;
using GenovationAiTask.Application.Services;
using GenovationAiTask.Domain.Entities;
using Microsoft.Extensions.Logging;
using Moq;
using TestTask = System.Threading.Tasks.Task;
using Xunit;

namespace GenovationAiTask.Tests.Services;

public class UserServiceTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly UserService _userService;
    private readonly Mock<ILogger<UserService>> _loggerMock;

    public UserServiceTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _loggerMock = new Mock<ILogger<UserService>>();
        _userService = new UserService(_unitOfWorkMock.Object, _loggerMock.Object);
    }

    [Fact]
    public async TestTask CreateUserAsync_ShouldReturnUserResponse()
    {
        
        var request = new CreateUserRequest
        {
            Username = "testuser",
            Email = "test@example.com",
            Role = "User"
        };

        var repositoryMock = new Mock<IRepository<User>>();
        _unitOfWorkMock.Setup(u => u.Users).Returns(repositoryMock.Object);
        _unitOfWorkMock.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

        
        var result = await _userService.CreateUserAsync(request);

        
        Assert.NotNull(result);
        Assert.Equal(request.Username, result.Username);
        Assert.Equal(request.Email, result.Email);
        Assert.Equal(request.Role, result.Role);
        repositoryMock.Verify(r => r.AddAsync(It.IsAny<User>()), Times.Once);
        _unitOfWorkMock.Verify(u => u.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async TestTask GetUserByIdAsync_WhenUserExists_ShouldReturnUserResponse()
    {
        
        var userId = Guid.NewGuid();
        var user = new User
        {
            Id = userId,
            Username = "testuser",
            Email = "test@example.com",
            Role = "User",
            CreatedAt = DateTime.UtcNow
        };

        var readRepositoryMock = new Mock<IReadRepository<User>>();
        readRepositoryMock.Setup(r => r.GetByIdAsync(userId)).ReturnsAsync(user);
        _unitOfWorkMock.Setup(u => u.UsersRead).Returns(readRepositoryMock.Object);

        
        var result = await _userService.GetUserByIdAsync(userId);

        
        Assert.NotNull(result);
        Assert.Equal(user.Id, result.Id);
        Assert.Equal(user.Username, result.Username);
    }

    [Fact]
    public async TestTask GetUserByIdAsync_WhenUserDoesNotExist_ShouldReturnNull()
    {
        
        var userId = Guid.NewGuid();
        var readRepositoryMock = new Mock<IReadRepository<User>>();
        readRepositoryMock.Setup(r => r.GetByIdAsync(userId)).ReturnsAsync((User?)null);
        _unitOfWorkMock.Setup(u => u.UsersRead).Returns(readRepositoryMock.Object);

        
        var result = await _userService.GetUserByIdAsync(userId);

        
        Assert.Null(result);
    }

    [Fact]
    public async TestTask GetAllUsersAsync_ShouldReturnAllUsers()
    {
        
        var users = new List<User>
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
                Role = "Admin"
            }
        };

        var readRepositoryMock = new Mock<IReadRepository<User>>();
        readRepositoryMock.Setup(r => r.GetAllAsync()).ReturnsAsync(users);
        _unitOfWorkMock.Setup(u => u.UsersRead).Returns(readRepositoryMock.Object);

        
        var result = await _userService.GetAllUsersAsync();

        
        Assert.NotNull(result);
        Assert.Equal(2, result.Count());
    }

    [Fact]
    public async TestTask UpdateUserAsync_ShouldReturnNull_WhenUserDoesNotExist()
    {
        
        var userId = Guid.NewGuid();
        var request = new UpdateUserRequest { Username = "updated" };

        var repositoryMock = new Mock<IRepository<User>>();
        repositoryMock.Setup(r => r.GetByIdAsync(userId)).ReturnsAsync((User?)null);
        _unitOfWorkMock.Setup(u => u.Users).Returns(repositoryMock.Object);

        
        var result = await _userService.UpdateUserAsync(userId, request);

        
        Assert.Null(result);
    }

    [Fact]
    public async TestTask UpdateUserAsync_ShouldUpdateOnlyProvidedFields()
    {
        
        var userId = Guid.NewGuid();
        var user = new User
        {
            Id = userId,
            Username = "oldusername",
            Email = "old@example.com",
            Role = "User",
            CreatedAt = DateTime.UtcNow
        };

        var request = new UpdateUserRequest { Username = "newusername" };

        var repositoryMock = new Mock<IRepository<User>>();
        repositoryMock.Setup(r => r.GetByIdAsync(userId)).ReturnsAsync(user);
        _unitOfWorkMock.Setup(u => u.Users).Returns(repositoryMock.Object);
        _unitOfWorkMock.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

        
        var result = await _userService.UpdateUserAsync(userId, request);

        
        Assert.NotNull(result);
        Assert.Equal("newusername", user.Username);
        Assert.Equal("old@example.com", user.Email);
    }

    [Fact]
    public async TestTask DeleteUserAsync_ShouldReturnTrue_WhenUserExists()
    {
        
        var userId = Guid.NewGuid();
        var user = new User { Id = userId };

        var repositoryMock = new Mock<IRepository<User>>();
        repositoryMock.Setup(r => r.GetByIdAsync(userId)).ReturnsAsync(user);
        _unitOfWorkMock.Setup(u => u.Users).Returns(repositoryMock.Object);
        _unitOfWorkMock.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

        
        var result = await _userService.DeleteUserAsync(userId);

        
        Assert.True(result);
        repositoryMock.Verify(r => r.DeleteAsync(It.IsAny<User>()), Times.Once);
    }

    [Fact]
    public async TestTask DeleteUserAsync_ShouldReturnFalse_WhenUserDoesNotExist()
    {
        
        var userId = Guid.NewGuid();

        var repositoryMock = new Mock<IRepository<User>>();
        repositoryMock.Setup(r => r.GetByIdAsync(userId)).ReturnsAsync((User?)null);
        _unitOfWorkMock.Setup(u => u.Users).Returns(repositoryMock.Object);

        
        var result = await _userService.DeleteUserAsync(userId);

        
        Assert.False(result);
    }

    [Fact]
    public async TestTask UpdateUserAsync_ShouldSetUpdatedAt()
    {
        
        var userId = Guid.NewGuid();
        var user = new User
        {
            Id = userId,
            Username = "user",
            Email = "user@example.com",
            Role = "User",
            CreatedAt = DateTime.UtcNow.AddDays(-5)
        };

        var request = new UpdateUserRequest { Username = "updateduser" };

        var repositoryMock = new Mock<IRepository<User>>();
        repositoryMock.Setup(r => r.GetByIdAsync(userId)).ReturnsAsync(user);
        _unitOfWorkMock.Setup(u => u.Users).Returns(repositoryMock.Object);
        _unitOfWorkMock.Setup(u => u.SaveChangesAsync()).ReturnsAsync(1);

        
        var result = await _userService.UpdateUserAsync(userId, request);

        
        Assert.NotNull(result);
        Assert.NotNull(user.UpdatedAt);
    }
}

