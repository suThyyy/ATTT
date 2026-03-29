using WebApplication1.Models;

namespace WebApplication1.Controllers;

public class PaginatedUserResponse
{
    public int Total { get; set; }
    public int Skip { get; set; }
    public int Limit { get; set; }
    public List<UserResponse> Items { get; set; } = new();
}