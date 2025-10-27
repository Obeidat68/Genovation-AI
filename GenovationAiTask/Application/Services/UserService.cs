using GenovationAiTask.Application.DTOs;
using GenovationAiTask.Application.Interfaces;
using GenovationAiTask.Domain.Entities;

namespace GenovationAiTask.Application.Services;

public class UserService(IUnitOfWork unitOfWork, ILogger<UserService> logger) : IUserService
{
    private readonly IUnitOfWork _unitOfWork = unitOfWork;
    private readonly ILogger<UserService> _logger = logger;

    public async Task<UserResponse> CreateUserAsync(CreateUserRequest request)
    {
        _logger.LogInformation("Creating new user with username: {Username}", request.Username);

        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = request.Username,
            Email = request.Email,
            Role = request.Role,
            CreatedAt = DateTime.UtcNow
        };

        await _unitOfWork.Users.AddAsync(user);
        await _unitOfWork.SaveChangesAsync();

        return MapToResponse(user);
    }

    public async Task<UserResponse?> GetUserByIdAsync(Guid id)
    {
        _logger.LogInformation("Retrieving user with id: {UserId}", id);

        var user = await _unitOfWork.UsersRead.GetByIdAsync(id);
        return user != null ? MapToResponse(user) : null;
    }

    public async Task<IEnumerable<UserResponse>> GetAllUsersAsync()
    {
        _logger.LogInformation("Retrieving all users");

        var users = await _unitOfWork.UsersRead.GetAllAsync();
        return users.Select(MapToResponse);
    }

    public async Task<UserResponse?> UpdateUserAsync(Guid id, UpdateUserRequest request)
    {
        _logger.LogInformation("Updating user with id: {UserId}", id);

        var user = await _unitOfWork.Users.GetByIdAsync(id);
        if (user == null)
        {
            return null;
        }

        if (!string.IsNullOrEmpty(request.Username))
            user.Username = request.Username;

        if (!string.IsNullOrEmpty(request.Email))
            user.Email = request.Email;

        user.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.Users.UpdateAsync(user);
        await _unitOfWork.SaveChangesAsync();

        return MapToResponse(user);
    }

    public async Task<bool> DeleteUserAsync(Guid id)
    {
        _logger.LogInformation("Deleting user with id: {UserId}", id);

        var user = await _unitOfWork.Users.GetByIdAsync(id);
        if (user == null)
        {
            return false;
        }

        await _unitOfWork.Users.DeleteAsync(user);
        await _unitOfWork.SaveChangesAsync();

        return true;
    }

    private static UserResponse MapToResponse(User user)
    {
        return new UserResponse
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email,
            Role = user.Role,
            CreatedAt = user.CreatedAt,
            UpdatedAt = user.UpdatedAt
        };
    }
}

