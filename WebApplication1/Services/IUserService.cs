using WebApplication1.Controllers;
using WebApplication1.Models;

namespace WebApplication1.Services;

public interface IUserService
{
    Task<PaginatedUserResponse> GetUsers(bool mask = true, int skip = 0, int limit = 10);
    Task<UserResponse?> GetUserById(int id, bool mask = true);
    Task<UserResponse> CreateUser(CreateUserRequest request);
    Task UpdateUser(UpdateUserRequest request);
    Task DeleteUser(int id);
}