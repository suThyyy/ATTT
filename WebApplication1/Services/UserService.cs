using WebApplication1.Controllers;
using WebApplication1.Models;
using WebApplication1.Repositories;
using WebApplication1.Services;

namespace WebApplication1.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly SecurityService _securityService;
    private readonly DataMaskingService _dataMaskingService;

    public UserService(IUserRepository userRepository, SecurityService securityService, DataMaskingService dataMaskingService)
    {
        _userRepository = userRepository;
        _securityService = securityService;
        _dataMaskingService = dataMaskingService;
    }

    public async Task<UserResponse> CreateUser(CreateUserRequest request)
    {
        // Check uniqueness
        if (await _userRepository.UsernameExists(request.Username))
            throw new ArgumentException("Username already exists");

        // Generate key
        int key = _securityService.SimpleHash(request.Username + request.Password);

        // Encrypt fields
        byte[] encryptedEmail = _securityService.Encrypt(request.Email, key);
        byte[] encryptedPhone = _securityService.Encrypt(request.Phone, key);
        byte[] encryptedPassword = _securityService.Encrypt(request.Password, key);

        // Create user
        var user = new User
        {
            Username = request.Username,
            EncryptedEmail = encryptedEmail,
            EncryptedPhone = encryptedPhone,
            EncryptedPassword = encryptedPassword,
            Key = key,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        int id = await _userRepository.CreateUser(user);

        // Return masked response
        string email = _securityService.Decrypt(encryptedEmail, key);
        string phone = _securityService.Decrypt(encryptedPhone, key);
        string password = _securityService.Decrypt(encryptedPassword, key);

        email = _dataMaskingService.MaskEmail(email);
        phone = _dataMaskingService.MaskPhone(phone);
        password = _dataMaskingService.MaskPassword(password);

        return new UserResponse
        {
            Id = id,
            Username = request.Username,
            Email = email,
            Phone = phone,
            Password = password,
            CreatedAt = user.CreatedAt
        };
    }

    public async Task<PaginatedUserResponse> GetUsers(bool mask = true, int skip = 0, int limit = 10)
    {
        var users = await _userRepository.GetUsers(skip, limit);
        var total = await _userRepository.GetUserCount();
        var responses = new List<UserResponse>();

        foreach (var user in users)
        {
            string email = user.EncryptedEmail != null ? _securityService.Decrypt(user.EncryptedEmail, user.Key) : "";
            string phone = user.EncryptedPhone != null ? _securityService.Decrypt(user.EncryptedPhone, user.Key) : "";
            string password = user.EncryptedPassword != null ? _securityService.Decrypt(user.EncryptedPassword, user.Key) : "";

            if (mask)
            {
                email = _dataMaskingService.MaskEmail(email);
                phone = _dataMaskingService.MaskPhone(phone);
                password = _dataMaskingService.MaskPassword(password);
            }

            responses.Add(new UserResponse
            {
                Id = user.Id,
                Username = user.Username ?? "",
                Email = email,
                Phone = phone,
                Password = password,
                CreatedAt = user.CreatedAt
            });
        }

        return new PaginatedUserResponse
        {
            Total = total,
            Skip = skip,
            Limit = limit,
            Items = responses
        };
    }

    public async Task<UserResponse?> GetUserById(int id, bool mask = true)
    {
        var user = await _userRepository.GetUserById(id);
        if (user == null) return null;

        string email = user.EncryptedEmail != null ? _securityService.Decrypt(user.EncryptedEmail, user.Key) : "";
        string phone = user.EncryptedPhone != null ? _securityService.Decrypt(user.EncryptedPhone, user.Key) : "";
        string password = user.EncryptedPassword != null ? _securityService.Decrypt(user.EncryptedPassword, user.Key) : "";

        if (mask)
        {
            email = _dataMaskingService.MaskEmail(email);
            phone = _dataMaskingService.MaskPhone(phone);
            password = _dataMaskingService.MaskPassword(password);
        }

        return new UserResponse
        {
            Id = user.Id,
            Username = user.Username ?? "",
            Email = email,
            Phone = phone,
            Password = password,
            CreatedAt = user.CreatedAt
        };
    }

    public async Task UpdateUser(UpdateUserRequest request)
    {
        var existingUser = await _userRepository.GetUserById(request.Id);
        if (existingUser == null)
            throw new ArgumentException("User not found");

        // Check uniqueness if username changed
        if (existingUser.Username != request.Username && await _userRepository.UsernameExists(request.Username, request.Id))
            throw new ArgumentException("Username already exists");

        // Decrypt existing password to check if changed
        string existingPassword = existingUser.EncryptedPassword != null ? _securityService.Decrypt(existingUser.EncryptedPassword, existingUser.Key) : "";

        int key = existingUser.Key;
        if (existingPassword != request.Password)
        {
            // Regenerate key if password changed
            key = _securityService.SimpleHash(request.Username + request.Password);
        }

        // Encrypt fields with new key
        byte[] encryptedEmail = _securityService.Encrypt(request.Email, key);
        byte[] encryptedPhone = _securityService.Encrypt(request.Phone, key);
        byte[] encryptedPassword = _securityService.Encrypt(request.Password, key);

        existingUser.Username = request.Username;
        existingUser.EncryptedEmail = encryptedEmail;
        existingUser.EncryptedPhone = encryptedPhone;
        existingUser.EncryptedPassword = encryptedPassword;
        existingUser.Key = key;
        existingUser.UpdatedAt = DateTime.UtcNow;

        await _userRepository.UpdateUser(existingUser);
    }

    public async Task DeleteUser(int id)
    {
        await _userRepository.DeleteUser(id);
    }
}