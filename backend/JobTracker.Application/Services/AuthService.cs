using JobTracker.Application.DTOs.Auth;
using JobTracker.Domain.Entities;
using JobTracker.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace JobTracker.Application.Services;

public class AuthService
{
    private readonly AppDbContext _context;
    private readonly PasswordHasher<User> _passwordHasher = new();

    public AuthService(AppDbContext context)
    {
        _context = context;
    }

    public string HashPassword(User user, string password)
    {
        return _passwordHasher.HashPassword(user, password);
    }

    public PasswordVerificationResult VerifyPassword(
        User user,
        string providedPassword)
    {
        try
        {
            return _passwordHasher.VerifyHashedPassword(
                user,
                user.PasswordHash,
                providedPassword);
        }
        catch (FormatException)
        {
            // Older placeholder accounts may lack a hash in the Identity format.
            return PasswordVerificationResult.Failed;
        }
    }

    public async Task<AuthResponse?> RegisterAsync(RegisterRequest request)
    {
        var emailTaken = await _context.Users.AnyAsync(
            user => user.Email == request.Email);

        if (emailTaken)
        {
            return null;
        }

        var user = new User
        {
            Email = request.Email,
            FirstName = request.FirstName,
            LastName = request.LastName
        };

        user.PasswordHash = HashPassword(user, request.Password);
        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return new AuthResponse
        {
            Id = user.Id,
            Email = user.Email,
            FirstName = user.FirstName,
            LastName = user.LastName
        };
    }

    public async Task<AuthResponse?> LoginAsync(LoginRequest request)
    {
        var user = await _context.Users.SingleOrDefaultAsync(
            user => user.Email == request.Email);

        if (user is null)
        {
            return null;
        }

        var result = VerifyPassword(user, request.Password);

        if (result == PasswordVerificationResult.Failed)
        {
            return null;
        }

        return new AuthResponse
        {
            Id = user.Id,
            Email = user.Email,
            FirstName = user.FirstName,
            LastName = user.LastName
        };
    }
}
