using System.Text.RegularExpressions;
using ECommerceDapperApp.Data.Repository;
using ECommerceDapperApp.Models;
using ECommerceDapperApp.Services.Dtos;

namespace ECommerceDapperApp.Services;

public interface IUserService
{
    Task<int> RegisterUserAsync(string username, string email);
}

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<int> RegisterUserAsync(string username, string email)
    {
        if (string.IsNullOrWhiteSpace(username))
        {
            throw new ArgumentException("Username is required.");
        }

        if (!Regex.IsMatch(email, @"^[\w-\.]+@([\w-]+\.)+[\w-]{2,4}$"))
        {
            throw new ArgumentException("Invalid email format.");
        }

        var existingUser = await _userRepository.GetUserByEmailAsync(email);

        if (existingUser != null)
        {
            throw new InvalidOperationException("A user with this email already exists.");
        }

        var createUserRequest = new CreateUserRequest(username, email);

        var user = new User
        {
            Username = createUserRequest.Username,
            Email = createUserRequest.Email
        };

        return await _userRepository.CreateUserAsync(user);
    }
    
}
