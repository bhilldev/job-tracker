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
        return _passwordHasher.VerifyHashedPassword(
            user,
            user.PasswordHash,
            providedPassword);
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
}
